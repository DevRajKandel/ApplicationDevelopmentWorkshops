using System.ComponentModel;

namespace PersonalDetails
{
    class Program
    {
        public static void Main(string[] args)
        {
            // TODO 1: declare one variable per detail.
            //         Text uses string, a whole number uses int.
            //         The first one is done for you.
            string name = "Dev Raj Kandel";
            string address="United Kingdom";
            long contactNumber = 9766612278;
            string email = "dev.kandel.s25@icp.edu.np";
            string college = "London Metropolitan University";
            string course = "BSc Computing";
            string year = "2026";




            // TODO 2: declare a variable for the address, contact number,
            //         email, college, course, and year of study.

            // TODO 3: print a heading line, then one labelled line per detail.
            //         The first two are done for you as a model.
            Console.WriteLine("========== Personal Details ==========");
            Console.WriteLine($"Name          : {name}");
            Console.WriteLine($"Address       : {address}");
            Console.WriteLine($"ContactNo     : {contactNumber}");
            Console.WriteLine($"Email         : {email}");
            Console.WriteLine($"College       : {college}");
            Console.WriteLine($"Course        : {course}");
            Console.WriteLine($"Year          : {year}");

            MotivationalQuote quote = new MotivationalQuote("As above so below.");
            quote.PrintQuote();

            // TODO 4: print a line for every remaining detail.
        }
    }

    
    public class MotivationalQuote
    {
        // TODO 1: declare a field to hold the quote.
        //         The type is string, only this class should be able to use it,
        //         and it is never changed after it is set.

        // TODO 2: write a constructor. It takes one string parameter and
        //         stores that value in the field from TODO 1.
        //         The constructor's name is identical to the class name.


        private readonly string quote;
        public MotivationalQuote(string inputQuote)
        {
            this.quote = inputQuote;

        }
        
        public void PrintQuote()
        {
            // TODO 3: print the heading exactly as
            //         "========== Quote of the Day ==========",
            //         then print the stored quote surrounded by
            //         double-quote characters.
            Console.WriteLine("========== Quote of the Day ==========");
            Console.WriteLine($"\"{this.quote}\"");
        }
    }
}


