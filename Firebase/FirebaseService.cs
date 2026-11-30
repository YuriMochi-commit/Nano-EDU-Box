using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace EDUBox
{
    /// <summary>Anything that goes wrong while talking to Firebase (network, rules, bad config).</summary>
    public class FirebaseException : Exception
    {
        public int StatusCode { get; private set; }

        public FirebaseException(string message) : base(message) { }

        public FirebaseException(string message, int statusCode) : base(message)
        {
            StatusCode = statusCode;
        }
    }

    /// <summary>One Firestore document: its id plus plain .NET field values.</summary>
    [Serializable]
    public class FbDoc
    {
        public string Id;
        public Dictionary<string, object> Fields = new Dictionary<string, object>();

        public string Str(string name)
        {
            object v;
            if (Fields.TryGetValue(name, out v) && v != null)
            {
                return Convert.ToString(v, CultureInfo.InvariantCulture);
            }
            return "";
        }

        public int Int(string name)
        {
            int n;
            return int.TryParse(Str(name), NumberStyles.Integer, CultureInfo.InvariantCulture, out n) ? n : 0;
        }
    }

    /// <summary>Signed-in Firebase Auth user (kept in ASP.NET Session for the admin).</summary>
    [Serializable]
    public class FbSession
    {
        public string Uid;
        public string Email;
        public string IdToken;
        public string RefreshToken;
        public DateTime ExpiresAtUtc;
    }

    /// <summary>
    /// Minimal Firebase client built only on the public REST APIs, so the project needs NO extra
    /// NuGet package and keeps working on .NET Framework 4.5 / Visual Studio 2013.
    ///   - Firestore REST   https://firebase.google.com/docs/firestore/use-rest-api
    ///   - Auth REST        https://firebase.google.com/docs/reference/rest/auth
    /// Reads are public (see firestore.rules); writes need the signed-in admin's ID token.
    /// </summary>
    public static class FirebaseService
    {
        static FirebaseService()
        {
            // Google only accepts TLS 1.2+. .NET 4.5 does not turn it on by default.
            ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
        }

        // ------------------------------------------------------------------
        // Settings (Web.config > appSettings)
        // ------------------------------------------------------------------

        private static string Setting(string key)
        {
            string v = ConfigurationManager.AppSettings[key];
            if (string.IsNullOrWhiteSpace(v) || v.StartsWith("YOUR_", StringComparison.Ordinal))
            {
                throw new FirebaseException("Firebase is not configured yet. Open Web.config and set \"" + key + "\".");
            }
            return v.Trim();
        }

        public static bool IsConfigured
        {
            get
            {
                string p = ConfigurationManager.AppSettings["Firebase.ProjectId"];
                string k = ConfigurationManager.AppSettings["Firebase.ApiKey"];
                return !string.IsNullOrWhiteSpace(p) && !p.StartsWith("YOUR_", StringComparison.Ordinal)
                    && !string.IsNullOrWhiteSpace(k) && !k.StartsWith("YOUR_", StringComparison.Ordinal);
            }
        }

        private static string DocsBase
        {
            get
            {
                return "https://firestore.googleapis.com/v1/projects/" + Uri.EscapeDataString(Setting("Firebase.ProjectId"))
                    + "/databases/(default)/documents";
            }
        }

        private static string WithKey(string url)
        {
            return url + (url.IndexOf('?') >= 0 ? "&" : "?") + "key=" + Uri.EscapeDataString(Setting("Firebase.ApiKey"));
        }

        // ------------------------------------------------------------------
        // HTTP + JSON plumbing
        // ------------------------------------------------------------------

        private static JavaScriptSerializer Json()
        {
            JavaScriptSerializer ser = new JavaScriptSerializer();
            ser.MaxJsonLength = int.MaxValue;
            return ser;
        }

        private static string Send(string method, string url, string body, string contentType, string idToken)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = method;
            req.Timeout = 20000;
            req.ReadWriteTimeout = 20000;
            req.Accept = "application/json";
            if (!string.IsNullOrEmpty(idToken))
            {
                req.Headers["Authorization"] = "Bearer " + idToken;
            }

            if (body != null)
            {
                byte[] data = Encoding.UTF8.GetBytes(body);
                req.ContentType = contentType;
                req.ContentLength = data.Length;
                using (Stream s = req.GetRequestStream())
                {
                    s.Write(data, 0, data.Length);
                }
            }
            else if (method == "POST" || method == "PATCH" || method == "PUT")
            {
                req.ContentLength = 0;
            }

            try
            {
                using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
                using (StreamReader r = new StreamReader(resp.GetResponseStream(), Encoding.UTF8))
                {
                    return r.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                int status = 0;
                string detail = ex.Message;
                HttpWebResponse er = ex.Response as HttpWebResponse;
                if (er != null)
                {
                    status = (int)er.StatusCode;
                    using (StreamReader r = new StreamReader(er.GetResponseStream(), Encoding.UTF8))
                    {
                        detail = ReadGoogleError(r.ReadToEnd(), detail);
                    }
                }
                throw new FirebaseException(Explain(status, detail), status);
            }
        }

        private static string SendJson(string method, string url, string json, string idToken)
        {
            return Send(method, url, json, "application/json; charset=utf-8", idToken);
        }

        /// <summary>Pull "error.message" out of a Google error body.</summary>
        private static string ReadGoogleError(string body, string fallback)
        {
            try
            {
                Dictionary<string, object> root = Json().DeserializeObject(body) as Dictionary<string, object>;
                if (root != null && root.ContainsKey("error"))
                {
                    Dictionary<string, object> err = root["error"] as Dictionary<string, object>;
                    if (err != null && err.ContainsKey("message")) { return Convert.ToString(err["message"]); }
                }
            }
            catch (Exception) { }
            return string.IsNullOrEmpty(body) ? fallback : body;
        }

        private static string Explain(int status, string detail)
        {
            if (status == 403)
            {
                return "Firebase refused the request (403). Check firestore.rules were published and the admin is signed in. Details: " + detail;
            }
            if (status == 400 && detail.IndexOf("API key", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "The Firebase Web API key in Web.config is not valid. Details: " + detail;
            }
            if (status == 0)
            {
                return "Cannot reach Firebase (network problem). Details: " + detail;
            }
            return "Firebase error " + status + ": " + detail;
        }

        // ------------------------------------------------------------------
        // Firestore value <-> .NET value
        // ------------------------------------------------------------------

        private static Dictionary<string, object> ToValue(object v)
        {
            Dictionary<string, object> d = new Dictionary<string, object>();
            if (v == null) { d["nullValue"] = null; }
            else if (v is string) { d["stringValue"] = (string)v; }
            else if (v is bool) { d["booleanValue"] = (bool)v; }
            else if (v is int || v is long || v is short || v is byte)
            {
                d["integerValue"] = Convert.ToInt64(v, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
            }
            else if (v is double || v is float || v is decimal)
            {
                d["doubleValue"] = Convert.ToDouble(v, CultureInfo.InvariantCulture);
            }
            else if (v is DateTime)
            {
                d["timestampValue"] = ((DateTime)v).ToUniversalTime().ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture);
            }
            else { d["stringValue"] = Convert.ToString(v, CultureInfo.InvariantCulture); }
            return d;
        }

        private static object FromValue(object raw)
        {
            Dictionary<string, object> d = raw as Dictionary<string, object>;
            if (d == null) { return null; }
            if (d.ContainsKey("stringValue")) { return Convert.ToString(d["stringValue"]); }
            if (d.ContainsKey("integerValue")) { return long.Parse(Convert.ToString(d["integerValue"], CultureInfo.InvariantCulture), CultureInfo.InvariantCulture); }
            if (d.ContainsKey("doubleValue")) { return Convert.ToDouble(d["doubleValue"], CultureInfo.InvariantCulture); }
            if (d.ContainsKey("booleanValue")) { return Convert.ToBoolean(d["booleanValue"]); }
            if (d.ContainsKey("timestampValue")) { return Convert.ToString(d["timestampValue"]); }
            return null;    // null / array / map are not used by this app
        }

        private static string BuildFieldsJson(Dictionary<string, object> fields)
        {
            Dictionary<string, object> f = new Dictionary<string, object>();
            foreach (KeyValuePair<string, object> kv in fields) { f[kv.Key] = ToValue(kv.Value); }
            Dictionary<string, object> doc = new Dictionary<string, object>();
            doc["fields"] = f;
            return Json().Serialize(doc);
        }

        private static FbDoc ParseDoc(Dictionary<string, object> d)
        {
            FbDoc doc = new FbDoc();
            string name = d.ContainsKey("name") ? Convert.ToString(d["name"]) : "";
            doc.Id = name.Substring(name.LastIndexOf('/') + 1);
            Dictionary<string, object> fields = d.ContainsKey("fields") ? d["fields"] as Dictionary<string, object> : null;
            if (fields != null)
            {
                foreach (KeyValuePair<string, object> kv in fields) { doc.Fields[kv.Key] = FromValue(kv.Value); }
            }
            return doc;
        }

        private static string Esc(string segment)
        {
            return Uri.EscapeDataString(segment);
        }

        // ------------------------------------------------------------------
        // Firestore: read
        // ------------------------------------------------------------------

        /// <summary>Every document of a collection (follows paging).</summary>
        public static List<FbDoc> GetAll(string collection, string idToken)
        {
            List<FbDoc> result = new List<FbDoc>();
            string pageToken = null;
            do
            {
                string url = DocsBase + "/" + Esc(collection) + "?pageSize=300";
                if (pageToken != null) { url += "&pageToken=" + Esc(pageToken); }
                string json = SendJson("GET", WithKey(url), null, idToken);
                Dictionary<string, object> root = Json().DeserializeObject(json) as Dictionary<string, object>;
                pageToken = null;
                if (root == null) { break; }
                if (root.ContainsKey("documents"))
                {
                    foreach (object o in (IEnumerable)root["documents"])
                    {
                        Dictionary<string, object> d = o as Dictionary<string, object>;
                        if (d != null) { result.Add(ParseDoc(d)); }
                    }
                }
                if (root.ContainsKey("nextPageToken")) { pageToken = Convert.ToString(root["nextPageToken"]); }
            }
            while (pageToken != null);
            return result;
        }

        public static List<FbDoc> GetAll(string collection)
        {
            return GetAll(collection, null);
        }

        /// <summary>One document, or null if it does not exist.</summary>
        public static FbDoc Get(string collection, string id, string idToken)
        {
            try
            {
                string json = SendJson("GET", WithKey(DocsBase + "/" + Esc(collection) + "/" + Esc(id)), null, idToken);
                Dictionary<string, object> d = Json().DeserializeObject(json) as Dictionary<string, object>;
                return d == null ? null : ParseDoc(d);
            }
            catch (FirebaseException ex)
            {
                if (ex.StatusCode == 404) { return null; }
                throw;
            }
        }

        /// <summary>Documents whose fields equal every value in `where` (AND).</summary>
        public static List<FbDoc> Query(string collection, Dictionary<string, object> where, string idToken)
        {
            Dictionary<string, object> sq = new Dictionary<string, object>();
            List<object> fromList = new List<object>();
            Dictionary<string, object> coll = new Dictionary<string, object>();
            coll["collectionId"] = collection;
            fromList.Add(coll);
            sq["from"] = fromList;

            if (where != null && where.Count > 0)
            {
                List<object> filters = new List<object>();
                foreach (KeyValuePair<string, object> kv in where)
                {
                    Dictionary<string, object> field = new Dictionary<string, object>();
                    field["fieldPath"] = kv.Key;
                    Dictionary<string, object> ff = new Dictionary<string, object>();
                    ff["field"] = field;
                    ff["op"] = "EQUAL";
                    ff["value"] = ToValue(kv.Value);
                    Dictionary<string, object> wrap = new Dictionary<string, object>();
                    wrap["fieldFilter"] = ff;
                    filters.Add(wrap);
                }
                if (filters.Count == 1)
                {
                    sq["where"] = filters[0];
                }
                else
                {
                    Dictionary<string, object> comp = new Dictionary<string, object>();
                    comp["op"] = "AND";
                    comp["filters"] = filters;
                    Dictionary<string, object> wrap = new Dictionary<string, object>();
                    wrap["compositeFilter"] = comp;
                    sq["where"] = wrap;
                }
            }

            Dictionary<string, object> body = new Dictionary<string, object>();
            body["structuredQuery"] = sq;
            string json = SendJson("POST", WithKey(DocsBase + ":runQuery"), Json().Serialize(body), idToken);

            List<FbDoc> result = new List<FbDoc>();
            IEnumerable rows = Json().DeserializeObject(json) as IEnumerable;
            if (rows != null)
            {
                foreach (object row in rows)
                {
                    Dictionary<string, object> r = row as Dictionary<string, object>;
                    if (r == null || !r.ContainsKey("document")) { continue; }   // first element can be just a readTime
                    Dictionary<string, object> d = r["document"] as Dictionary<string, object>;
                    if (d != null) { result.Add(ParseDoc(d)); }
                }
            }
            return result;
        }

        public static List<FbDoc> Query(string collection, string field, object value, string idToken)
        {
            Dictionary<string, object> where = new Dictionary<string, object>();
            where[field] = value;
            return Query(collection, where, idToken);
        }

        /// <summary>Number of documents in a collection (server-side count).</summary>
        public static int Count(string collection, string idToken)
        {
            Dictionary<string, object> coll = new Dictionary<string, object>();
            coll["collectionId"] = collection;
            List<object> fromList = new List<object>();
            fromList.Add(coll);
            Dictionary<string, object> sq = new Dictionary<string, object>();
            sq["from"] = fromList;

            Dictionary<string, object> agg = new Dictionary<string, object>();
            agg["alias"] = "total";
            agg["count"] = new Dictionary<string, object>();
            List<object> aggs = new List<object>();
            aggs.Add(agg);

            Dictionary<string, object> saq = new Dictionary<string, object>();
            saq["structuredQuery"] = sq;
            saq["aggregations"] = aggs;
            Dictionary<string, object> body = new Dictionary<string, object>();
            body["structuredAggregationQuery"] = saq;

            string json = SendJson("POST", WithKey(DocsBase + ":runAggregationQuery"), Json().Serialize(body), idToken);
            IEnumerable rows = Json().DeserializeObject(json) as IEnumerable;
            if (rows != null)
            {
                foreach (object row in rows)
                {
                    Dictionary<string, object> r = row as Dictionary<string, object>;
                    if (r == null || !r.ContainsKey("result")) { continue; }
                    Dictionary<string, object> res = r["result"] as Dictionary<string, object>;
                    Dictionary<string, object> af = res == null ? null : res["aggregateFields"] as Dictionary<string, object>;
                    if (af != null && af.ContainsKey("total"))
                    {
                        object v = FromValue(af["total"]);
                        if (v != null) { return Convert.ToInt32(v, CultureInfo.InvariantCulture); }
                    }
                }
            }
            return 0;
        }

        // ------------------------------------------------------------------
        // Firestore: write (need the admin's ID token, except where rules allow)
        // ------------------------------------------------------------------

        /// <summary>Create a document. Pass id = null for an automatic id. Returns the id.</summary>
        public static string Create(string collection, string id, Dictionary<string, object> fields, string idToken)
        {
            string url = DocsBase + "/" + Esc(collection);
            if (!string.IsNullOrEmpty(id)) { url += "?documentId=" + Esc(id); }
            string json = SendJson("POST", WithKey(url), BuildFieldsJson(fields), idToken);
            Dictionary<string, object> d = Json().DeserializeObject(json) as Dictionary<string, object>;
            return d == null ? id : ParseDoc(d).Id;
        }

        /// <summary>Create or fully replace a document.</summary>
        public static void Set(string collection, string id, Dictionary<string, object> fields, string idToken)
        {
            SendJson("PATCH", WithKey(DocsBase + "/" + Esc(collection) + "/" + Esc(id)), BuildFieldsJson(fields), idToken);
        }

        /// <summary>Change only the given fields of an existing document.</summary>
        public static void Update(string collection, string id, Dictionary<string, object> fields, string idToken)
        {
            StringBuilder url = new StringBuilder(DocsBase + "/" + Esc(collection) + "/" + Esc(id) + "?currentDocument.exists=true");
            foreach (string key in fields.Keys)
            {
                url.Append("&updateMask.fieldPaths=").Append(Esc(key));
            }
            SendJson("PATCH", WithKey(url.ToString()), BuildFieldsJson(fields), idToken);
        }

        public static void Delete(string collection, string id, string idToken)
        {
            SendJson("DELETE", WithKey(DocsBase + "/" + Esc(collection) + "/" + Esc(id)), null, idToken);
        }

        private static string FullDocName(string collection, string id)
        {
            return "projects/" + Setting("Firebase.ProjectId") + "/databases/(default)/documents/" + collection + "/" + id;
        }

        /// <summary>
        /// Create-or-replace many documents with fixed ids in as few requests as possible
        /// (Firestore "commit": up to 500 writes each). Used by the Excel import and the starter data.
        /// </summary>
        public static void SetMany(string collection, IList<string> ids, IList<Dictionary<string, object>> docs, string idToken)
        {
            int i = 0;
            while (i < docs.Count)
            {
                List<object> writes = new List<object>();
                int inThisBatch = 0;
                while (i < docs.Count && inThisBatch < 400)
                {
                    Dictionary<string, object> f = new Dictionary<string, object>();
                    foreach (KeyValuePair<string, object> kv in docs[i]) { f[kv.Key] = ToValue(kv.Value); }
                    Dictionary<string, object> upd = new Dictionary<string, object>();
                    upd["name"] = FullDocName(collection, ids[i]);
                    upd["fields"] = f;
                    Dictionary<string, object> w = new Dictionary<string, object>();
                    w["update"] = upd;
                    writes.Add(w);
                    i++;
                    inThisBatch++;
                }
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["writes"] = writes;
                SendJson("POST", WithKey(DocsBase + ":commit"), Json().Serialize(body), idToken);
            }
        }

        /// <summary>Delete many documents of one collection in batches.</summary>
        public static void DeleteMany(string collection, IList<string> ids, string idToken)
        {
            int i = 0;
            while (i < ids.Count)
            {
                List<object> writes = new List<object>();
                int inThisBatch = 0;
                while (i < ids.Count && inThisBatch < 400)
                {
                    Dictionary<string, object> w = new Dictionary<string, object>();
                    w["delete"] = FullDocName(collection, ids[i]);
                    writes.Add(w);
                    i++;
                    inThisBatch++;
                }
                Dictionary<string, object> body = new Dictionary<string, object>();
                body["writes"] = writes;
                SendJson("POST", WithKey(DocsBase + ":commit"), Json().Serialize(body), idToken);
            }
        }

        // ------------------------------------------------------------------
        // Firebase Authentication (email + password)
        // ------------------------------------------------------------------

        public static FbSession SignIn(string email, string password)
        {
            Dictionary<string, object> body = new Dictionary<string, object>();
            body["email"] = email;
            body["password"] = password;
            body["returnSecureToken"] = true;
            string json;
            try
            {
                json = SendJson("POST", "https://identitytoolkit.googleapis.com/v1/accounts:signInWithPassword?key="
                    + Esc(Setting("Firebase.ApiKey")), Json().Serialize(body), null);
            }
            catch (FirebaseException ex)
            {
                string m = ex.Message;
                if (m.IndexOf("INVALID_LOGIN_CREDENTIALS", StringComparison.Ordinal) >= 0
                    || m.IndexOf("INVALID_PASSWORD", StringComparison.Ordinal) >= 0
                    || m.IndexOf("EMAIL_NOT_FOUND", StringComparison.Ordinal) >= 0)
                {
                    throw new FirebaseException("Wrong email or password.", ex.StatusCode);
                }
                if (m.IndexOf("TOO_MANY_ATTEMPTS", StringComparison.Ordinal) >= 0)
                {
                    throw new FirebaseException("Too many attempts. Please wait a few minutes and try again.", ex.StatusCode);
                }
                throw;
            }

            Dictionary<string, object> d = (Dictionary<string, object>)Json().DeserializeObject(json);
            FbSession s = new FbSession();
            s.Uid = Convert.ToString(d["localId"]);
            s.Email = Convert.ToString(d["email"]);
            s.IdToken = Convert.ToString(d["idToken"]);
            s.RefreshToken = Convert.ToString(d["refreshToken"]);
            s.ExpiresAtUtc = DateTime.UtcNow.AddSeconds(Convert.ToDouble(d["expiresIn"], CultureInfo.InvariantCulture));
            return s;
        }

        /// <summary>Swap the refresh token for a new ID token (they last one hour).</summary>
        public static void Refresh(FbSession s)
        {
            string form = "grant_type=refresh_token&refresh_token=" + Esc(s.RefreshToken);
            string json = Send("POST", "https://securetoken.googleapis.com/v1/token?key=" + Esc(Setting("Firebase.ApiKey")),
                form, "application/x-www-form-urlencoded", null);
            Dictionary<string, object> d = (Dictionary<string, object>)Json().DeserializeObject(json);
            s.IdToken = Convert.ToString(d["id_token"]);
            s.RefreshToken = Convert.ToString(d["refresh_token"]);
            s.ExpiresAtUtc = DateTime.UtcNow.AddSeconds(Convert.ToDouble(d["expires_in"], CultureInfo.InvariantCulture));
        }

        /// <summary>
        /// The signed-in admin's valid ID token, refreshed when it is about to expire.
        /// Returns null when nobody is signed in (or the refresh failed).
        /// </summary>
        public static string AdminToken(System.Web.SessionState.HttpSessionState session)
        {
            if (session == null) { return null; }
            FbSession s = session["FbSession"] as FbSession;
            if (s == null) { return null; }
            if (s.ExpiresAtUtc <= DateTime.UtcNow.AddMinutes(2))
            {
                try { Refresh(s); session["FbSession"] = s; }
                catch (FirebaseException) { session["FbSession"] = null; return null; }
            }
            return s.IdToken;
        }
    }
}
