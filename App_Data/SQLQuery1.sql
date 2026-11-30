SELECT g.Grade AS [Grade], s.Subject AS [Subject], mt.TestCode AS [Test],
       q.QuestionText AS [Question], q.OptionA AS [Option 1], q.OptionB AS [Option 2], q.CorrectAnswer AS [Correct Answer]
FROM Questions q
JOIN MonthlyTest mt ON q.TestId = mt.Id
JOIN Subjects s ON mt.SubjectId = s.Id
JOIN Grade g ON s.GradeId = g.Id
ORDER BY g.Id, s.Id, mt.TestCode