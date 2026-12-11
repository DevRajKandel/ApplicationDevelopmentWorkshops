namespace OOPPrinciples
{
    public class Printer
    {
        // TODO 1: Print(string message)
        // TODO 2: Print(int number)
        // TODO 3: Print(string message, int count) — print message count times


        public void Print(string message)
        {
            Console.WriteLine($"Message {message}");
        }

        public void Print(int number)
        {
            {
            Console.WriteLine($"Number {number}");
        }

        }

        public void Print(string message, int count)
        {
          {
            Console.WriteLine($"Message {message} Count {count}");
        }

        }
    }
}