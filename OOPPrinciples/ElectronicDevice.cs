namespace OOPPrinciples
{
    public abstract class ElectronicDevice
    {
        // TODO 1: private fields brand, price (encapsulation)

        private string brand;
        private double price;
        // TODO 2: public properties Brand and Price (get; private set or get-only)
        public string Brand
        {
            get
            {
                return this.brand;
            }
        }

        public double Price
        {
            get
            {
                return this.price;
            }

            private set
            {
                this.price = Price;
            }
            
        }







        // TODO 3: constructor initializing Brand and Price
        public ElectronicDevice(string brandname, double deviceprice)
        {
            this.brand = brandname;
            this.price = deviceprice;

        }


        // TODO 4: abstract void ShowInfo();

        public abstract void ShowInfo();
        
            
            

        
    }


    public class Laptop:ElectronicDevice
    {



         public Laptop(string brand, double price) : base(brand, price)
        {
        }


        public override void  ShowInfo()
        {
            Console.WriteLine($" Laptop Details Brand {this.Brand} and Price {this.Price}");
        }

        public void TurnOnBattery()
        {
            Console.WriteLine($"laptop battery mode is on.");
        }

    }

    public class Smartphone:ElectronicDevice
    {



         public Smartphone(string brand, double price) : base(brand, price)
        {
        }


        public override void  ShowInfo()
        {
            Console.WriteLine($" SMartphone Details Brand {this.Brand} and Price {this.Price}");
        }

        public void TurnOnBattery()
        {
            Console.WriteLine($"Mobile battery mode is on.");
        }

         public void EnableCamera()
        {
            Console.WriteLine($"Camera is on");
        }

        

    }
}