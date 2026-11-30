# Nano EDU Box – Firebase ချိတ်ဆက်ပုံ (Setup Guide)

ဒီ project ကို SQL Server (LocalDB / `Quiz.mdf`) အစား **Firebase Firestore + Firebase Authentication** နဲ့ ပြောင်းထားပါတယ်။
NuGet package အသစ် မလိုပါဘူး (Firebase REST API ကို တိုက်ရိုက် သုံးထားလို့ .NET 4.5 / Visual Studio 2013 မှာတောင် ရပါတယ်)။

## 1. Firebase project ဆောက်ပါ
1. <https://console.firebase.google.com> → **Add project** (Google Analytics မလိုပါ)။
2. **Build → Firestore Database → Create database** → *Start in production mode* → location ရွေးပါ (ဥပမာ `asia-southeast1`)။

## 2. Admin account ဆောက်ပါ
1. **Build → Authentication → Get started → Sign-in method → Email/Password → Enable**။
2. **Users → Add user** → admin email နဲ့ password ထည့်ပါ။ ဆောက်ပြီးရင် ပေါ်လာတဲ့ **User UID** ကို copy လုပ်ပါ။
3. **Firestore Database → Start collection** → Collection ID = `admins` → **Document ID = အပေါ်က User UID** → field `name` (string) = `Admin` (သင့်နာမည်) → Save။
   > `admins` ထဲမှာ UID မရှိရင် Login ဝင်လို့ရပေမယ့် Admin Dashboard မဖွင့်ပေးပါဘူး၊ data လည်း မပြင်နိုင်ပါဘူး။

## 3. Security rules တင်ပါ
**Firestore Database → Rules** ထဲမှာ ဒီ project ထဲက `firestore.rules` ထဲကအတိုင်း paste လုပ်ပြီး **Publish** နှိပ်ပါ။
(Firebase CLI သုံးရင် `firebase deploy --only firestore:rules`။)

- ကျောင်းသားတွေ: ဘာသာရပ်/မေးခွန်း/စာရိုက်စာသား **ဖတ်ခွင့်** ရှိတယ်၊ quiz ရလဒ်ကို **ထည့်ခွင့်** (တန်ဖိုးစစ်ပြီး) ရှိတယ်။
- Admin ပဲ ပြင်ခွင့်၊ ဖျက်ခွင့်၊ ရလဒ်ဖတ်ခွင့် ရှိတယ်။

## 4. Web.config ထဲ ထည့်ပါ
**Project settings (⚙) → General** မှာ **Project ID** နဲ့ **Web API Key** ကို ယူပါ။ (Web API Key မပေါ်ရင် *Your apps* မှာ `</>` Web app တစ်ခု ထည့်ပါ။)

```xml
<appSettings>
  <add key="Firebase.ProjectId" value="nanoedubox" />
  <add key="Firebase.ApiKey"    value="AIzaSyATmd4Xm-lpgSnO0tsiztNuitcHitH2P5s" />
</appSettings>
```
Web API Key က လျှို့ဝှက်ချက် မဟုတ်ပါဘူး (rules က data ကို ကာကွယ်တာပါ)။ ဒါပေမဲ့ admin password ကိုတော့ ဘယ်နေရာမှာမှ ဖိုင်ထဲ မရေးပါနဲ့။

## 5. Run ပြီး data ထည့်ပါ
1. Visual Studio မှာ **F5**။
2. `LoginForm.aspx` (သို့) Home ရဲ့ **Admin** menu → အပေါ်က admin email/password နဲ့ ဝင်ပါ။
3. Dashboard မှာ **Load starter data** နှိပ်ပါ → Grade ၁၂ ခု၊ ဘာသာရပ်ကတ်တွေ၊ Typing menu၊ လေ့ကျင့်ရန် စာပိုဒ်တွေ ဝင်ပါမယ်။ (ထပ်နှိပ်လည်း ပြဿနာမရှိပါ။)
4. မေးခွန်းတွေကို **Upload Excel** (သို့) **Quiz Add → Add Data** နဲ့ ထည့်ပါ။

### Excel format (`ExcelUploads/Book1.xlsx` က နမူနာ)
| Grade | Subject | Test | Question | Option 1 | Option 2 | Correct Answer |
|---|---|---|---|---|---|---|
| Grade 7 | သမိုင်း (သို့) history | M1 | … | … | … | … |

- `Test` = `M1`, `M2`, `M3`, `FN` (ပထမ/ဒုတိယ/တတိယ/နောက်ဆုံး လို့ ရေးလည်း ရတယ်)။
- Subject ကို အမည် (ဥပမာ `သမိုင်း`) သို့မဟုတ် code (`geo`, `history`, `science`, `math`, `bio`, `chem`, `physics`, `eng`, `manner`, `lumuyae`) နဲ့ ရေးလို့ရပါတယ်။
- ကြိုရှိပြီးသား Grade/Subject မဟုတ်ရင် အသစ်ဆောက်ပေးပါတယ်။ မှားတဲ့ row တွေကို ကျော်ပြီး အကြောင်းအရင်း ပြပေးပါတယ်။

## 6. SQL Server ထဲက အဟောင်း မေးခွန်းတွေ ယူချင်ရင်
Visual Studio → **View → SQL Server Object Explorer** → `Quiz.mdf` → New Query:
```sql
SELECT g.Grade AS [Grade], s.Subject AS [Subject], mt.TestCode AS [Test],
       q.QuestionText AS [Question], q.OptionA AS [Option 1], q.OptionB AS [Option 2], q.CorrectAnswer AS [Correct Answer]
FROM Questions q
JOIN MonthlyTest mt ON q.TestId = mt.Id
JOIN Subjects s ON mt.SubjectId = s.Id
JOIN Grade g ON s.GradeId = g.Id
ORDER BY g.Id, s.Id, mt.TestCode
```
Result grid ကို header နဲ့ copy လုပ်ပြီး Excel (`.xlsx`) ထဲ paste → Dashboard ရဲ့ Upload Excel နဲ့ တင်ပါ။
Subject နာမည်က **Load starter data** ရဲ့ နာမည်နဲ့ မတူရင် subject အသစ် ထပ်ဆောက်ပါလိမ့်မယ် (ပုံမပါဘဲ)။ အဲဒီအခါ Excel ထဲမှာ နာမည်ကို ပြင်ပြီး တင်ပါ၊ ဒါမှမဟုတ် *Add & View All Subject* မှာ နာမည်ပြင်/ဖျက်ပါ။

## 7. Firebase Hosting အကြောင်း (အရေးကြီး)
Firebase Hosting က ASP.NET Web Forms ကို run မပေးပါဘူး (static file နဲ့ Cloud Functions ပဲ)။
ဒါကြောင့် ဒီ website ကို **IIS / Azure App Service / somee.com** လို .NET Framework 4.5 ရတဲ့ hosting မှာ တင်ပါ၊ data/login က Firebase မှာ ရှိနေမှာပါ။
Firebase Hosting မှာပဲ တင်ချင်ရင်တော့ front-end ကို HTML/JS ပြန်ရေးရပါမယ် (နောက်တစ်ဆင့် အနေနဲ့ ကူညီနိုင်ပါတယ်)။

## 8. AI features (Admin AI page + Education News page)
Admin Dashboard ဘေးက menu ထဲက **AI Assistant** (`AdminAI.aspx`) မှာ အပိုင်း ၃ ခု ရှိပါတယ်။ AI က အကြံပြုရုံပါ၊ Admin က **Approve** မလုပ်မချင်း ကလေးတွေဆီ ရောက်မှာ မဟုတ်ပါဘူး။
1. **Quiz pictures** - မေးခွန်းကို AI ဖတ်ပြီး Wikimedia Commons ကနေ အခမဲ့ပုံ ရှာပေးပါတယ်။ ရွေးလိုက်ရင် `questions/{id}.image` (+ `imageCredit`) ထဲ ဝင်ပြီး Quiz မှာ credit စာနဲ့ ပေါ်ပါမယ်။
2. **Typing paragraphs** - English / Myanmar စာပိုဒ် အသစ်ရေးပေးပြီး Approve လုပ်ရင် `typingParagraphs` ထဲ ဝင်ပါတယ်။
3. **Education information** - Google Search နဲ့ ရှာထားတဲ့ ပညာရေးသတင်း အကျဉ်းချုပ်တွေကို Publish လုပ်ရင် `EduNews.aspx` မှာ ပေါ်ပါမယ်။

**Gemini API key ထည့်နည်း**
1. https://aistudio.google.com/apikey မှာ key ယူပါ (free tier ရှိပါတယ်)။
2. `secrets.config.example` ကို copy ကူးပြီး `secrets.config` လို့ နာမည်ပြောင်းကာ key ကို ထည့်ပါ (`Web.config` နဲ့ folder တူရမယ်)။ ဒီဖိုင်ကို `.gitignore` ထဲ ထည့်ထားလို့ GitHub ပေါ် မတက်ပါဘူး။
3. `Web.config` ရဲ့ `<appSettings>` ကို `<appSettings file="secrets.config">` လို့ ပြင်ပါ (ပြီးသားဆိုရင် ကျော်ပါ)။
4. **firestore.rules** အသစ်ကို Firebase console > Firestore > Rules မှာ ထပ် Publish လုပ်ပါ (`aiDrafts`, `eduNews` အတွက်)။

Gemini model နာမည်က `Gemini.Model` (Web.config) မှာ ပြောင်းလို့ရပါတယ် (default `gemini-flash-latest`)။

## Firestore collections
| Collection | Fields |
|---|---|
| `grades` | `name`, `image`, `order` |
| `subjects` | `gradeId`, `name`, `code`, `image`, `order` |
| `questions` | `gradeId`, `subjectId`, `subject`, `testCode`, `questionText`, `optionA`, `optionB`, `correctAnswer`, `image` |
| `typing` | `type`, `image`, `typename`, `order` |
| `typingParagraphs` | `lang` (`en` / `my`), `text` |
| `results` | `gradeId`, `subject`, `testCode`, `score`, `total`, `percent`, `createdAt` |
| `eduNews` | `title`, `topic`, `summary`, `sources`, `lang`, `createdAt` (Admin approved, public read) |
| `aiDrafts` | AI suggestions waiting for approval (`kind` = `image` / `typing` / `news`), admin only |
| `admins` | `name` (document id = Firebase UID) |

## Troubleshooting
- **"Firebase is not configured yet"** → Web.config ထဲက `YOUR_...` နှစ်ခုကို ပြင်ပါ။
- **403 / "Firebase refused the request"** → rules ကို Publish မလုပ်ရသေးဘူး၊ ဒါမှမဟုတ် `admins/{UID}` document မရှိဘူး။
- **"Cannot reach Firebase"** → internet / firewall စစ်ပါ။ Server က `https://firestore.googleapis.com` နဲ့ `https://identitytoolkit.googleapis.com` ကို ချိတ်လို့ရရပါမယ် (TLS 1.2)။
- Home မှာ Grade မပေါ်ရင် Dashboard → **Load starter data** မနှိပ်ရသေးလို့ပါ။
