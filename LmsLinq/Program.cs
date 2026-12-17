using LmsLinq;
using LmsLinq.Data;
using LmsLinq.Models;

// Pure C# (.NET 10) in-memory LMS — practice LINQ against real-shaped data.
var db = LmsDb.CreateSeeded(seed: 42);



// Q1
void Task1V1()
{
    var t1v1 =
    (from student in db.StudentList
     where student.AdmissionDate.Year == 2025 && (student.User.LastLoginAtUtc == null || student.User.LastLoginAtUtc < DateTime.UtcNow.AddDays(-30))
     orderby student.User.LastLoginAtUtc
     select student)
    .Take(5);
    Console.WriteLine(" \n====== Q1 Verion 1 ==========\n");
    foreach (var item in t1v1)
    {
        Console.WriteLine($"{item.Id}   {item.User.FirstName} {item.User.LastName}   last login: {item.User.LastLoginAtUtc?.ToString() ?? "never"}");
    }
}

void Task1V2()
{
    var t1v2 = db.StudentList
    .Where(student => student.AdmissionDate.Year == 2025 && (student.User.LastLoginAtUtc == null || student.User.LastLoginAtUtc < DateTime.UtcNow.AddDays(-30)))
    .OrderBy(student => student.User.LastLoginAtUtc)
    .Take(5);

    Console.WriteLine(" \n====== Q1 Verion 2 ==========\n");
    foreach (var item in t1v2)
    {
        Console.WriteLine($"{item.Id}   {item.User.FirstName} {item.User.LastName}   last login: {item.User.LastLoginAtUtc?.ToString() ?? "never"}");
    }
}





// Q2
void Task2V1()
{
    var course = (from courseRow in db.CourseList
                  where courseRow.Code == "CS101"
                  select courseRow).First();

    var module = (from moduleRow in db.CourseModuleList
                  where moduleRow.CourseId == course.Id
                  orderby moduleRow.SortOrder
                  select moduleRow).First();

    var lessons = (from lessonRow in db.LessonList
                   where lessonRow.ModuleId == module.Id
                   orderby lessonRow.SortOrder
                   select new
                   {
                       lessonRow.Title,
                       Minutes = lessonRow.EstimatedMinutes ?? 0
                   }).ToList();

    Console.WriteLine(" \n====== Q2 Verion 1 ==========\n");
    foreach (var lesson in lessons)
        Console.WriteLine($"{lesson.Title} ({lesson.Minutes} min)");
}
void Task2V2()
{
    var t2v2Course = db.CourseList
    .Where(course => course.Code == "CS101").First();

    var t2v2CourseModule = t2v2Course.Modules
        .OrderBy(courseModule => courseModule.SortOrder)
        .First();
    var t2v2Lessons = db.LessonList
        .Where(lesson => lesson.ModuleId == t2v2CourseModule.Id)
        .ToList();
    Console.WriteLine(" \n====== Q2 Verion 2 ==========");

    foreach (var lesson in t2v2Lessons)
        Console.WriteLine($"{lesson.Title} ({lesson.EstimatedMinutes ?? 0} min)");
}





// Q3
void Task3()
{
    var sections = db.SectionList
        .Where(section => section.Term.TermCode == "2026-SPRING" && section.Enrollments.Count == 0)
        .Take(5)
        .ToList();

    Console.WriteLine(" \n====== Q3 ==========");
    foreach (var section in sections)
    {
        Console.WriteLine($"{section.SectionCode}     {section.Course.Title}    (capacity {section.Capacity})");
    }
}
void Task4()
{
    var instructors = db.InstructorList
        .Where(instructor => instructor.HireDate.Year < DateTime.UtcNow.AddYears(-5).Year)
        .OrderBy(instructor => instructor.HireDate)
        .Take(5);
    Console.WriteLine(" \n====== Q4 ==========");
    foreach (var instructor in instructors)
    {
        Console.WriteLine($"{instructor.HireDate}    {instructor.User.FirstName} {instructor.User.LastName}    {instructor.AcademicTitle}");
    }
}
void Task5()
{
    var student = db.StudentList
        .Single(studentProfile => studentProfile.StudentNumber == "S202500108");

    const string dayOrder = "SMTWRF";

    var week = db.EnrollmentList
        .Where(enrollment => enrollment.StudentId == student.Id
                 && enrollment.Section.Term.TermCode == "2026-SPRING"
                 && enrollment.EnrollmentStatus.IsActive)
        .SelectMany(enrollment => enrollment.Section.MeetingSlots, (enrollment, slot) => new { enrollment.Section, Slot = slot })
        .OrderBy(item => dayOrder.IndexOf(item.Slot.DayCode))
        .ThenBy(item => item.Slot.StartTime)
        .ToList();

    Console.WriteLine(" \n====== Q5 ==========");

    foreach (var item in week)
    {
        Console.WriteLine(
            $"{item.Slot.DayCode} {item.Slot.StartTime:HH:mm}-{item.Slot.EndTime:HH:mm}  " +
            $"{item.Section.Course.Code} {item.Section.Course.Title}  @ {item.Section.Location}");
    }
}
void Task6()
{
    var instructor = db.InstructorList
        .Where(profile => profile.EmployeeNumber == "EMP-2015-1000").First();

    var sections = db.SectionInstructorList
        .Where(assignment => assignment.InstructorId == instructor.Id && assignment.Section.Term.TermCode == "2026-SPRING")
        .Select(assignment => assignment.Section)
        .ToList();
    Console.WriteLine(" \n====== Q6 ==========");
    foreach (var section in sections)
    {
        Console.WriteLine($"{section.SectionCode}     {section.Enrollments.Count}/{section.Capacity} ({section.Enrollments.Count / (double)section.Capacity * 100:0})%    waitlist 0");
    }

}
void Task7()
{

    var methodSummaries = db.PaymentMethodList
        .Select(paymentMethod => new
        {
            Name = paymentMethod.Name,
            Largest = paymentMethod.Payments.Where(payment => payment.PaymentMethodId == paymentMethod.Id).Max(payment => payment.Amount),
            Currency = paymentMethod.Payments.Where(payment => payment.PaymentMethodId == paymentMethod.Id).Select(payment => payment.CurrencyCode).First(),
            Total = paymentMethod.Payments.Where(payment => payment.PaymentMethodId == paymentMethod.Id).Sum(payment => payment.Amount)

        });
    Console.WriteLine(" \n====== Q7 ==========");
    foreach (var summary in methodSummaries)
    {
        Console.WriteLine($"{summary.Name}   {summary.Total} {summary.Currency}     Largest: {summary.Largest}, ");
    }
}
void Task8()
{
    var currentTerm = db.AcademicTermList
        .Single(term => term.TermCode == "2026-SPRING");

    var res = db.InstructorList
        .Where(instructor =>
        !instructor.SectionAssignments.Any(assignment => assignment.Section.TermId == currentTerm.Id))
        .Take(5);



    Console.WriteLine(" \n====== Q8 ==========");
    foreach (var instructor in res)
    {
        Console.WriteLine($"{instructor.Department.Code}   {instructor.User.FirstName} {instructor.User.LastName}   {instructor.AcademicTitle}");
    }


}
void Task9()
{
    var word = "data";
    var courses = db.CourseList
        .Where(course => course.Title.Contains(word, StringComparison.OrdinalIgnoreCase))
        .Select(course => new { Type = "Course", Name = course.Title, Code = course.Code });
    var programs = db.ProgramList
        .Where(program => program.Name.Contains(word, StringComparison.OrdinalIgnoreCase))
        .Select(program => new { Type = "Program", Name = program.Name, Code = program.Code });
    var departments = db.DepartmentList
        .Where(department => department.Name.Contains(word, StringComparison.OrdinalIgnoreCase))
        .Select(department => new { Type = "Department", Name = department.Name, Code = department.Code });

    var globalList = courses.Concat(programs).Concat(departments).ToList();

    Console.WriteLine(" \n====== Q9 ==========");

    Console.WriteLine($"{globalList.Count} results; Courses tab:");
    foreach (var item in globalList)
    {
        if (item.Type == "Course")
        {
            Console.WriteLine($"{item.Code}  {item.Name}");
        }
    }
    Console.WriteLine($"Programs tab:");
    foreach (var item in globalList)
    {
        if (item.Type == "Program")
        {
            Console.WriteLine($"{item.Code}  {item.Name}");
        }
    }
    Console.WriteLine($"Departments tab:");
    foreach (var item in globalList)
    {
        if (item.Type == "Department")
        {
            Console.WriteLine($"{item.Code}  {item.Name}");
        }
    }

}
void Task10()
{
    var sectionWithFreeSeats = db.SectionList
        .Where(section => section.Term.TermCode == "2026-SPRING")
        .Where(section => section.Capacity > section.Enrollments.Count)
        .ToList();

    if (sectionWithFreeSeats is null) return;
    var nextStudentToPromote = db.EnrollmentList
        .Where(enrollment => sectionWithFreeSeats.Any(section => section.Id == enrollment.SectionId) && enrollment.WaitlistPosition == 1)
        .ToList();

    Console.WriteLine(" \n====== Q10 ==========");
    foreach (var enrollment in nextStudentToPromote)
    {
        Console.WriteLine($"{enrollment.Section.SectionCode}: promote {enrollment.Student.StudentNumber}  (waitlist #1)");
    }

}
void Task11()
{
    var orderedStudents = db.EnrollmentList
        .Where(enrollment => enrollment.EnrollmentStatus.IsActive)
        .OrderBy(enrollment => enrollment.Student.User.LastName)
        .ThenBy(enrollment => enrollment.Student.User.FirstName)
        .ToList();
    int page = 2, size = 10;

    Console.WriteLine(" \n====== Q11 ==========");
    var page2 = orderedStudents.Skip((page - 1) * size).Take(size);
    foreach (var enrollment in page2)
    {
        Console.Write($"{enrollment.Student.User.FirstName}, {enrollment.Student.User.LastName} | ");
    }
}
void Task12()
{
    string invoiceNumber = "INV-2026-SPRING-S202100014";

    var invoice = db.InvoiceList
        .Where(invoiceRecord => invoiceRecord.InvoiceNumber == invoiceNumber)
        .Single();

    Console.WriteLine(" \n====== Q12 ==========");
    foreach (var item in invoice.Items)
    {
        Console.WriteLine($"{item.Description}              {item.LineAmount}");
    }
    Console.WriteLine($"Total = {invoice.TotalAmount}   Paid = {invoice.PaidAmount}     Remaining = {invoice.TotalAmount - invoice.PaidAmount}");


}
void Task13()
{
    var studentsWithUnpaidInvoices = db.InvoiceList
        .Where(invoice => invoice.PaidAmount < invoice.TotalAmount)
        .Select(invoice => invoice.Student)
        .Chunk(100);

    Console.WriteLine(" \n====== Q13 ==========");
    foreach (var batch in studentsWithUnpaidInvoices)
    {
        Console.Write("batch of 100\n\n");
        foreach (var student in batch)
        {
            Console.Write($"{student.User.Email} , ");
        }
        Console.Write("\n\n\n");
    }
}
void Task14()
{

    string studentNumber = "S202400059";
    string programCode = "CS-01";

    var studentProgram = db.ProgramMembershipList
        .Where(programMembership => programMembership.Student.StudentNumber == studentNumber && programMembership.Program.Code == programCode)
        .Single();

    var passedCourses = db.EnrollmentList
        .Where(enrollment => enrollment.ProgramMembershipId == studentProgram.Id && enrollment.FinalScore is not null &&
        enrollment.FinalScore > enrollment.Section.Course.PassingScore)
        .Select(enrollment => enrollment.Section.CourseId)
        .ToList();

    var eligibleCourses = db.EnrollmentList
        .Where(enrollment => enrollment.ProgramMembershipId == studentProgram.Id && (enrollment.FinalScore is null || enrollment.FinalScore < enrollment.Section.Course.PassingScore))
        .Where(enrollment => enrollment.Section.Course.Prerequisites.All(prerequisite => passedCourses.Contains(prerequisite.CourseId)))
        .Select(enrollment => enrollment.Section.Course)
        .ToList();

    Console.WriteLine(" \n====== Q14 ==========");
    Console.WriteLine($"{programCode}, passed {passedCourses.Count}");
    foreach (var course in eligibleCourses)
    {
        Console.Write($"{course.Code}, ");
    }
}
void Task15()
{
    var failedStudents = db.EnrollmentList
        .Where(enrollment => enrollment.Student.CurrentGpa < 2 && enrollment.Section.Term.TermCode == "2026-SPRING")
        .Select(enrollment => enrollment.Student.StudentNumber)
        .ToHashSet();

    var res = db.EnrollmentList
        .Where(enrollment => enrollment.Section.Term.TermCode == "2026-SPRING" && failedStudents.Contains(enrollment.Student.StudentNumber)
        && enrollment.AttendanceRecords.Any(attendance => attendance.AttendanceStatusId == 2))
        .Select(enrollment => new
        {
            enrollment.Student.StudentNumber,
            enrollment.Student.CurrentGpa,
            enrollment.Section.Course.Code
        })
        .OrderBy(item => item.StudentNumber);

    Console.WriteLine(" \n====== Q15 ==========");
    foreach (var item in res)
    {
        Console.WriteLine($"{item.StudentNumber}   {item.CurrentGpa}   {item.Code}");
    }


}
void Task16()
{
    var topStudents = db.EnrollmentList
        .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING"
        && enrollment.AttendanceRecords.All(att => att.AttendanceStatusId == 1) // 1=PRESENT
        && enrollment.AttendanceRecords.Count() > 0);
    Console.WriteLine(" \n====== Q16 ==========");
    foreach (var student in topStudents)
    {
        Console.WriteLine($"{student.Student.StudentNumber}   {student.Section.Course.Code}     ({student.AttendanceRecords.Count()} sessions)");
    }

}
void Task17()
{
    var riskyStudents = db.EnrollmentList
        .Where(enrollment => enrollment.Student.CurrentGpa < 2
        && enrollment.EnrollmentStatus.IsActive
        && enrollment.Section.Term.TermCode == "2026-SPRING")
        .Select(enrollment => enrollment.Student.StudentNumber)
        .ToHashSet();

    var riskyStudents2 = db.InvoiceList
        .Where(invoice => invoice.PaidAmount < invoice.TotalAmount
        && riskyStudents.Contains(invoice.Student.StudentNumber))
        .OrderBy(invoice => invoice.Student.CurrentGpa)
        .ThenBy(invoice => invoice.TotalAmount - invoice.PaidAmount)
        .ToList();

    Console.WriteLine(" \n====== Q17 ==========");
    foreach (var invoice in riskyStudents2)
    {
        Console.WriteLine($"{invoice.Student.StudentNumber}   GPA {invoice.Student.CurrentGpa}  owes {invoice.TotalAmount - invoice.PaidAmount}");
    }
}
void Task18()
{
    // Q18
    var hardestCourses = db.EnrollmentList
        .Where(enrollment => enrollment.Section.Term.TermCode == "2025-SPRING"
                          && enrollment.FinalScore != null)
        .GroupBy(enrollment => enrollment.Section.Course.Code)
        .Select(group => new
        {
            CourseCode = group.Key,
            Average = group.Average(enrollment => enrollment.FinalScore!.Value),
            Min = group.Min(enrollment => enrollment.FinalScore!.Value),
            Max = group.Max(enrollment => enrollment.FinalScore!.Value)
        })
        .OrderBy(item => item.Average)
        .Take(5)
        .ToList();

    Console.WriteLine(" \n====== Q18 ==========");
    foreach (var item in hardestCourses)
    {
        Console.WriteLine($"{item.CourseCode}  avg {item.Average:0.00}  min {item.Min:0.00}  max {item.Max:0.00}");
    }
}
void Task19()
{
    string studentNumber = "S202300178";

    var res = db.EnrollmentList
        .Where(enrollment => enrollment.FinalScore is not null && enrollment.Student.StudentNumber == studentNumber)
        .Select(enrollment => new
        {
            termCode = enrollment.Section.Term.TermCode,
            courseCode = enrollment.Section.Course.Code,
            grade = enrollment.FinalGrade,
            hours = enrollment.Section.Course.CreditHours


        })
        .OrderBy(item => item.termCode)
        .ThenBy(item => item.courseCode);

    Console.WriteLine(" \n====== Q19 ==========");
    foreach (var item in res)
    {
        Console.WriteLine($"{item.termCode}  {item.courseCode}  {item.grade}   {item.hours}");
    }
    Console.WriteLine($"Total Hours Studied = {res.Where(item => item.grade != "F").Sum(item => item.hours)}" +
        $", LastTerm = {res.Last().termCode}");
}
void Task20()
{
    // Q20
    var needExtraSection = db.SectionList
        .Where(section => section.Term.TermCode == "2026-SPRING")
        .GroupBy(section => section.Course.Code)
        .Where(group => group.All(section =>
                            section.Capacity > 0 &&
                            (double)section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 1)
                                / section.Capacity >= 0.8)
                     && group.Any(section =>
                            section.Enrollments.Any(enrollment => enrollment.EnrollmentStatusId == 4)))
        .Select(group => new
        {
            CourseCode = group.Key,
            SectionCount = group.Count(),
            WaitingCount = group.Sum(section =>
                section.Enrollments.Count(enrollment => enrollment.EnrollmentStatusId == 4))
        })
        .OrderByDescending(item => item.SectionCount)
        .ThenByDescending(item => item.WaitingCount)
        .ToList();

    Console.WriteLine(" \n====== Q20 ==========");
    foreach (var item in needExtraSection)
    {
        Console.WriteLine($"{item.CourseCode}: {item.SectionCount} sections");
    }
}





// RunAll
Task1V1();
Task1V2();
Task2V1();
Task2V2();
Task3();
Task4();
Task5();
Task6();
Task7();
Task8();
Task9();
Task10();
Task11();
Task12();
Task13();
Task14();
Task15();
Task16();
Task17();
Task18();
Task19();
Task20();

