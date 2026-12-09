namespace ClassObjectMethods
{
    class Program
    {

        
    

        static void Main()
        {

           
        


            // Add Task 1 to Task 6 here, in this order.

            //Task 1

            Student a  = new Student();
            a.age = 12;
            a.name="Dev";
            a.program="Computing";

            Student b = new Student();
            b.age = 22;
            b.name = "Alice";
            b.program="BBA";

            Student.collegeName="Informatics";
        
            Console.WriteLine($"Name {a.name}, Age {a.age}, Program {a.program}");
            Console.WriteLine($"Name {b.name}, Age {b.age}, Program {b.program}");

            Console.WriteLine(Student.collegeName);


            //Task2
            Console.WriteLine("****Task2******");
            Calculator device1  = new Calculator();
           Console.WriteLine(device1.Add(2,3));
           Console.WriteLine(device1.Multiply(22));
            Console.WriteLine(device1.Multiply(22,333));


            Console.WriteLine("****Task3******");
            //Task 3
            int number = 1;
            ParameterDemo.Increase(ref number);
            Console.WriteLine(number);


    


            ParameterDemo.GetFullName(out string fullname);
            Console.WriteLine(fullname);



            Console.WriteLine(ParameterDemo.SumAll([1,2,3,4,5]));

            Console.WriteLine("*****Task 4*****");


            Player a1  = new Player(); //No parameterized constructor

            Player b1 = new Player("Dev",19,22);
            Console. WriteLine($"Playner Name {b1.playerName} id {b1.level} health {b1.health}");


            Console.WriteLine("*****Task 5*****");

            // ---- Task 5 ----
Console.Write("Enter a day (e.g. Sunday): ");
string? dayInput = Console.ReadLine();
string day = dayInput?.Trim() ?? "";

DayType dayType =
    day.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
    day.Equals("Saturday", StringComparison.OrdinalIgnoreCase)
        ? DayType.Weekend
        : DayType.Weekday;

Console.WriteLine($"It is: {dayType}");

Book firstBook = new Book("The Hobbit", "J.R.R. Tolkien", 10.99);
Book secondBook = firstBook with
{
    Title = "The Lord of the Rings",
    Price = 19.99
};

Console.WriteLine($"First book: {firstBook}");
Console.WriteLine($"Second book: {secondBook}");

(string title, string author, double price) = secondBook;
Console.WriteLine($"Deconstructed: {title} | {author} | {price}");
Console.WriteLine();



// ---- Task 6 ----
Console.WriteLine("****Task 6*****");
int marks = ReadNumber("Enter marks: ");
int total = ReadNumber("Enter total: ");

if (total == 0)
{
    Console.WriteLine("Total must be greater than zero.");
}
else
{
    double buggyPercentage = (double)marks / (double)total * 100d;          // BUG: integer division first
    double correctPercentage = (double)marks / total * 100;

    Console.WriteLine($"Buggy percentage (integer division): {buggyPercentage}");
    Console.WriteLine($"Correct percentage: {correctPercentage:F2}%");
    Console.WriteLine("Breakpoints: before and after the calculation; press F10 to step.");
}
Console.WriteLine();
Console.WriteLine("Task 7 is a written research activity — see the workshop document.");

static int ReadNumber(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();
        if (int.TryParse(input, out int value) && value >= 0)
        {
            return value;
        }
        Console.WriteLine("Please enter a valid whole number.");
    }
}

/*
Inheritance Research
with Inheritance, a class can reuse the properties and methods of the parent class and 
thereby the complexity of the program to read for the programmers is greatly reduced.
C# mainly supports different inheritance like single, hybrid, multiple, multi-level,heirarchial.
A child class can replace the functionality of the parent class by overriding with its own custom behaviour
Suppose in a  program, a teacher class is a child class of staff class.
Every teacher is a staff, so a teacher can have properties like staffName, staffId inhertited from
the teacher class. But , also aditionally, a teacher can implement his own unique properties like subjects
etc. A teacher might be required to enroll in a class, which is specfic from the staff property in general.
*/







    


        }
    }
}