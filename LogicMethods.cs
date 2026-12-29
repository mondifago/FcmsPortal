using FcmsPortal.Constants;
using FcmsPortal.Enums;
using FcmsPortal.Models;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace FcmsPortal;

public static class LogicMethods
{
    #region INITIAL SETUP METHODS
    /// <summary>
    /// Methods involved in Initial Setup and Data Filtering
    /// </summary> 

    //Get a list of all distinct ClassLevels for a specific EducationLevel from the ClassLevelMapping service 
    public static List<ClassLevel> GetAvailableClassLevels(EducationLevel educationLevel)
    {
        var classLevelMappingService = new ClassLevelMapping();
        var classLevelMappings = classLevelMappingService.GetClassLevelsByEducationLevel();

        if (educationLevel == EducationLevel.None)
            return new List<ClassLevel>();

        return classLevelMappings.TryGetValue(educationLevel, out var levels)
            ? levels
            : new List<ClassLevel>();
    }
    #endregion

    #region CLASS SESSION METHODS
    /// <summary>
    /// Methods for Class Session Numbering
    /// </summary>

    public static int GetNextSessionNumber(int? highestSessionNumber)
    {
        return (highestSessionNumber ?? 0) + 1;
    }

    public static List<int> MoveInSequence(List<int> orderedIds, int id, int newPosition)
    {
        var sequence = RemoveFromSequence(orderedIds, id);
        var index = Math.Clamp(newPosition - 1, 0, sequence.Count);
        sequence.Insert(index, id);
        return sequence;
    }

    public static List<int> RemoveFromSequence(List<int> orderedIds, int id)
    {
        return orderedIds.Where(existingId => existingId != id).ToList();
    }

    public static Dictionary<int, int> AssignSequenceNumbers(List<int> orderedIds)
    {
        var sequenceNumbers = new Dictionary<int, int>();

        for (int index = 0; index < orderedIds.Count; index++)
        {
            sequenceNumbers[orderedIds[index]] = index + 1;
        }

        return sequenceNumbers;
    }

    public static SessionState GetSessionState(DateTime? scheduledStart, DateTime? closedAt, DateTime now)
    {
        if (closedAt.HasValue)
            return SessionState.Completed;

        if (!scheduledStart.HasValue)
            return SessionState.Uncompleted;

        if (now >= scheduledStart.Value)
            return SessionState.InProgress;

        return SessionState.Uncompleted;
    }

    public static bool IsSessionInPeriod(Semester sessionSemester, [NotNullWhen(true)] AcademicPeriod? period)
    {
        return period != null && period.Semester == sessionSemester;
    }

    public static bool IsClassSessionRecordOpen(DateTime? closedAt, bool gradesFinalized)
    {
        return !closedAt.HasValue && !gradesFinalized;
    }

    public static string? GetClassSessionCloseBlocker(SessionState state, bool hasRemark, bool hasUngradedSubmissions)
    {
        if (state == SessionState.Uncompleted)
            return "This session has not started yet.";

        if (!hasRemark)
            return "Submit the teacher's remark before closing this session.";

        if (hasUngradedSubmissions)
            return "Grade all homework submissions before closing this session.";

        return null;
    }

    public static HomeworkSubmissionStatus GetHomeworkSubmissionStatus(HomeworkSubmission? submission)
    {
        if (submission == null)
            return HomeworkSubmissionStatus.NotSubmitted;

        return submission.IsGraded ? HomeworkSubmissionStatus.Graded : HomeworkSubmissionStatus.ToGrade;
    }

    public static bool IsLateSubmission(DateTime submittedAt, DateTime dueDate)
    {
        return submittedAt.Date > dueDate.Date;
    }

    public static double NormalizeHomeworkScore(double score, int maxScore)
    {
        return Math.Round(score / maxScore * FcmsConstants.TOTAL_SCORE, FcmsConstants.GRADE_ROUNDING_DIGIT);
    }

    public static double ToHomeworkScale(double normalizedScore, int maxScore)
    {
        return Math.Round(normalizedScore / FcmsConstants.TOTAL_SCORE * maxScore, FcmsConstants.GRADE_ROUNDING_DIGIT);
    }
    #endregion

    #region CLASS SCHEDULE METHODS
    public static List<DateTime> GenerateOccurrenceDates(RecurrencePlan plan)
    {
        var occurrences = new List<DateTime>();

        if (plan.Interval < 1)
            return occurrences;

        var current = plan.StartDateTime;

        while (current.Date <= plan.EndDate.Date)
        {
            occurrences.Add(current);

            var next = plan.Pattern switch
            {
                RecurrenceType.Daily => current.AddDays(plan.Interval),
                RecurrenceType.Weekly => current.AddDays(FcmsConstants.DAYS_IN_WEEK * plan.Interval),
                RecurrenceType.Monthly => current.AddMonths(plan.Interval),
                _ => current
            };

            if (next == current)
                break;

            current = next;
        }

        return occurrences;
    }

    public static List<ScheduleEntry> GenerateRecurringSchedules(ScheduleEntry baseEntry)
    {
        var schedules = new List<ScheduleEntry>();

        if (!baseEntry.IsRecurring || baseEntry.RecurrencePattern == null || baseEntry.EndDate == null)
        {
            schedules.Add(baseEntry);
            return schedules;
        }

        var plan = new RecurrencePlan
        {
            StartDateTime = baseEntry.DateTime,
            Pattern = baseEntry.RecurrencePattern.Value,
            Interval = baseEntry.RecurrenceInterval,
            EndDate = baseEntry.EndDate.Value
        };

        foreach (var occurrence in GenerateOccurrenceDates(plan))
        {
            schedules.Add(new ScheduleEntry
            {
                DateTime = occurrence,
                Duration = baseEntry.Duration,
                Venue = baseEntry.Venue,
                Title = baseEntry.Title,
                Event = baseEntry.Event,
                Meeting = baseEntry.Meeting,
                IsRecurring = false
            });
        }

        return schedules;
    }
    #endregion

    #region GENERAL CALENDAR SCHEDULING METHODS
    /// <summary>
    /// Methods for Schedule Management in the General Calendar
    /// </summary>
    public static DateTime GetWeekStart(DateTime date)
    {
        var daysSinceMonday = ((int)date.DayOfWeek - (int)DayOfWeek.Monday + FcmsConstants.DAYS_IN_WEEK) % FcmsConstants.DAYS_IN_WEEK;
        return date.Date.AddDays(-daysSinceMonday);
    }
    #endregion

    #region CURRICULUM METHODS
    /// <summary>
    /// Methods for Curriculum Generation and Management
    /// </summary>


    #endregion

    #region PAYMENT METHODS
    /// <summary>
    /// Methods for Payment Processing, Fee Management and Financial Reporting
    /// </summary>

    public static SchoolFees? GetFeesForLearningPath(Student student, int learningPathId)
    {
        return student?.SchoolFees?.FirstOrDefault(fees => fees.LearningPathId == learningPathId);
    }

    public static bool IsPaymentReferenceRequired(PaymentMethod paymentMethod)
    {
        return paymentMethod == PaymentMethod.BankTransfer;
    }

    public static double GetOutstandingBroughtForward(List<SchoolFees> studentFees, LearningPath currentLearningPath)
    {
        if (studentFees == null || currentLearningPath == null)
            return 0;

        return studentFees
            .Where(fees => fees.LearningPathId != currentLearningPath.Id &&
                           fees.LearningPath != null &&
                           fees.LearningPath.SemesterStartDate < currentLearningPath.SemesterStartDate)
            .Sum(fees => fees.Balance);
    }

    public static bool IsPaymentWithinBalance(List<SchoolFees> studentFees, SchoolFees schoolFees, double paymentAmount, int excludePaymentId = 0)
    {
        if (schoolFees == null)
            return false;

        double alreadyPaid = schoolFees.Payments
            .Where(payment => payment.Id != excludePaymentId)
            .Sum(payment => payment.Amount);

        return paymentAmount <= GetTotalPayable(studentFees, schoolFees) - alreadyPaid;
    }

    private static List<PaymentDetails> GetPaymentDetails(List<Payment> payments)
    {
        return payments.Select(p => new PaymentDetails
        {
            Date = p.Date,
            Amount = p.Amount,
            PaymentMethod = p.PaymentMethod.ToString(),
            Reference = p.Reference ?? string.Empty,
        }).ToList();
    }

    public static StudentPaymentReportEntry GenerateStudentPaymentReportEntry(Student student, int learningPathId)
    {
        var schoolFees = GetFeesForLearningPath(student, learningPathId);

        if (schoolFees == null)
            throw new ArgumentException("No school fees record found for this student in this learning path.");

        var learningPath = schoolFees.LearningPath;
        var payments = schoolFees.Payments.OrderBy(payment => payment.Date).ToList();
        double broughtForward = GetOutstandingBroughtForward(student.SchoolFees, learningPath);
        double totalPayable = GetTotalPayable(student.SchoolFees, schoolFees);
        double timelyCompletionRate = CalculateWeightedTimelyCompletionRate(new List<SchoolFees> { schoolFees }, totalPayable);

        return new StudentPaymentReportEntry
        {
            DateAndTimeReportGenerated = DateTime.Now,
            StudentFullName = student.Person != null
                ? $"{student.Person.FirstName} {student.Person.LastName}"
                : string.Empty,
            StudentAddress = student.Person?.Address != null
                ? $"{student.Person.Address.Street}, {student.Person.Address.City}, " +
                  $"{student.Person.Address.State}, {student.Person.Address.Country}"
                : string.Empty,
            LearningPathName = learningPath != null
                ? $"{learningPath.EducationLevel} - {learningPath.ClassLevel}"
                : string.Empty,
            AcademicYear = learningPath?.AcademicYear ?? string.Empty,
            Semester = learningPath?.Semester.ToString() ?? string.Empty,
            TermFee = learningPath?.FeePerSemester ?? 0,
            TotalFees = schoolFees.TotalAmount,
            Discount = schoolFees.TotalAdjustments,
            TotalPaid = schoolFees.TotalPaid,
            OutstandingBalance = schoolFees.Balance,
            BroughtForwardOutstanding = broughtForward,
            TotalOutstanding = schoolFees.Balance + broughtForward,
            TotalPayable = totalPayable,
            StudentPaymentCompletionRate = CalculatePaymentCompletionRate(schoolFees.TotalPaid, totalPayable),
            StudentTimelyCompletionRate = timelyCompletionRate,
            PaymentDetails = GetPaymentDetails(payments)
        };
    }

    public static double CalculatePaymentCompletionRate(double totalPaid, double totalFees)
    {
        if (totalFees <= 0)
            return FcmsConstants.DEFAULT_COMPLETION_RATE;

        return (totalPaid / totalFees) * FcmsConstants.PERCENTAGE_MULTIPLIER;
    }

    public static double CalculateWeightedTimelyCompletionRate(List<SchoolFees> feesInScope, double totalPayable)
    {
        if (feesInScope == null || totalPayable <= 0)
            return FcmsConstants.DEFAULT_COMPLETION_RATE;

        double timelyValue = 0;

        foreach (var schoolFees in feesInScope)
        {
            if (schoolFees.LearningPath == null)
                continue;

            double termDurationDays =
                (schoolFees.LearningPath.SemesterEndDate - schoolFees.LearningPath.SemesterStartDate).TotalDays;

            if (termDurationDays <= 0)
                continue;

            foreach (var payment in schoolFees.Payments)
            {
                double daysElapsed = (payment.Date - schoolFees.LearningPath.SemesterStartDate).TotalDays;
                double clampedDays = Math.Clamp(daysElapsed, 0, termDurationDays);
                double earliness = 1 - (clampedDays / termDurationDays);

                timelyValue += payment.Amount * earliness;
            }
        }

        double rate = (timelyValue / totalPayable) * FcmsConstants.PERCENTAGE_MULTIPLIER;

        return Math.Clamp(rate, FcmsConstants.DEFAULT_COMPLETION_RATE, FcmsConstants.PERCENTAGE_MULTIPLIER);
    }

    public static SchoolPaymentReportEntry GenerateSchoolPaymentReport(List<LearningPath> currentLearningPaths, List<SchoolFees> allStudentFees)
    {
        if (currentLearningPaths == null || !currentLearningPaths.Any() || allStudentFees == null)
            return new SchoolPaymentReportEntry();

        var currentLearningPathIds = currentLearningPaths.Select(learningPath => learningPath.Id).ToHashSet();
        var summary = CalculateSchoolPaymentSummary(currentLearningPaths, allStudentFees);
        var firstLearningPath = currentLearningPaths.First();

        return new SchoolPaymentReportEntry
        {
            AcademicYear = firstLearningPath.AcademicYear,
            Semester = firstLearningPath.Semester.ToString(),
            SemesterStartDate = currentLearningPaths.Min(learningPath => learningPath.SemesterStartDate),
            SemesterEndDate = currentLearningPaths.Max(learningPath => learningPath.SemesterEndDate),
            DateAndTimeReportGenerated = DateTime.Now,
            TotalStudents = summary.TotalStudents,
            TotalSchoolFeesAmount = summary.TotalExpectedRevenue,
            TotalAmountPaid = summary.TotalAmountReceived,
            TotalOutstanding = summary.TotalOutstanding,
            TotalBroughtForwardOutstanding = summary.TotalBroughtForwardOutstanding,
            SchoolPaymentCompletionRate = summary.PaymentCompletionRate,
            SchoolTimelyCompletionRate = summary.TimelyCompletionRate
        };
    }

    public static LearningPathPaymentReportEntry GenerateLearningPathPaymentReport(LearningPath learningPath, List<SchoolFees> allStudentFees, List<SchoolFees> feesInPath)
    {
        if (learningPath == null || allStudentFees == null || feesInPath == null)
            return new LearningPathPaymentReportEntry();

        var summary = CalculateLearningPathPaymentSummary(learningPath, allStudentFees, feesInPath, feesInPath.Count);

        return new LearningPathPaymentReportEntry
        {
            AcademicYear = learningPath.AcademicYear,
            Semester = learningPath.Semester.ToString(),
            LearningPathName = $"{learningPath.EducationLevel} - {learningPath.ClassLevel}",
            SemesterStartDate = learningPath.SemesterStartDate,
            SemesterEndDate = learningPath.SemesterEndDate,
            ReportGeneratedDateAndTime = DateTime.Now,
            TotalStudentsInPath = summary.StudentCount,
            TotalFeesForPath = summary.ExpectedRevenue,
            TotalPaidForPath = summary.TotalPaid,
            OutstandingForPath = summary.Outstanding,
            LearningPathPaymentCompletionRate = summary.PaymentCompletionRate,
            LearningPathTimelyCompletionRateInPath = summary.TimelyCompletionRate
        };
    }

    public static LearningPathPaymentSummary CalculateLearningPathPaymentSummary(LearningPath learningPath, List<SchoolFees> allStudentFees, List<SchoolFees> feesInPath, int enrolledStudentCount)
    {
        if (learningPath == null || allStudentFees == null || feesInPath == null)
            return new LearningPathPaymentSummary();

        double expectedRevenue = feesInPath.Sum(fees => GetTotalPayable(
            allStudentFees.Where(sibling => sibling.StudentId == fees.StudentId).ToList(),
            fees));

        double totalPaid = feesInPath.Sum(fees => fees.TotalPaid);

        return new LearningPathPaymentSummary
        {
            ExpectedRevenue = expectedRevenue,
            TotalPaid = totalPaid,
            Outstanding = expectedRevenue - totalPaid,
            PaymentCompletionRate = CalculatePaymentCompletionRate(totalPaid, expectedRevenue),
            TimelyCompletionRate = CalculateWeightedTimelyCompletionRate(feesInPath, expectedRevenue),
            LastPaymentDate = feesInPath
                .SelectMany(fees => fees.Payments)
                .OrderByDescending(payment => payment.Date)
                .Select(payment => (DateTime?)payment.Date)
                .FirstOrDefault(),
            StudentCount = enrolledStudentCount,
            FeePerSemester = learningPath.FeePerSemester
        };
    }

    public static SchoolPaymentSummary CalculateSchoolPaymentSummary(List<LearningPath> currentLearningPaths, List<SchoolFees> allStudentFees)
    {
        var summary = new SchoolPaymentSummary();

        if (currentLearningPaths == null || allStudentFees == null)
            return summary;

        var currentLearningPathIds = currentLearningPaths.Select(learningPath => learningPath.Id).ToHashSet();

        var currentFees = allStudentFees
            .Where(fees => currentLearningPathIds.Contains(fees.LearningPathId))
            .ToList();

        var feesByStudent = allStudentFees
            .GroupBy(fees => fees.StudentId)
            .ToDictionary(group => group.Key, group => group.ToList());

        var currentRowPerStudent = currentFees
            .GroupBy(fees => fees.StudentId)
            .Select(group => group.First())
            .ToList();

        summary.TotalLearningPaths = currentLearningPaths.Count;
        summary.TotalStudents = currentRowPerStudent.Count;

        summary.TotalBroughtForwardOutstanding = currentRowPerStudent.Sum(fees =>
            fees.LearningPath == null
                ? 0
                : GetOutstandingBroughtForward(feesByStudent[fees.StudentId], fees.LearningPath));

        summary.TotalExpectedRevenue =
            currentFees.Sum(fees => fees.TotalAmount) + summary.TotalBroughtForwardOutstanding;

        summary.TotalAmountReceived = currentFees.Sum(fees => fees.TotalPaid);
        summary.TotalOutstanding = summary.TotalExpectedRevenue - summary.TotalAmountReceived;

        var currentPositions = currentFees
            .Select(fees => new
            {
                TotalPayable = GetTotalPayable(feesByStudent[fees.StudentId], fees),
                CarriedForward = GetCarriedForward(feesByStudent[fees.StudentId], fees)
            })
            .ToList();

        summary.FullyPaidStudents = currentPositions.Count(position =>
            position.TotalPayable > 0 && position.CarriedForward <= 0);

        summary.StudentsWithBalance = currentPositions.Count(position =>
            position.TotalPayable > 0 && position.CarriedForward > 0);

        summary.PaymentCompletionRate =
            CalculatePaymentCompletionRate(summary.TotalAmountReceived, summary.TotalExpectedRevenue);

        summary.TimelyCompletionRate =
            CalculateWeightedTimelyCompletionRate(currentFees, summary.TotalExpectedRevenue);

        return summary;
    }

    public static SchoolPaymentReportEntry GenerateArchivedSchoolPaymentReport(ArchivedSchoolPaymentSummary archive)
    {
        return new SchoolPaymentReportEntry
        {
            AcademicYear = archive.AcademicYear,
            Semester = archive.Semester.ToString(),
            SemesterStartDate = archive.SemesterStartDate,
            SemesterEndDate = archive.SemesterEndDate,
            DateAndTimeReportGenerated = archive.ArchivedDate,
            TotalStudents = archive.TotalStudents,
            TotalSchoolFeesAmount = archive.TotalExpectedRevenue,
            TotalAmountPaid = archive.TotalAmountReceived,
            TotalOutstanding = archive.TotalOutstandingBalance,
            TotalBroughtForwardOutstanding = archive.TotalBroughtForwardOutstanding,
            SchoolPaymentCompletionRate = archive.SchoolWidePaymentCompletionRate,
            SchoolTimelyCompletionRate = archive.SchoolWideTimelyCompletionRate
        };
    }

    public static LearningPathPaymentReportEntry GenerateArchivedLearningPathPaymentReport(ArchivedLearningPathPayment archive)
    {
        return new LearningPathPaymentReportEntry
        {
            LearningPathName = $"{archive.EducationLevel} - {archive.ClassLevel}",
            AcademicYear = archive.AcademicYear,
            Semester = archive.Semester.ToString(),
            SemesterStartDate = archive.SemesterStartDate,
            SemesterEndDate = archive.SemesterEndDate,
            ReportGeneratedDateAndTime = archive.ArchivedDate,
            TotalStudentsInPath = archive.TotalStudentsInPath,
            TotalFeesForPath = archive.LearningPathExpectedRevenue,
            TotalPaidForPath = archive.TotalPaid,
            OutstandingForPath = archive.Outstanding,
            LearningPathPaymentCompletionRate = archive.LearningPathPaymentCompletionRate,
            LearningPathTimelyCompletionRateInPath = archive.LearningPathTimelyCompletionRate
        };
    }

    public static StudentPaymentReportEntry GenerateArchivedStudentPaymentReport(ArchivedStudentPayment archive, List<ArchivedPaymentDetail> paymentDetails)
    {
        if (archive == null)
            return new StudentPaymentReportEntry();

        return new StudentPaymentReportEntry
        {
            DateAndTimeReportGenerated = archive.ArchivedDate,
            StudentFullName = archive.StudentName,
            StudentAddress = archive.StudentAddress,
            LearningPathName = archive.LearningPathName,
            AcademicYear = archive.AcademicYear,
            Semester = archive.Semester.ToString(),

            TermFee = archive.TermFee,
            Discount = archive.Discount,
            TotalFees = archive.TotalFees,
            BroughtForwardOutstanding = archive.BroughtForward,
            TotalPayable = archive.TotalPayable,
            TotalPaid = archive.TotalPaid,
            OutstandingBalance = archive.OutstandingBalance,
            TotalOutstanding = archive.CarriedForward,

            StudentPaymentCompletionRate = archive.PaymentCompletionRate,
            StudentTimelyCompletionRate = archive.TimelyCompletionRate,

            PaymentDetails = paymentDetails == null
                ? new List<PaymentDetails>()
                : paymentDetails.Select(detail => new PaymentDetails
                {
                    Date = detail.Date,
                    Amount = detail.Amount,
                    PaymentMethod = detail.PaymentMethod.ToString(),
                    Reference = detail.Reference
                }).ToList()
        };
    }

    public static double GetTotalPayable(List<SchoolFees> studentFees, SchoolFees fees)
    {
        if (fees == null)
            return 0;

        double broughtForward = fees.LearningPath == null
            ? 0
            : GetOutstandingBroughtForward(studentFees, fees.LearningPath);

        return fees.TotalAmount + broughtForward;
    }

    public static double GetCarriedForward(List<SchoolFees> studentFees, SchoolFees fees)
    {
        if (fees == null)
            return 0;

        return GetTotalPayable(studentFees, fees) - fees.TotalPaid;
    }

    public static StudentFeeLedger GenerateStudentFeeLedger(Student student)
    {
        var ledger = new StudentFeeLedger
        {
            DateAndTimeLedgerGenerated = DateTime.Now
        };

        if (student == null)
            return ledger;

        var allFees = student.SchoolFees ?? new List<SchoolFees>();

        var ledgerRows = allFees
            .Where(fees => fees.LearningPath != null)
            .OrderBy(fees => fees.LearningPath!.SemesterStartDate)
            .ToList();

        foreach (var fees in ledgerRows)
        {
            ledger.Entries.Add(new StudentFeeLedgerEntry
            {
                AcademicYear = fees.LearningPath!.AcademicYear,
                ClassLevel = fees.LearningPath.ClassLevel,
                Semester = fees.LearningPath.Semester,
                BroughtForward = GetOutstandingBroughtForward(allFees, fees.LearningPath),
                TermFee = fees.LearningPath.FeePerSemester,
                Discount = fees.TotalAdjustments,
                TermPayable = fees.TotalAmount,
                TotalPayable = GetTotalPayable(allFees, fees),
                Paid = fees.TotalPaid,
                CarriedForward = GetCarriedForward(allFees, fees)
            });
        }

        ledger.ClosingBalance = ledger.Entries.LastOrDefault()?.CarriedForward ?? 0;

        return ledger;
    }

    public static bool IsPaymentPeriodEditable(LearningPath? learningPath, AcademicPeriod? currentPeriod)
    {
        if (learningPath == null || currentPeriod == null)
            return false;

        return learningPath.AcademicPeriodId == currentPeriod.Id;
    }
    #endregion

    #region GRADING METHODS
    /// <summary>
    /// Methods for Grading, Grade Calculations and Academic Performance
    /// </summary>

    // Recalculate the total grade for a course based on its test grades and configuration
    public static void RecalculateCourseGrade(CourseGrade courseGrade)
    {
        if (courseGrade?.GradingConfiguration == null || courseGrade.TestGrades == null || !courseGrade.TestGrades.Any())
        {
            if (courseGrade != null)
            {
                courseGrade.TotalGrade = 0;
                courseGrade.FinalGradeCode = "F";
            }
            return;
        }

        var config = courseGrade.GradingConfiguration;
        var homeworkGrades = courseGrade.TestGrades.Where(tg => tg.GradeType == GradeType.Homework);
        var quizGrades = courseGrade.TestGrades.Where(tg => tg.GradeType == GradeType.Quiz);
        var examGrades = courseGrade.TestGrades.Where(tg => tg.GradeType == GradeType.Exam);

        double homeworkAvg = homeworkGrades.Any() ? homeworkGrades.Average(g => g.Score) : 0;
        double quizAvg = quizGrades.Any() ? quizGrades.Average(g => g.Score) : 0;
        double examAvg = examGrades.Any() ? examGrades.Average(g => g.Score) : 0;

        double weightedSum = (homeworkAvg * config.HomeworkWeightPercentage / FcmsConstants.PERCENTAGE_MULTIPLIER) +
                             (quizAvg * config.QuizWeightPercentage / FcmsConstants.PERCENTAGE_MULTIPLIER) +
                             (examAvg * config.FinalExamWeightPercentage / FcmsConstants.PERCENTAGE_MULTIPLIER);

        courseGrade.TotalGrade = Math.Round(weightedSum, FcmsConstants.GRADE_ROUNDING_DIGIT);
        courseGrade.FinalGradeCode = GetGradeCode(courseGrade.TotalGrade);
    }

    // Map a total grade to its letter grade code
    public static string GetGradeCode(double totalGrade)
    {
        return totalGrade switch
        {
            >= FcmsConstants.A_GRADE_MIN => "A",
            >= FcmsConstants.B_GRADE_MIN => "B",
            >= FcmsConstants.C_GRADE_MIN => "C",
            >= FcmsConstants.D_GRADE_MIN => "D",
            >= FcmsConstants.E_GRADE_MIN => "E",
            _ => "F",
        };
    }

    public static double CalculatePromotionGrade(Dictionary<Semester, double> semesterGrades)
    {
        return semesterGrades.Any()
            ? Math.Round(semesterGrades.Values.Average(), FcmsConstants.GRADE_ROUNDING_DIGIT)
            : 0;
    }

    // Compute final semester grade for each course for each student in a learning path
    public static void FinalizeSemesterGrades(LearningPath learningPath)
    {
        if (learningPath == null)
            throw new ArgumentNullException(nameof(learningPath), "Learning Path cannot be null.");

        foreach (var student in learningPath.Students)
        {
            foreach (var course in CourseDefaults.GetCourseNames(learningPath.EducationLevel))
            {
                var courseGrade = student.CourseGrades.FirstOrDefault(cg =>
                    cg.Course == course && cg.LearningPathId == learningPath.Id);

                if (courseGrade != null)
                {
                    RecalculateCourseGrade(courseGrade);
                    courseGrade.IsFinalized = true;
                }
                else
                {
                    var gradingConfig = learningPath.CourseGradingConfigurations
                        .FirstOrDefault(c => c.Course == course);

                    student.CourseGrades.Add(new CourseGrade
                    {
                        Course = course,
                        TotalGrade = 0,
                        FinalGradeCode = "F",
                        LearningPathId = learningPath.Id,
                        StudentId = student.Id,
                        GradingConfiguration = gradingConfig,
                        IsFinalized = true
                    });
                }
            }
        }
    }

    // Compute Semester overall grade average for a student
    public static double CalculateSemesterOverallGrade(Student student, LearningPath learningPath)
    {
        if (student == null)
            throw new ArgumentNullException(nameof(student), "Student cannot be null.");

        var courseGrades = student.CourseGrades
            .Where(cg => cg.LearningPathId == learningPath.Id && cg.TotalGrade > 0)
            .ToList();

        if (!courseGrades.Any())
            return 0;

        return Math.Round(courseGrades.Average(cg => cg.TotalGrade), FcmsConstants.GRADE_ROUNDING_DIGIT);
    }

    //method to arrange CalculateSemesterOverallGrade() of all students in a learning path in descending order
    public static List<(Student Student, double SemesterGrade)> RankStudentsBySemesterGrade(LearningPath learningPath)
    {
        if (learningPath == null)
            throw new ArgumentNullException(nameof(learningPath), "Learning path cannot be null.");

        if (learningPath.Students == null || learningPath.Students.Count == 0)
            return new List<(Student, double)>();

        var studentGrades = learningPath.Students
            .Select(student => (Student: student, SemesterGrade: CalculateSemesterOverallGrade(student, learningPath)))
            .OrderByDescending(sg => sg.SemesterGrade)
            .ToList();

        return studentGrades;
    }

    public static (string CourseName, double Grade) GetHighestCourseGrade(Student student, int learningPathId)
    {
        var courseGrades = student.CourseGrades
            .Where(cg => cg.LearningPathId == learningPathId && cg.TotalGrade > 0)
            .OrderByDescending(cg => cg.TotalGrade)
            .FirstOrDefault();

        return courseGrades != null
            ? (courseGrades.Course, courseGrades.TotalGrade)
            : ("N/A", 0);
    }

    public static (string CourseName, double Grade) GetLowestCourseGrade(Student student, int learningPathId)
    {
        var courseGrades = student.CourseGrades
            .Where(cg => cg.LearningPathId == learningPathId && cg.TotalGrade > 0)
            .OrderBy(cg => cg.TotalGrade)
            .FirstOrDefault();

        return courseGrades != null
            ? (courseGrades.Course, courseGrades.TotalGrade)
            : ("N/A", 0);
    }

    public static double CalculateWeightedContribution(CourseGrade courseGrade, GradeType gradeType, double weightPercentage)
    {
        if (courseGrade == null) return FcmsConstants.DEFAULT_COMPLETION_RATE;

        var grades = courseGrade.TestGrades.Where(g => g.GradeType == gradeType).ToList();
        if (!grades.Any()) return FcmsConstants.DEFAULT_COMPLETION_RATE;

        var average = grades.Average(g => g.Score);
        var contribution = (average / FcmsConstants.PERCENTAGE_MULTIPLIER) * weightPercentage;

        return Math.Round(contribution, FcmsConstants.GRADE_ROUNDING_DIGIT);
    }

    public static LearningPathGradeReport GenerateLearningPathGradeReport(LearningPath learningPath)
    {
        if (learningPath == null)
            throw new ArgumentNullException(nameof(learningPath), "Learning path cannot be null.");

        var report = new LearningPathGradeReport
        {
            LearningPath = learningPath,
            Semester = learningPath.Semester,
            IsFinalized = false
        };

        foreach (var student in learningPath.Students)
        {
            var semesterGrade = CalculateSemesterOverallGrade(student, learningPath);
            report.StudentSemesterGrades[student] = semesterGrade;
        }

        report.RankedStudents = report.StudentSemesterGrades
            .Select(kvp => new StudentGradeSummary
            {
                Student = kvp.Key,
                SemesterOverallGrade = kvp.Value
            })
            .OrderByDescending(sg => sg.SemesterOverallGrade)
            .ToList();

        return report;
    }
    #endregion

    #region ATTENDANCE METHODS
    /// <summary>
    /// Methods for Attendance Management and Reporting
    /// </summary>

    // Calculate attendance rate as a percentage
    public static double CalculateAttendanceRate(int presentCount, int totalCount)
    {
        if (totalCount == 0) return 0;
        return Math.Round((double)presentCount / totalCount * FcmsConstants.PERCENTAGE_MULTIPLIER, 1);
    }

    public static (int presentDays, int totalDays, double attendanceRate) CalculateStudentAttendance(List<DailyAttendanceLogEntry> attendanceLog, int studentId)
    {
        if (attendanceLog == null || !attendanceLog.Any())
            return (0, 0, 0);

        var totalDays = attendanceLog.Count;
        var presentDays = attendanceLog.Count(log =>
            log.PresentStudents?.Any(s => s.Id == studentId) == true);

        var rate = CalculateAttendanceRate(presentDays, totalDays);

        return (presentDays, totalDays, rate);
    }

    // Generate semester attendance report for a learning path
    public static SemesterAttendanceReport GenerateSemesterAttendanceReport(LearningPath learningPath)
    {
        if (learningPath == null)
            throw new ArgumentNullException(nameof(learningPath), "Learning path cannot be null.");

        var report = new SemesterAttendanceReport
        {
            LearningPathId = learningPath.Id,
            LearningPathName = "",
            StartDate = learningPath.SemesterStartDate,
            EndDate = learningPath.SemesterEndDate
        };

        if (learningPath.AttendanceLog == null || !learningPath.AttendanceLog.Any())
        {
            return report;
        }

        var attendanceDates = learningPath.AttendanceLog
            .Select(log => log.TimeStamp.Date)
            .Distinct()
            .OrderBy(date => date)
            .ToList();

        report.AttendanceDates = attendanceDates;

        var allStudents = learningPath.Students ?? new List<Student>();

        foreach (var student in allStudents)
        {
            var studentAttendance = new StudentSemesterAttendance
            {
                StudentId = student.Id,
                StudentName = $"{student.Person.FirstName} {student.Person.LastName}",
            };

            foreach (var date in attendanceDates)
            {
                var dayLog = learningPath.AttendanceLog.FirstOrDefault(log => log.TimeStamp.Date == date);
                if (dayLog != null)
                {
                    var wasPresent = dayLog.PresentStudents?.Any(s => s.Id == student.Id) == true;
                    studentAttendance.AttendanceByDate[date] = wasPresent;
                }
            }

            report.Students.Add(studentAttendance);
        }

        return report;
    }
    #endregion

    #region SEMESTER TRANSITION METHODS
    /// <summary>
    /// Methods for Student Progression, Class Level Management and Archiving
    /// </summary>
    public static bool IsLastClassInEducationLevel(EducationLevel educationLevel, ClassLevel classLevel)
    {
        var classLevelMapping = new ClassLevelMapping();
        var mappings = classLevelMapping.GetClassLevelsByEducationLevel();
        if (mappings.TryGetValue(educationLevel, out var levels))
        {
            return levels.LastOrDefault() == classLevel;
        }
        return false;
    }

    public static ClassLevel? GetNextClassLevel(EducationLevel educationLevel, ClassLevel currentClassLevel)
    {
        var classLevelMapping = new ClassLevelMapping();
        var mappings = classLevelMapping.GetClassLevelsByEducationLevel();
        if (mappings.TryGetValue(educationLevel, out var levels))
        {
            var currentIndex = levels.IndexOf(currentClassLevel);
            if (currentIndex >= 0 && currentIndex < levels.Count - 1)
            {
                return levels[currentIndex + 1];
            }
        }
        return null;
    }

    public static (EducationLevel?, ClassLevel?) GetNextEducationLevelAndClass(EducationLevel currentEducationLevel, ClassLevel currentClassLevel)
    {
        var classLevelMapping = new ClassLevelMapping();
        var mappings = classLevelMapping.GetClassLevelsByEducationLevel();
        if (mappings.TryGetValue(currentEducationLevel, out var currentLevels))
        {
            if (currentLevels.LastOrDefault() == currentClassLevel)
            {
                if (currentEducationLevel == EducationLevel.Kindergarten)
                {
                    return (EducationLevel.Primary, ClassLevel.PRI_1);
                }
                if (currentEducationLevel == EducationLevel.Primary)
                {
                    return (EducationLevel.JuniorCollege, ClassLevel.JC_1);
                }
                if (currentEducationLevel == EducationLevel.JuniorCollege)
                {
                    return (EducationLevel.SeniorCollege, ClassLevel.SC_1);
                }
                if (currentEducationLevel == EducationLevel.SeniorCollege)
                {
                    return (null, null);
                }
            }
        }
        return (null, null);
    }

    public static bool ShouldArchiveStudent(EducationLevel educationLevel, ClassLevel classLevel)
    {
        return educationLevel == EducationLevel.SeniorCollege && classLevel == ClassLevel.SC_3;
    }

    // Every report card must carry both teacher and principal remarks before finalization
    public static List<Student> GetStudentsWithIncompleteReportCardRemarks(LearningPath learningPath,List<StudentReportCard> reportCards)
    {
        return learningPath.Students
            .Where(student =>
            {
                var card = reportCards.FirstOrDefault(rc => rc.StudentId == student.Id);
                return card == null ||
                       string.IsNullOrWhiteSpace(card.TeacherRemarks) ||
                       string.IsNullOrWhiteSpace(card.PrincipalRemarks);
            })
            .ToList();
    }
    public static bool IsLearningPathReadOnly(PrincipalApprovalStatus approvalStatus)
    {
        return approvalStatus == PrincipalApprovalStatus.Approved;
    }
    #endregion

    #region QUOTES
    public static Quote? GetRandomQuote(List<Quote> quotes)
    {
        if (quotes == null || !quotes.Any())
            return null;

        var random = new Random();
        var index = random.Next(quotes.Count);

        return quotes[index];
    }
    #endregion

    #region ACADEMIC PERIOD
    /// <summary>
    /// The term a new school most likely wants on a given day: January to March is Second Term,
    /// April to July is Third Term, and August onwards is the new year's First Term.
    /// </summary>
    public static (int academicYearStartYear, Semester semester, DateTime startDate, DateTime endDate) GetDefaultSemesterDates(DateTime today)
    {
        if (today.Month <= FcmsConstants.SEMESTER_2_ENDMONTH)
        {
            return (
                today.Year - 1,
                Semester.Second,
                new DateTime(today.Year, FcmsConstants.SEMESTER_2_STARTMONTH, FcmsConstants.SEMESTER_2_STARTDAY),
                new DateTime(today.Year, FcmsConstants.SEMESTER_2_ENDMONTH, FcmsConstants.SEMESTER_2_ENDDAY)
            );
        }

        if (today.Month <= FcmsConstants.SEMESTER_3_ENDMONTH)
        {
            return (
                today.Year - 1,
                Semester.Third,
                new DateTime(today.Year, FcmsConstants.SEMESTER_3_STARTMONTH, FcmsConstants.SEMESTER_3_STARTDAY),
                new DateTime(today.Year, FcmsConstants.SEMESTER_3_ENDMONTH, FcmsConstants.SEMESTER_3_ENDDAY)
            );
        }

        return (
            today.Year,
            Semester.First,
            new DateTime(today.Year, FcmsConstants.SEMESTER_1_STARTMONTH, FcmsConstants.SEMESTER_1_STARTDAY),
            new DateTime(today.Year, FcmsConstants.SEMESTER_1_ENDMONTH, FcmsConstants.SEMESTER_1_ENDDAY)
        );
    }

    public static (int academicYearStartYear, Semester semester, DateTime semesterStartDate, DateTime semesterEndDate, DateTime? examsStartDate, DateTime? midTermBreakStart, DateTime? midTermBreakEnd)
    GetAcademicPeriodFormDefaults(AcademicPeriod? currentPeriod)
    {
        if (currentPeriod != null)
        {
            return (
                currentPeriod.AcademicYearStart.Year,
                currentPeriod.Semester,
                currentPeriod.SemesterStartDate,
                currentPeriod.SemesterEndDate,
                currentPeriod.ExamsStartDate,
                currentPeriod.MidTermBreakStart,
                currentPeriod.MidTermBreakEnd
            );
        }
        else
        {
            var (academicYearStartYear, semester, startDate, endDate) = GetDefaultSemesterDates(DateTime.Today);
            return (
                academicYearStartYear,
                semester,
                startDate,
                endDate,
                null,
                null,
                null
            );
        }
    }

    /// <summary>
    /// The academic years a form offers: the one today falls in, and the ones after it.
    /// </summary>
    public static List<int> GetSelectableAcademicYears(DateTime today)
    {
        return Enumerable.Range(GetDefaultSemesterDates(today).academicYearStartYear, FcmsConstants.SELECTABLE_ACADEMIC_YEARS).ToList();
    }

    /// <summary>
    /// Null when the selected academic year is the one today falls in; otherwise a warning for the form.
    /// </summary>
    public static string? GetAcademicYearWarning(int academicYearStartYear, DateTime today)
    {
        var yearToday = GetDefaultSemesterDates(today).academicYearStartYear;
        if (academicYearStartYear == yearToday)
        {
            return null;
        }

        return $"Today is in the {yearToday}-{yearToday + 1} academic year, but {academicYearStartYear}-{academicYearStartYear + 1} is selected. Please check.";
    }

    public static bool IsSameTerm(AcademicPeriod? period, int academicYearStartYear, Semester semester)
    {
        return period != null &&
               period.AcademicYearStart.Year == academicYearStartYear &&
               period.Semester == semester;
    }

    /// <summary>
    /// True when the given year and term come after the period.
    /// </summary>
    public static bool IsTermAfter(AcademicPeriod period, int academicYearStartYear, Semester semester)
    {
        if (academicYearStartYear == period.AcademicYearStart.Year)
        {
            return semester > period.Semester;
        }

        return academicYearStartYear > period.AcademicYearStart.Year;
    }

    public static string? GetAcademicPeriodDateError(AcademicPeriod period)
    {
        // the year starts the month after Third Term ends, and leaves one extra month for a late Third Term
        var yearStart = new DateTime(period.AcademicYearStart.Year, FcmsConstants.SEMESTER_3_ENDMONTH, 1).AddMonths(1);
        var yearEnd = yearStart.AddYears(1).AddMonths(1).AddDays(-1);

        if (period.SemesterStartDate < yearStart || period.SemesterEndDate > yearEnd)
        {
            return $"The dates of {period.DisplayName} must fall within its academic year ({yearStart:MMM dd, yyyy} - {yearEnd:MMM dd, yyyy}).";
        }
        if (period.SemesterStartDate >= period.SemesterEndDate)
        {
            return "Semester start date must be before semester end date.";
        }

        if (period.ExamsStartDate.HasValue &&
            (period.ExamsStartDate.Value < period.SemesterStartDate || period.ExamsStartDate.Value > period.SemesterEndDate))
        {
            return "Exams start date must fall within the semester dates.";
        }

        if (!period.MidTermBreakStart.HasValue || !period.MidTermBreakEnd.HasValue)
        {
            return "Mid-term break start and end dates are required.";
        }

        if (period.MidTermBreakStart.Value > period.MidTermBreakEnd.Value)
        {
            return "Mid-term break start date must be on or before its end date.";
        }

        if (period.MidTermBreakStart.Value <= period.SemesterStartDate || period.MidTermBreakEnd.Value >= period.SemesterEndDate)
        {
            return "Mid-term break must fall within the semester dates.";
        }

        if (period.ExamsStartDate.HasValue && period.MidTermBreakEnd.Value >= period.ExamsStartDate.Value)
        {
            return "Mid-term break must end before exams start.";
        }

        return null;
    }


    /// <summary>
    /// Null when a period's term dates overlap none of the other periods; otherwise a message naming the first overlap.
    /// </summary>
    public static string? GetAcademicPeriodOverlapError(AcademicPeriod period, IEnumerable<AcademicPeriod> otherPeriods)
    {
        var overlapping = otherPeriods.FirstOrDefault(other =>
            other.SemesterStartDate.Date <= period.SemesterEndDate.Date &&
            other.SemesterEndDate.Date >= period.SemesterStartDate.Date);

        if (overlapping == null)
        {
            return null;
        }

        return $"These term dates overlap {overlapping.DisplayName} ({overlapping.SemesterStartDate:MMM dd, yyyy} - {overlapping.SemesterEndDate:MMM dd, yyyy}).";
    }
    #endregion

    #region CARRY-OVER METHODS
    /// <summary>
    /// Teaching week of a date within a period, counted from 0 in Monday-to-Friday weeks
    /// from the week the term starts, skipping weeks the mid-term break fully covers.
    /// Null when the date falls in one of those break weeks.
    /// </summary>
    public static int? GetTeachingWeek(DateTime date, AcademicPeriod period)
    {
        var calendarWeek = GetCalendarWeek(date, period.SemesterStartDate);
        var (firstBreakWeek, breakWeekCount) = GetFullBreakWeeks(period);

        if (breakWeekCount == 0 || calendarWeek < firstBreakWeek)
        {
            return calendarWeek;
        }

        if (calendarWeek < firstBreakWeek + breakWeekCount)
        {
            return null;
        }

        return calendarWeek - breakWeekCount;
    }

    /// <summary>
    /// Moves a date from one period's layout to another's: same teaching week, same weekday,
    /// same time. A date inside a full break week of the old layout lands in the new break.
    /// </summary>
    public static DateTime RedateToPeriod(DateTime date, AcademicPeriod fromPeriod, AcademicPeriod toPeriod)
    {
        var timeIntoWeek = date - GetWeekStart(date);
        var targetWeek = GetTargetCalendarWeek(date, fromPeriod, toPeriod);

        return GetWeekStart(toPeriod.SemesterStartDate)
            .AddDays(targetWeek * FcmsConstants.DAYS_IN_WEEK)
            .Add(timeIntoWeek);
    }

    /// <summary>
    /// Everything wrong with a lesson's date in a period. An empty list means the date is fine.
    /// </summary>
    public static List<ScheduleDateIssue> GetScheduleDateIssues(DateTime date, AcademicPeriod period, IEnumerable<DateTime> publicHolidays)
    {
        var day = date.Date;
        var issues = new List<ScheduleDateIssue>();

        if (day.DayOfWeek == DayOfWeek.Saturday || day.DayOfWeek == DayOfWeek.Sunday)
        {
            issues.Add(ScheduleDateIssue.Weekend);
        }

        if (day < period.SemesterStartDate.Date)
        {
            issues.Add(ScheduleDateIssue.BeforeTermStart);
        }

        if (day > period.SemesterEndDate.Date)
        {
            issues.Add(ScheduleDateIssue.AfterTermEnd);
        }

        if (period.ExamsStartDate.HasValue && day >= period.ExamsStartDate.Value.Date)
        {
            issues.Add(ScheduleDateIssue.DuringExams);
        }

        if (period.MidTermBreakStart.HasValue && period.MidTermBreakEnd.HasValue &&
            day >= period.MidTermBreakStart.Value.Date && day <= period.MidTermBreakEnd.Value.Date)
        {
            issues.Add(ScheduleDateIssue.InMidTermBreak);
        }

        if (publicHolidays.Any(holiday => holiday.Date == day))
        {
            issues.Add(ScheduleDateIssue.PublicHoliday);
        }

        return issues;
    }

    /// <summary>
    /// The earlier period of the same term that a lesson date is still laid out in, or null when the date
    /// already belongs to toPeriod. A date belongs to the period whose first week starts nearest to it.
    /// </summary>
    public static AcademicPeriod? GetCarryOverSourcePeriod(DateTime date, AcademicPeriod toPeriod, IEnumerable<AcademicPeriod> periods)
    {
        var nearestPeriod = periods
            .Where(period => period.Semester == toPeriod.Semester && period.SemesterStartDate < toPeriod.SemesterStartDate)
            .Append(toPeriod)
            .OrderBy(period => Math.Abs(GetCalendarWeek(date, period.SemesterStartDate)))
            .ThenByDescending(period => period.SemesterStartDate)
            .First();

        return nearestPeriod == toPeriod ? null : nearestPeriod;
    }

    /// <summary>
    /// Null when every period in a carry-over has its mid-term break set; otherwise a message naming the first one without.
    /// </summary>
    public static string? GetCarryOverBreakError(IEnumerable<AcademicPeriod> periods)
    {
        var periodWithoutBreak = periods.FirstOrDefault(period => !period.MidTermBreakStart.HasValue || !period.MidTermBreakEnd.HasValue);
        if (periodWithoutBreak == null)
        {
            return null;
        }

        return $"Set the mid-term break for {periodWithoutBreak.DisplayName} in School Settings before creating this learning path.";
    }

    /// <summary>
    /// A lesson's new date when the current term's start date or mid-term break changes, or null when it stays put.
    /// Lessons before today never move, and no lesson is moved into the past.
    /// </summary>
    public static DateTime? GetRedatedLessonDate(DateTime date, AcademicPeriod oldPeriod, AcademicPeriod newPeriod, DateTime today)
    {
        if (date < today.Date)
        {
            return null;
        }

        var newDate = RedateToPeriod(date, oldPeriod, newPeriod);
        if (newDate == date || newDate < today.Date)
        {
            return null;
        }

        return newDate;
    }

    private static int GetCalendarWeek(DateTime date, DateTime termStart)
    {
        return (GetWeekStart(date) - GetWeekStart(termStart)).Days / FcmsConstants.DAYS_IN_WEEK;
    }

    private static (int firstWeek, int weekCount) GetFullBreakWeeks(AcademicPeriod period)
    {
        if (!period.MidTermBreakStart.HasValue || !period.MidTermBreakEnd.HasValue)
        {
            return (0, 0);
        }

        var breakStart = period.MidTermBreakStart.Value.Date;
        var breakEnd = period.MidTermBreakEnd.Value.Date;
        var breakStartWeek = GetWeekStart(breakStart);
        var firstFullMonday = breakStart == breakStartWeek ? breakStartWeek : breakStartWeek.AddDays(FcmsConstants.DAYS_IN_WEEK);
        var firstFullFriday = firstFullMonday.AddDays(FcmsConstants.SCHOOL_DAYS_IN_WEEK - 1);

        if (breakEnd < firstFullFriday)
        {
            return (GetCalendarWeek(breakStart, period.SemesterStartDate), 0);
        }

        var weekCount = (breakEnd - firstFullFriday).Days / FcmsConstants.DAYS_IN_WEEK + 1;
        return (GetCalendarWeek(firstFullMonday, period.SemesterStartDate), weekCount);
    }

    private static int GetCalendarWeekForTeachingWeek(int teachingWeek, AcademicPeriod period)
    {
        var (firstBreakWeek, breakWeekCount) = GetFullBreakWeeks(period);

        if (breakWeekCount == 0 || teachingWeek < firstBreakWeek)
        {
            return teachingWeek;
        }

        return teachingWeek + breakWeekCount;
    }

    private static int GetTargetCalendarWeek(DateTime date, AcademicPeriod fromPeriod, AcademicPeriod toPeriod)
    {
        var teachingWeek = GetTeachingWeek(date, fromPeriod);
        if (teachingWeek.HasValue)
        {
            return GetCalendarWeekForTeachingWeek(teachingWeek.Value, toPeriod);
        }

        var (fromFirstBreakWeek, _) = GetFullBreakWeeks(fromPeriod);
        var (toFirstBreakWeek, toBreakWeekCount) = GetFullBreakWeeks(toPeriod);
        var weekIntoBreak = GetCalendarWeek(date, fromPeriod.SemesterStartDate) - fromFirstBreakWeek;

        return toFirstBreakWeek + Math.Min(weekIntoBreak, Math.Max(toBreakWeekCount - 1, 0));
    }
    #endregion

    #region PUBLIC HOLIDAY METHODS
    /// <summary>
    /// Nigeria's national holidays that touch a date range: the fixed dates, Good Friday and Easter Monday,
    /// and the Muslim holidays estimated from the Umm al-Qura calendar until the government announces them.
    /// </summary>
    public static List<PublicHoliday> GetNationalHolidays(DateTime from, DateTime to)
    {
        var holidays = new List<PublicHoliday>();

        for (var year = from.Year; year <= to.Year; year++)
        {
            foreach (var (name, month, day) in FcmsConstants.FIXED_PUBLIC_HOLIDAYS)
            {
                var date = new DateTime(year, month, day);
                holidays.Add(CreateHoliday(name, date, date, PublicHolidayStatus.National));
            }

            var easterSunday = GetEasterSunday(year);
            foreach (var (name, daysFromEaster) in FcmsConstants.EASTER_PUBLIC_HOLIDAYS)
            {
                var date = easterSunday.AddDays(daysFromEaster);
                holidays.Add(CreateHoliday(name, date, date, PublicHolidayStatus.National));
            }
        }

        var hijriCalendar = new UmAlQuraCalendar();
        if (from >= hijriCalendar.MinSupportedDateTime && to <= hijriCalendar.MaxSupportedDateTime)
        {
            for (var hijriYear = hijriCalendar.GetYear(from); hijriYear <= hijriCalendar.GetYear(to); hijriYear++)
            {
                foreach (var (name, hijriMonth, hijriDay, days) in FcmsConstants.MUSLIM_PUBLIC_HOLIDAYS)
                {
                    var date = hijriCalendar.ToDateTime(hijriYear, hijriMonth, hijriDay, 0, 0, 0, 0);
                    holidays.Add(CreateHoliday(name, date, date.AddDays(days - 1), PublicHolidayStatus.Estimated));
                }
            }
        }

        return holidays
            .Where(holiday => holiday.EndDate >= from.Date && holiday.StartDate <= to.Date)
            .OrderBy(holiday => holiday.StartDate)
            .ToList();
    }

    /// <summary>
    /// The national holidays for a term that don't clash with a holiday already on the list.
    /// </summary>
    public static List<PublicHoliday> GetNewNationalHolidays(AcademicPeriod period, IEnumerable<PublicHoliday> existingHolidays)
    {
        return GetNationalHolidays(period.SemesterStartDate, period.SemesterEndDate)
            .Where(holiday => !existingHolidays.Any(existing =>
                existing.StartDate.Date <= holiday.EndDate && existing.EndDate.Date >= holiday.StartDate))
            .ToList();
    }

    /// <summary>
    /// Western Easter Sunday (Anonymous Gregorian algorithm, Meeus/Jones/Butcher).
    /// The numbers below are the algorithm's own coefficients.
    /// </summary>
    public static DateTime GetEasterSunday(int year)
    {
        var a = year % 19;
        var b = year / 100;
        var c = year % 100;
        var d = b / 4;
        var e = b % 4;
        var f = (b + 8) / 25;
        var g = (b - f + 1) / 3;
        var h = (19 * a + b - d - g + 15) % 30;
        var i = c / 4;
        var k = c % 4;
        var l = (32 + 2 * e + 2 * i - h - k) % 7;
        var m = (a + 11 * h + 22 * l) / 451;
        var month = (h + l - 7 * m + 114) / 31;
        var day = (h + l - 7 * m + 114) % 31 + 1;

        return new DateTime(year, month, day);
    }

    /// <summary>
    /// Every date a set of holidays covers, one entry per day.
    /// </summary>
    public static List<DateTime> GetHolidayDates(IEnumerable<PublicHoliday> holidays)
    {
        return holidays
            .SelectMany(holiday => Enumerable
                .Range(0, Math.Max((holiday.EndDate.Date - holiday.StartDate.Date).Days + 1, 0))
                .Select(offset => holiday.StartDate.Date.AddDays(offset)))
            .Distinct()
            .ToList();
    }

    /// <summary>
    /// Null when a holiday can be saved; otherwise the message to show.
    /// </summary>
    public static string? GetPublicHolidayError(PublicHoliday holiday)
    {
        if (string.IsNullOrWhiteSpace(holiday.Name))
        {
            return "Holiday name is required.";
        }

        if (holiday.EndDate.Date < holiday.StartDate.Date)
        {
            return "Holiday end date must be on or after its start date.";
        }

        return null;
    }

    private static PublicHoliday CreateHoliday(string name, DateTime startDate, DateTime endDate, PublicHolidayStatus status)
    {
        return new PublicHoliday { Name = name, StartDate = startDate.Date, EndDate = endDate.Date, Status = status };
    }
    #endregion


    #region AUTHORIZATION METHODS
    /// <summary>
    /// Principal and Admin records can only be managed by Developer and Principal.
    /// </summary>
    public static bool CanManageStaffRole(UserRole staffRole, bool isPrincipalOrAbove)
    {
        if (isPrincipalOrAbove)
        {
            return true;
        }

        return staffRole != UserRole.Developer &&
               staffRole != UserRole.Principal &&
               staffRole != UserRole.Admin;
    }
    #endregion
}
