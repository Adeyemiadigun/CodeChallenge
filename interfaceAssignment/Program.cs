ICentralAtm acct1 = new GhostBank("Mubarak");

Console.WriteLine("---------");
acct1.Deposit(5000);

acct1.Withdrawal(2000);

Console.WriteLine(acct1.CheckBalance());

ICentralAtm acct2 = new BubBank("Adigun");
Console.WriteLine("---------");
acct2.Deposit(5000);
Console.WriteLine(acct2.CheckBalance());
acct2.Withdrawal(2000);
Console.WriteLine(acct2.CheckBalance());




ICentralAtm acct3 = new SwiftBank("Anonymous");

Console.WriteLine("---------");
acct3.Deposit(1000000);
Console.WriteLine(acct3.CheckBalance());
acct3.Withdrawal(10000);
Console.WriteLine(acct3.CheckBalance());


public interface ICentralAtm
{
  public string Withdrawal(decimal amount);
  public decimal CheckBalance();
  public string Deposit(decimal amount);
}

public class GhostBank: ICentralAtm
{
  private string? AccountName;
  private decimal AccountBalance {get;set;}

  private decimal ChargesFee;
  public GhostBank(string accountName)
  {
    Console.WriteLine("Welcome to Ghost Bank");
    AccountName = accountName;
    AccountBalance = 0;
  }

    public string Withdrawal(decimal amount)
    {  
     
        if (amount > 0)
        {
          if(amount < 5000)
      
              ChargesFee = 100;
          
          if(amount > 5000)
              ChargesFee = 500;


          if ((amount + ChargesFee) <= AccountBalance )
          {
              AccountBalance -= amount + ChargesFee;
               return $"Withdrawl of {amount} successful" ;
          }
          else 
          {
           return "Insufficient Balance";
          }

        }
        else 
        {
           return "withdrawal unsuccessful";
        }
      
      }
      
    

    public decimal CheckBalance()
    {
       return AccountBalance;
    }

    public string Deposit(decimal amount)
    {
       if (amount > 0)
        {
        AccountBalance += amount;
        return "Deposit successful!!!";
        }
        else 
        {
        return "Deposit unsuccessful!!!";
        }
    }
}

    

      





public class BubBank: ICentralAtm
{
  private string? AccountName;
  private decimal AccountBalance {get;set;}


  private decimal ChargesFee;
  public BubBank(string accountName)
  {
    Console.WriteLine("Welcome to Bub Bank");
      AccountName = accountName;
      AccountBalance = 0;
  }

    public string Withdrawal(decimal amount)
    {
        if (amount > 0)
        {
          if(amount < 5000)
              ChargesFee = 100;
          if(amount > 5000)
            ChargesFee = ((amount - 1000)/1000)*200;
      
          
          if ((amount + ChargesFee) <= AccountBalance )
          {
              AccountBalance -= amount + ChargesFee;
               return $"Withdrawl of {amount} successful" ;
          }
          else 
          {
           return "Insufficient Balance";
          }

        }
        else 
        {
           return "withdrawal unsuccessful";
        }
            
    }

    public decimal CheckBalance()
    {
      return AccountBalance;
    }

    public string Deposit(decimal amount)
    {
       if (amount > 0)
        {
        AccountBalance += amount;
        return "Deposit successful!!!";
        }
        else 
        {
        return "Deposit unsuccessful!!!";
        }
    }
}

    

public class SwiftBank: ICentralAtm
{
  private string? AccountName;
  private decimal AccountBalance {get;set;}

  private decimal ChargesFee;
  public SwiftBank(string accountName)
  {
    Console.WriteLine("Welcome to Swift Bank");
    AccountName = accountName;
    AccountBalance = 0;
  }

    public string Withdrawal(decimal amount)
    {

        if (amount > 0)
        {
          if(amount < 1000)
      
              ChargesFee = 200;
          if ( amount > 1000)
            ChargesFee = ((amount - 1000)/1000)*200;
          if ((amount + ChargesFee) <= AccountBalance )
          {
              AccountBalance -= amount + ChargesFee;
               return $"Withdrawl of {amount} successful" ;
          }
          else 
          {
           return "Insufficient Balance";
          }

        }
        else 
        {
           return "withdrawal unsuccessful";
        }
    }

    public decimal CheckBalance()
    {
          return AccountBalance;
    }

    public string Deposit(decimal amount)
    {
       if (amount > 0)
        {
        AccountBalance += amount;
        return "Deposit successful!!!";
        }
        else 
        {
        return "Deposit unsuccessful!!!";
        }
    }

}

    
