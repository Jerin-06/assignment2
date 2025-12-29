namespace assign_two_electricity;

class Program
{
    static void Main(string[] args)
    {
        //initialize variables
        int Id, unit ;
        string name;
        float result;

        //getting user inputs
        Console.Write("===Electricity bill generator=== ");
        Console.Write("Enter the user name: ");
        name = Console.ReadLine();
        Console.Write("Enter the user ID: ");
        Id = int.Parse(Console.ReadLine());
        Console.Write("Enter the user Unit: ");
        unit = Convert.ToInt32(Console.ReadLine());

        //calculations
        if (unit <= 199)
        {
            result = unit * 1.20f;
            Console.WriteLine("the Bill for {0} ID:{1} is rupees:{2}", name, Id, result);
        }
        else if (unit >= 200 || unit <= 400)
        {
            result = unit * 1.50f;
            Console.WriteLine("the Bill for {0} ID:{1} is rupees:{2}", name, Id, result);
        }
        else if (unit >= 400 || unit <= 600)
        {
            result = unit * 1.80f;
            Console.WriteLine("the Bill for {0} ID:{1} is rupees:{2}", name, Id, result);
        }
        else if (unit >= 600)
        {
            result = unit * 2.00f;
            Console.WriteLine("the Bill for {0} ID:{1} is rupees:{2}", name, Id, result);
        }
        else
            Console.WriteLine("Invalid unit....!");

        Console.ReadKey();

    }



}
