namespace linqMethodSyntax
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Student collection
            IList<Student> studentList = new List<Student>() {
                new Student() { StudentID = 1, StudentName = "Frank Furter", Age = 55, Major="Hospitality", Tuition=3500.00} ,
                new Student() { StudentID = 2, StudentName = "Gina Host", Age = 21, Major="Hospitality", Tuition=4500.00 } ,
                new Student() { StudentID = 3, StudentName = "Cookie Crumb",  Age = 21, Major="CIT", Tuition=2500.00 } ,
                new Student() { StudentID = 4, StudentName = "Ima Script",  Age = 48, Major="CIT", Tuition=5500.00 } ,
                new Student() { StudentID = 5, StudentName = "Cora Coder",  Age = 35, Major="CIT", Tuition=1500.00 } ,
                new Student() { StudentID = 6, StudentName = "Ura Goodchild" , Age = 40, Major="Marketing", Tuition=500.00} ,
                new Student() { StudentID = 7, StudentName = "Take Mewith" , Age = 29, Major="Aerospace Engineering", Tuition=5500.00 }
        };
            // Student GPA Collection
            IList<StudentGPA> studentGPAList = new List<StudentGPA>() {
                new StudentGPA() { StudentID = 1,  GPA=4.0} ,
                new StudentGPA() { StudentID = 2,  GPA=3.5} ,
                new StudentGPA() { StudentID = 3,  GPA=2.0 } ,
                new StudentGPA() { StudentID = 4,  GPA=1.5 } ,
                new StudentGPA() { StudentID = 5,  GPA=4.0 } ,
                new StudentGPA() { StudentID = 6,  GPA=2.5} ,
                new StudentGPA() { StudentID = 7,  GPA=1.0 }
            };
            // Club collection
            IList<StudentClubs> studentClubList = new List<StudentClubs>() {
                new StudentClubs() {StudentID=1, ClubName="Photography" },
                new StudentClubs() {StudentID=1, ClubName="Game" },
                new StudentClubs() {StudentID=2, ClubName="Game" },
                new StudentClubs() {StudentID=5, ClubName="Photography" },
                new StudentClubs() {StudentID=6, ClubName="Game" },
                new StudentClubs() {StudentID=7, ClubName="Photography" },
                new StudentClubs() {StudentID=3, ClubName="PTK" },
            };

            //group by gpa and display studentid
            var method1 = studentGPAList.GroupBy(s => s.GPA);

            Console.WriteLine("GPA List:");
            line();
            foreach(var p in method1)
            {
                Console.WriteLine("GPA: {0}", p.Key);
                foreach(var i in p)
                {
                    Console.WriteLine("Student ID: {0}", i.StudentID);
                }
            }
            linebreak();

            //sort by club, group by club, and display studentid
            var method2 = studentClubList.OrderBy(c => c.ClubName).GroupBy(c => c.ClubName);

            Console.WriteLine("Club Member List:");
            line();
            foreach (var p in method2)
            {
                Console.WriteLine("Club: {0}", p.Key);
                foreach (var i in p)
                {
                    Console.WriteLine("Student ID: {0}", i.StudentID);
                }
            }
            linebreak();

            //count the number of students with a GPA btwn 2.5 and 4
            var method3 = studentGPAList.Count(s => s.GPA > 2.5 && s.GPA < 4);

            Console.WriteLine("Number of students with a GPA between 2.5 - 4: " + method3);
            linebreak();

            //average student tuition
            var method4 = studentList.Average(t => t.Tuition);

            Console.WriteLine("Average student tuition: " + Math.Round(method4,2));
            linebreak();

            //highest student tuition
            var method5 = studentList.Where(t => t.Tuition == studentList.Max(t => t.Tuition));

            Console.WriteLine("Highest Tuition:");
            line();
            foreach(var p in method5)
            {
                Console.WriteLine($"Name: {p.StudentName}, Major: {p.Major}, Tuition: {p.Tuition}");
            }
            linebreak();

            //join the student list and student GPA  list on studentid, display student name, major, and gpa
            var method6 = studentList.Join(studentGPAList, s => s.StudentID, g => g.StudentID, (s, g) => new {id = s.StudentID, name = s.StudentName, major = s.Major, gpa = g.GPA});

            Console.WriteLine("Student Information:");
            line();
            foreach(var p in method6)
            {
                Console.WriteLine($"Name: {p.name}, ID: {p.id}, Major: {p.major}, GPA: {p.gpa}");
            }
            linebreak();

            //join the student list and club list and list students in the game club
            var method7 = studentList.Join(studentClubList, s => s.StudentID, c => c.StudentID, (s, c) => new { name = s.StudentName, club = c.ClubName}).Where(c => c.club == "Game");

            Console.WriteLine("Students in the Game Club:");
            line();
            foreach (var p in method7)
            {
                Console.WriteLine(p.name);
            }
        }

        static void line()
        {
            Console.WriteLine("--------------");
        }

        static void linebreak()
        {
            Console.WriteLine();
        }

        public class Student
        {
            public int StudentID { get; set; }
            public string StudentName { get; set; }
            public int Age { get; set; }
            public string Major { get; set; }
            public double Tuition { get; set; }
        }
        public class StudentClubs
        {
            public int StudentID { get; set; }
            public string ClubName { get; set; }
        }
        public class StudentGPA
        {
            public int StudentID { get; set; }
            public double GPA { get; set; }
        }

        
    }
}
