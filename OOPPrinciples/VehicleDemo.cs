namespace OOPPrinciples.VehicleDemo
{
    public class Vehicle
    {
        // TODO 1: Brand, Speed

        public string Brand;
        public long Speed;
        // TODO 2: Start(), Stop(), DisplayInfo()

        public virtual  void DisplayInfo()
        {
            Console.WriteLine($"Brand {this.Brand}... Speed {this.Speed}");
            
        }

        public void Start()
        {
            Console.WriteLine($"{Brand} is starting.");
        }

        public void Stop()
        {
            Console.WriteLine($"{Brand} has stopped.");
        }


    }

    public class Car : Vehicle
    {
        // TODO 3: unique field Seats; override DisplayInfo()

        public int Seats;


        public override void  DisplayInfo()
        {
            Console.WriteLine($"Car-Specifice Brand {this.Brand}... Speed {this.Speed}....Seats{this.Seats}");
        }
    }

    public class Motorcycle : Vehicle
    {
        // TODO 4: unique field (e.g. HasFairing); override DisplayInfo()
         public Boolean HasFairing;

         public override void  DisplayInfo()
        {
            Console.WriteLine($"Motorcycle-Specifice Brand {this.Brand}... Speed {this.Speed}....HasFairing {this.HasFairing}");
        }
    }
}    
    
