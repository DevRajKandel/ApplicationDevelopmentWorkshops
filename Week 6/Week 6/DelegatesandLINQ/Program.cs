using System.Collections.ObjectModel;
using System.ComponentModel.Design;
using System.Numerics;

namespace DelegatesandLINQ
{

class Program
{
    static void Main()
    {

        // ---- Task 1 ----
    Rectangle rectangle = new Rectangle();
    rectangle.Length = 10;
    rectangle.Breadth = 5;

    Console.WriteLine(rectangle.ShowDetails());
    Console.WriteLine($"Area: {rectangle.GetArea()}");
    Console.WriteLine($"Perimeter: {rectangle.GetPerimeter()}");
    Console.WriteLine();
    Console.WriteLine("Task 2");
       // -- Task 2--

    List<int> numbers = [1,2,3,4,5];
    var squarenumber =  from n in numbers select Math.Pow(n,2);
    foreach(int  eachi in squarenumber)
            {
                Console.WriteLine(eachi);
            }


    List<Book> booklist = new List<Book>();
    booklist.Add(new Book("Harry Potter",1330.343d));
    booklist.Add(new Book("Quantum Mechanics",23.33d));
    booklist.Add(new Book("Harry Potter2",30.343d));
    booklist.Add(new Book("Quantum Mechanics2",1023.33d));
    var bookfilter = from k in booklist where k.Price>=1000 select(k);
     foreach(Book  eachi in bookfilter)
            {
                Console.WriteLine($"Title {eachi.Title} and Price {eachi.Price}$");
            }

   List<Student> students = new List<Student>();
   students.Add(new Student("Nick"));
   students.Add(new Student("Dicki"));
   students.Add(new Student("Dev"));
   students.Add(new Student("Joe"));

    var stufilter = from k in students orderby(k.studname) select(k);
     foreach(Student  eachi in stufilter)
            {
                Console.WriteLine($"{eachi.studname}");
            }         





       






       





    

       
     




       

     


    }
}

}