namespace ClassObjectMethods
{
    public class ParameterDemo
    {
        // TODO 1: void Increase(ref int number) — add 10 to number
        public static void Increase(ref int number)
        {
            number+=10;

        }
        // TODO 2: void GetFullName(out string fullname) — assign your full name
        public static void GetFullName(out string fullname)
        {
          fullname = "Dev Raj Kandel";
        }
        // TODO 3: int SumAll(params int[] numbers) — return the total
        public static  int SumAll(params int[] numbers)
        {
           return  numbers.Sum();
           
            
        }
    }
}