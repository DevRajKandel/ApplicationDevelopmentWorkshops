namespace OOPPrinciples
{
    public class BankAccount
    {
        // TODO 1: private string accountNumber; private double balance;
        private string accountNumber;
        private double balance;
        // TODO 2: constructor taking accountNumber and opening balance (validate balance)

        public BankAccount(string accoutnumber,double openingbalance)
        {
            this.accountNumber = accoutnumber;

            if (openingbalance<0)
            {
                
                Console.WriteLine("Balance beyond acceptable range Exception");
            }

            else
            {
            this.balance = openingbalance;
            }


            
        }
        // TODO 3: public string AccountNumber { get; }
        public string AccountNumber {get
        {return accountNumber;}}

        // TODO 4: public double Balance { get; private set; } with validation in set
        public double Balance
        {
            get{return balance;}
            private set
            {
                if (Balance>=0)
                {
                this.balance = Balance;
                }
                else
                {
                    Console.WriteLine("This is n't valid ");
                }
            }
        }

        
        
        // TODO 5: Deposit(double amount) and Withdraw(double amount) with checks
        public void Deposit(double amount)
        {
            if (amount>=0)
            {this.balance = this.balance+amount;}
            else
            {Console.WriteLine("Invalid Choice");}
        }

        public void Withdraw(double amount)
        {
            if (amount>=0 && amount<=this.balance)
            {
                this.balance-=amount;

            }
            else
            {
                Console.WriteLine("Not a valid entry");
            }
        }


    
    
    }
}