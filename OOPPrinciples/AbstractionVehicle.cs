namespace OOPPrinciples.AbstractionDemo
{
    public abstract class Vehicle
    {
        // TODO 1: abstract void StartEngine();

        public abstract void StartEngine();
        // TODO 2: abstract void StopEngine();
        public abstract void StopEngine();
        // TODO 3: void Display() => "This is a vehicle"

        public void Display()
        {
            Console.WriteLine("This is a vehicle");
        }
    }

    public class Car : Vehicle
    {
        // TODO 4: implement both abstract methods
        public override void StartEngine()
        {
            Console.WriteLine("The Car has started");
        }

          public override void StopEngine()
        {
            Console.WriteLine("The Car has stopped");
        }
    }

    public class Bike : Vehicle
    {
        // TODO 5: implement both abstract methods

         public override void StartEngine()
        {
            Console.WriteLine("The Bike has started");
        }

          public override void StopEngine()
        {
            Console.WriteLine("The Bike has stopped");
        }

    }
}

