namespace DelegatesandLINQ
{
public class Rectangle
{
    private double length;
    private double breadth;

    public double Length
    {
        get => length;
        set => length = value;
    }

    public double Breadth
    {
        get => this.breadth;
        set => this.breadth = value;
    }

    public double GetArea() =>  length*breadth;

    public double GetPerimeter()=>  2*(length+breadth);

    public string ShowDetails() =>$"Length: {length}, Breadth: {breadth}";    
    
}


 public class Book
    {
        public string Title { get; set; } = "";
        public double Price { get; set; }

        public Book(string title, double price)
        {
            Title = title;
            Price = price;
        }
    }

    public class Student
    {
        
        public string studname { get; set; }

        public Student(string stundentname)
        {
            studname = stundentname;
        }
    }
}
