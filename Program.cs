using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Threading.Tasks.Dataflow;
using home25;

List<Student> students = new List<Student>
{
new Student { StudentId = 1, Name = "Alice", DateOfBirth = new DateTime(2000, 5, 15) },
new Student { StudentId = 2, Name = "Bob", DateOfBirth = new DateTime(1999, 8, 25) },
new Student { StudentId = 3, Name = "Charlie", DateOfBirth = new DateTime(2001, 3, 10) }
};


List<Course> courses = new List<Course>
{
new Course { CourseId = 101, Title = "Mathematics", Credits = 4 },
new Course { CourseId = 102, Title = "Computer Science", Credits = 3 },
new Course { CourseId = 103, Title = "Physics", Credits = 4 }
};


List<Enrollment> enrollments = new List<Enrollment>
{
new Enrollment { EnrollmentId = 1, StudentId = 1, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 15) },
new Enrollment { EnrollmentId = 2, StudentId = 1, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 20) },
new Enrollment { EnrollmentId = 3, StudentId = 2, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 18) },
new Enrollment { EnrollmentId = 4, StudentId = 3, CourseId = 103, EnrollmentDate = new DateTime(2023, 1, 22) },
new Enrollment { EnrollmentId = 5, StudentId = 3, CourseId = 101, EnrollmentDate = new DateTime(2023, 1, 25) },
new Enrollment { EnrollmentId = 6, StudentId = 3, CourseId = 102, EnrollmentDate = new DateTime(2023, 1, 30) }
};

//Task1
//ex1
/*var mathStudents = students.Join(enrollments, s => s.StudentId, e => e.StudentId, (s, e) => new
{
    StudentId = s.StudentId,
    Name = s.Name,
    BirthDate = s.DateOfBirth,
    CourseId = e.CourseId
}).Where(c => c.CourseId == 101).ToList();

foreach (var student in mathStudents)
{
    Console.WriteLine($"{student.StudentId}\t{student.Name}\t{student.BirthDate}");
}*/

//ex2
/*var mathStudents1 = (from student in students
                     join enrol in enrollments on student.StudentId equals enrol.StudentId
                     where enrol.CourseId == 101
                     select student).ToList();
foreach (var student in mathStudents1)
{
    Console.WriteLine($"{student.StudentId}\t{student.Name}\t{student.DateOfBirth}");
}*/

//Task2
/*var charllieStudent = courses.Join(enrollments, c => c.CourseId, e => e.CourseId, (c, e) => new
{
    CourseId = c.CourseId,
    Title = c.Title,
    Credits = c.Credits,
    StudentId = e.StudentId
}).Where(c => c.StudentId == 3).ToList();
foreach (var course in charllieStudent)
{
    Console.WriteLine($"{course.CourseId}\t{course.Title}\t{course.Credits}");
}*/

//ex2
/*var charllieStudent1 = (from c in courses

                        join en in enrollments on c.CourseId equals en.CourseId
                        where en.StudentId == 1
                        select c).ToList();

foreach (var course in charllieStudent1)
{
    Console.WriteLine($"{course.CourseId}\t{course.Title}\t{course.Credits}");
}*/




//Task3
//ex1
/*var studentCourses = students
    .SelectMany(s => enrollments.Where(e => e.StudentId == s.StudentId),
                (s, e) => new
                {
                    s.StudentId,
                    s.Name,
                    e.CourseId
                })
    .GroupBy(sc => new { sc.StudentId, sc.Name })
    .Where(g => g.Count() > 1) 
    .Select(g => new
    {
        g.Key.StudentId,
        g.Key.Name,
        CourseCount = g.Count()
    })
    .ToList();

foreach (var student in studentCourses)
{
    Console.WriteLine($"{student.StudentId}\t{student.Name}\t{student.CourseCount} courses");
}*/

//ex2
/*var multiCourseStudents =
    (from s in students
     join e in enrollments on s.StudentId equals e.StudentId
     join c in courses on e.CourseId equals c.CourseId
     group c by new { s.StudentId, s.Name } into g
     where g.Count() > 1
     select new
     {
         g.Key.StudentId,
         g.Key.Name,
         CourseCount = g.Count(),
     })
    .ToList();

foreach (var x in multiCourseStudents)
    Console.WriteLine($"{x.StudentId}\t{x.Name}\t{x.CourseCount} courses");*/


//Task4
//ex1
var avg = students.Join(enrollments, s => s.StudentId, en => en.StudentId, (s, en) =>
new
{
    Birth = DateTime.Now.Year-s.DateOfBirth.Year,
    CourseId = en.CourseId
}).GroupBy(gr => new { gr.Birth, gr.CourseId })
.Select(gr => new
{
    GroupId = gr.Key.CourseId,
    Avarage = gr.Average(gr => gr.Birth)
}).Distinct().ToList();
foreach (var c in avg)
{
    Console.WriteLine($"{c.GroupId}\t{c.Avarage}");
}