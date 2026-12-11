
namespace OOPPrinciples
{
    public class Teacher
    {
        // TODO 1: property Name

        public string Name;
        // TODO 2: virtual Teaching() printing "Teacher teaches in English"
      public virtual void Teaching()
        {
            Console.WriteLine($"Teacher {Name} teaches in English Language");

        }
      
        // TODO 3: SalaryInfo() that cannot be overridden by any child
        //         (omit virtual — non-virtual methods cannot be overridden)
        public void SalaryInfo()
        {
            Console.WriteLine("The salary is NRs 100000");
      }


    }

    public class NepaliTeacher : Teacher
    {
        // TODO 4: override Teaching()

        public override void Teaching()
        {
            Console.WriteLine($"Teacher {this.Name} is teaching Nepali");
        }
    }

    public class EnglishTeacher : Teacher
    {
        // TODO 5: do NOT override Teaching() — inherit it

    
    
    
    }
}