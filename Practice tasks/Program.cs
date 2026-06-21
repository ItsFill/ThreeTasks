class BankCard
{
    public string _FirstName { get; set; }
    public string _LastName { get; set; }
    public string _CardNumber { get; set; }
    public short _CVC { get; set; }
    public DateTime _EndDate { get; set; }

    public BankCard(string firstName, string lastName, string cardNumber, short CVC, DateTime endDate)
    {
        if (100 > CVC || CVC > 999)
        {
            throw new ArgumentException("Invalid CVC");
        }

        if (endDate < DateTime.Now)
        {
            throw new ArgumentException("Invalid end date");
        }
        
        _FirstName = firstName;
        _LastName = lastName;
        _CardNumber = cardNumber;
        _CVC = CVC;
        _EndDate = endDate;
    }

    public void Print()
    {
        Console.WriteLine($"First Name: {_FirstName}, Last Name: {_LastName}, Card Number: {_CardNumber}, CVC: {_CVC}, End Date: {_EndDate}");
    }
}
class Program
{
    static void Main()
    {
        // Example 1
        // Console.WriteLine("Please enter a number");
        // try
        // {
        //     string line = Console.ReadLine();
        //     int num = int.Parse(line);
        //     Console.WriteLine($"You entered {num}");
        // }
        // catch (FormatException)
        // {
        //     Console.WriteLine("It is not a number");
        // }
        // catch (OverflowException)
        // {
        //     Console.WriteLine("You number out of range");
        // }
        
        //Example 2
        // try
        // {
        //     
        //     string input = Console.ReadLine();
        //     string[] words = input.Split('*');
        //     int result = 1;
        //     
        //     checked
        //     {
        //         foreach (string word in words)
        //         {
        //             int num = int.Parse(word);
        //             result *= num;
        //         }
        //     }
        //     
        //     Console.WriteLine($"Result: {result}");
        //     
        // }
        // catch (OverflowException)
        // {
        //     Console.WriteLine("Result is overflowed");
        // }
        // catch (FormatException)
        // {
        //     Console.WriteLine("Result is in incorrect format");
        // }
        
        //Example 3
        // BankCard bc = new BankCard("Andrew", "Smith", "134525366", 367, DateTime.Now);
        // bc.Print();
    }
}