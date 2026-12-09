using System.Diagnostics.Tracing;
using System.Globalization;
using VariablesAndDataTypes;

namespace VariablesAndDatatypes
{
    class Program
    {
        static void Main()
        {
            // ---- Task 1: variables and interpolated strings ----

            // TODO 1: declare a variable called userName that holds your name.
            //         Text needs the type string.
            string userName ;

            // TODO 2: declare a variable called luckyNumber holding your
            //         favourite single-digit number. A whole number is int.

            int luckyNumber;


            




            // TODO 3: print ONE line that reads exactly:
            //         Hello, <your name>! Your lucky number is <the number>.
            //         Use string interpolation, not the + operator.

            userName="Dev";
            luckyNumber=7;
            Console.WriteLine($"Hello,  {userName}! Your luck number is {luckyNumber}");



            Console.WriteLine("*********Task 2**********");
            Console.WriteLine($"The area is {new Circle().Area(12)}");
            Console.WriteLine($"The perimeter  is {new Circle().Perimeter(12)}");


            Console.WriteLine("*********Task 3**********");


            // ---- Task 3: data types and type conversion ----

            byte tiny = 200;
            short small = 30000;

            // TODO 4: declare one variable for each of these types and give
            //         it a sensible value:
            //             int, long, float, double, decimal, char, bool
            
            int id = 1;
            long cardNumer = 982423432434L;
            float sin60 = 0.8660f;
            double lightspeed = 300000000d;

            // TODO 5: convert the number 42 into a string, storing the
            //         result in a new variable.
            int num1 = 42;
           string numberconverted = num1.ToString();
        





            // TODO 6: convert the string "3.14" into a double, storing the
            //         result in a new variable.

            string string_pi_value = "3.14";
            double pivalue = double.Parse(string_pi_value);





            // These two lines are done for you as a model.
          

            // TODO 7: print one labelled line for each of the remaining
            //         variables, including the two you converted.
            //         Keep the spacing so the columns line up.

            Console.WriteLine($"byte   = {tiny}      (type: byte)");
            Console.WriteLine($"short  = {small}     (type: short)");
            Console.WriteLine($"integer= {id}      (type: int)");
            Console.WriteLine($"long   = {cardNumer}     (type: long)");
            Console.WriteLine($"float  = {sin60}      (type: float)");
             Console.WriteLine($"double= {lightspeed}      (type: double)");
             Console.WriteLine($"string= {numberconverted}      (type: string)");
             Console.WriteLine($"double= {pivalue}      (type:double)");
             



                 // ---- Task 4: arrays and Array methods ----

            Console.WriteLine("*********Task 4**********");
            int[] numbers = { 42, 7, 19, 3, 88 };

            // TODO 8: print the numbers in their original order on one
            //         line, separated by commas.

            Console.WriteLine(String.Join(",",numbers));


            // TODO 9: sort them ascending with Array.Sort, then print the
            //         line again.
            Array.Sort(numbers);
             Console.WriteLine(String.Join(",",numbers));


            // TODO 10: reverse them with Array.Reverse, then print again.

            Array.Reverse(numbers);
             Console.WriteLine(String.Join(",",numbers));


            // TODO 11: print each element on its own line using a for loop,
            //          showing the index as well as the value.
        int index = 0;
           foreach(int k  in numbers)
            {
                Console.WriteLine($"{k}, the index is {index} ");
                index= index+1;
            }

            // TODO 12: use Array.IndexOf to find the position of 19 and
            //          print it. Then look up 100 and print that too.

            Console.WriteLine(Array.IndexOf(numbers,19));
            Console.WriteLine(Array.IndexOf(numbers,100));


             Console.WriteLine("*********Task 5**********");
             DateTime birthDate = new DateTime(2004, 3, 15);

            // TODO 13: declare a DateTime holding the current date and time,
            //          called today.
            DateTime today = DateTime.Today;



             

            // TODO 14: subtract birthDate from today. The result is a
            //          TimeSpan — name it ageSpan.
            //          Subtracting two DateTimes gives you a TimeSpan, so
            //          there is nothing to convert explicitly.
                TimeSpan ageSpan = today - birthDate;


            // TODO 15: work out the age in whole years from the TimeSpan and
            //          store it in an int called years.
            //          ageSpan.TotalDays / 365.25 gives a decimal number of
            //          years — cast it to int to drop the fraction.
            int years = (int)(ageSpan.TotalDays/365.25f);








            // TODO 16: print your birth date, today's date, your age in
            //          years, and your birth date plus 10 days.

            Console.WriteLine($"Birthdate:  {birthDate}, Today: {today}, Age: {years} , extradays: {birthDate.AddDays(10)}");





            Console.WriteLine("Task 6");



        
            List<string> fruits = new() { "Apple", "Mango", "Banana" };

            // TODO 17: add one more fruit to the end of the list.

            fruits.Add("Avocado");


            // TODO 18: remove one fruit from the list.
            fruits.Remove("Banana");


            // TODO 19: print every remaining fruit on its own line using a
            //          foreach loop.

            foreach(string x in fruits)
            {
                Console.WriteLine(x);
            }

            // TODO 20: declare a Dictionary<int, string> called byId whose
            //          keys are 1, 2 and 3 and whose values are fruit names.

            Dictionary<int, string> dicfruits = new Dictionary<int, string>
            {
            { 1, "Banana" },
            { 2, "Apple" },
            {3, "Orange"},
            
            };


            

            // TODO 21: add a fourth entry, then print every key-value pair
            //          using a foreach loop over the dictionary.


            Console.WriteLine("**************Task 6********");


            dicfruits.Add(4,"Avocado");
            foreach(KeyValuePair<int,string> eachkeyvalue  in dicfruits)
            {
                Console.WriteLine($"{eachkeyvalue.Key}--->{eachkeyvalue.Value}");
            
            }
            








             
    
        


        }
    }
}

