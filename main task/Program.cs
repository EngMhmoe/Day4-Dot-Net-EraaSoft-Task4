namespace main_task
{
    #region class Account
    public class Account
    {
        //Step 1  ==>  Create properties
        public string Name { get; set; }

        //public double Balance { get; set; }
        // OR
        public double Balance
        {
            get
            {
                return field;
            }

            set
            {
                if(value >= 0)
                {
                    field = value;
                }
                else
                {
                    field = 0;
                }
            }
        }





        //Step 2  ==>  Create Constractor
        public Account(string name = "Unnamed Account", double balance = 0.0)
        {
            this.Name = name;
            this.Balance = balance;
        }





        //Step 3  ==>  Create Methods
        public virtual bool Deposit(double amount)      //الاداع
        {
            //if (amount <= 0)
            //    return false;
            //else
            //{
            //    Balance += amount;
            //    return true;
            //}

            // OR

            if (amount <= 0)
                return false;

            Balance += amount;
            return true;
        }

        public virtual bool Withdraw(double amount)      //السحب
        {
            if (amount <= 0)
                return false;

            if (Balance - amount >= 0)
            {
                Balance -= amount;
                return true;
            }

            return false;
        }





        //Step 4  ==>  Create ToString Object in Account
        public override string ToString()
        {
            return $"Account is: {Name}, Balance: {Balance}";
        }
    }
    #endregion





    /// <summary>
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// </summary>





    #region class Savings Account
    class SavingsAccount : Account
    {
        //Step 1  ==>  Create New properties
        public double Rate { get; set; }





        //Step 2  ==>  Create Constractor
        public SavingsAccount(string name = "Unnamed Account", double balance = 0.0, double  rate = 0.0) : base(name, balance)
        {
            this.Rate = rate;
        }





        //Step 3  ==>  ده من عندى انا مش مطلوبه فى التاسك
        public override bool Deposit(double amount)
        {
            amount += amount * (Rate / 100);

            return base.Deposit(amount);
        }





        //Step 4  ==>  Create ToString Object in SavingsAccount
        public override string ToString()
        {
            return $"SavingsAccount is: {Name}, Balance: {Balance}";
        }
    }
    #endregion





    /// <summary>
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// </summary>





    #region class Checking Account
    class CheckingAccount : Account
    {
        //Step 1  ==>  Create Constractor
        public CheckingAccount(string name = "Unnamed Account", double balance = 0.0) : base(name, balance)
        {
        }





        //Step 2  ==>  Create Methods
        public override bool Withdraw(double amount)      //السحب
        {
            // اضافه الضريبه
            amount += 1.50;


            //return Cal Method is Withdraw with New amount
            return base.Withdraw(amount);
        }





        //Step 3  ==>  Create ToString Object in CheckingAccount
        public override string ToString()
        {
            return $"CheckingAccount is: {Name}, Balance: {Balance}";
        }
    }
    #endregion





    /// <summary>
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// </summary>

    



    #region class Trust Account
    class TrustAccount : SavingsAccount
    {
        //Step 1 ==>  Create Constractor
        public TrustAccount(string name = "Unnamed Account", double balance = 0.0, double rate = 0.0) : base(name, balance , rate)
        {

        }





        //Step 2  ==>  Create Methods
        public override bool Deposit(double amount)      //الاداع
        {
            const double DepositValue = 50.0;

            if (amount >= 5000)
            {
                amount += DepositValue;

                // OR

                //this.Balance += DepositValue;
            }


            //return Cal Method is Deposit with New amount
            return base.Deposit(amount);
        }

        public override bool Withdraw(double amount)      //السحب
        {
            const double WithdrawalValue = 0.20;

            double WithdrawalCondition = Balance * WithdrawalValue;

            if (amount < WithdrawalCondition)
            {
                //return Cal Method is Withdraw with New amount
                return base.Withdraw(amount);
            }
            return false;
        }





        //Step 3  ==>  Create ToString Object in TrustAccount
        public override string ToString()
        {
            return $"TrustAccount is: {Name}, Balance: {Balance}";
        }
    }
    #endregion





    /// <summary>
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// </summary>
    




    internal class Program
    {
        static void Main(string[] args)
        {
            #region After

            //Create One List From Parent Type (Account)
            var accounts = new List<Account>();



            //Step 1  ==>  Add Object From Account
            accounts.Add(new Account());
            accounts.Add(new Account("Larry" , 1000));
            accounts.Add(item: new Account("Moe", 2000));
            accounts.Add(new Account("Curly", 5000));



            ///////////////////////////////////////////////////////////////////////////////////////////
            ///////////////////////////////////////////////////////////////////////////////////////////



            //Step 2  ==>  Add Object From SavingsAccount
            accounts.Add(new SavingsAccount());
            accounts.Add(new SavingsAccount("Superman"));
            accounts.Add(new SavingsAccount("Batman", 2000));
            accounts.Add(new SavingsAccount("Wonderwoman", 5000, 5.0));



            ///////////////////////////////////////////////////////////////////////////////////////////
            ///////////////////////////////////////////////////////////////////////////////////////////



            //Step 3  ==>  Add Object From CheckingAccount
            accounts.Add(new CheckingAccount());
            accounts.Add(new CheckingAccount("Larry2"));
            accounts.Add(new CheckingAccount("Moe2", 2000));
            accounts.Add(new CheckingAccount("Curly2", 5000));



            ///////////////////////////////////////////////////////////////////////////////////////////
            ///////////////////////////////////////////////////////////////////////////////////////////



            //Step 4  ==>  Add Object From TrustAccount
            accounts.Add(new TrustAccount());
            accounts.Add(new TrustAccount("Superman2"));
            accounts.Add(new TrustAccount("Batman2", 2000));
            accounts.Add(new TrustAccount("Wonderwoman2", 5000, 5.0));



            ///////////////////////////////////////////////////////////////////////////////////////////
            ///////////////////////////////////////////////////////////////////////////////////////////



            //Step 5  ==>  Call Deposit Method
            AccountUtil.Deposit(accounts, 6000);
            AccountUtil.Withdraw(accounts, 2000);
            #endregion
        }
    }





    /// <summary>
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// </summary>





    #region class AccountUtil
    public class AccountUtil
    {
        //Create Methods

        #region Step 1  ==>  Deposit Method
        public static void Deposit(List<Account> accounts, double amount)
        {
            Console.WriteLine("\n=== Depositing =================================");

            foreach (var acc in accounts)
            {
                if (acc.Deposit(amount))
                    Console.WriteLine($"Deposited {amount} to {acc}");
                else
                    Console.WriteLine($"Failed Deposit of {amount} to {acc}");
            }
        }
        #endregion





        #region Step 2  ==>  Withdraw Method
        public static void Withdraw(List<Account> accounts, double amount)
        {
            Console.WriteLine("\n\n\n=== Withdrawing ==============================");
            
            foreach (var acc in accounts)
            {
                if (acc.Withdraw(amount))
                    Console.WriteLine($"Withdrew {amount} from {acc}");
                else
                    Console.WriteLine($"Failed Withdrawal of {amount} from {acc}");
            }
        }
        #endregion

    }
    #endregion





    /// <summary>
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// ///////////////////////////////////////////////////////////////////////////////////////////////////////////
    /// </summary>

}
