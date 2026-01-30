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


        }
    }
}
