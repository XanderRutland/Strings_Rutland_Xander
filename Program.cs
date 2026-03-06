namespace Strings_Rutland_Xander
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Please Enter a Single Character.");

            string letter = (Console.ReadLine());

            bool think = Convert.ToBoolean(Console.ReadLine());

            Console.WriteLine("The symbol is a letter: " + think);

            Console.WriteLine("Please Type a sentence.");

            string startStrand = (Console.ReadLine());  

            Console.WriteLine("Enter a word to search for:");
            string search = (Console.ReadLine());

            int ph = startStrand.IndexOf(search);

            int startpoint = 0;
            int length = ph + 10;

            string fin = startStrand.Substring(startpoint, length);

            Console.WriteLine(fin);

            bool isTrue = Convert.ToBoolean(startStrand);

            Console.WriteLine(isTrue);




        }
    }
}