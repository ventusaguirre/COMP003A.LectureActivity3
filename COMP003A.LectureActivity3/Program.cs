using System.ComponentModel.Design;

namespace COMP003A.LectureActivity3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int currentMonth = DateTime.Now.Month;
            

            Console.WriteLine("SECTION A - Academic Term Identification\nCurrent Month: " + currentMonth);

            if (currentMonth <= 5)
            {
                Console.WriteLine("Spring Term\n");
            }
            else if (currentMonth == 6 || currentMonth == 7)
            {
                Console.WriteLine("Summer Term\n");
            }
            else { Console.WriteLine("Fall Term\n"); }


            Console.Write("SECTION B - Campus Access Check\nEnter your age: ");
            string userAge = Console.ReadLine(); int age = int.Parse(userAge);

            Console.Write("Are you currently enrolled? (yes/no): ");
            string enrolled = Console.ReadLine(); bool isEnrolled = (enrolled == "yes");

            Console.Write("Do you have a valid student ID? (yes/no): ");
            string studentId = Console.ReadLine(); bool hasStudentId = (studentId == "yes");

            if (age >= 18)
            {
                if (isEnrolled && hasStudentId)
                { Console.WriteLine("Campus Access Granted\n"); }
                
                else { Console.WriteLine("Campus Access Denied\n"); }
            }
            else if (age < 18)
            { 
                Console.WriteLine("Campus Access Denied\n"); 
            }


            Console.Write("SECTION C - Semester Code Lookup\nEnter a semester code (SP, SU, FA): ");
            string semesterCode = Console.ReadLine();

            switch (semesterCode)
            {
                case "SP":
                    Console.WriteLine("Spring");
                    break;

                case "SU":
                    Console.WriteLine("Summer");
                    break;

                case "FA":
                    Console.WriteLine("Fall");
                    break;

                default: Console.WriteLine("Invalid semester code");
                    break;

            }
        }
    }
}
