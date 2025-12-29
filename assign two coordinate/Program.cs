namespace assign_two_codinater;

class Program
{
    static void Main(string[] args)
    {
        // creating variables
        int x = 0;
        int y = 0;
        int coordinates = 0;

        //getting the values from the user
        Console.Write("enter the x coordinate: ");
        x = Convert.ToInt32(Console.ReadLine());
            
        Console.Write("enter the y coordinate: ");
        y = Convert.ToInt32(Console.ReadLine());

        //finding coordinates using if conditons

        if(x > 0 && y > 0)// condiions
        {
            Console.WriteLine("it is Quadrant 1");
        }
        else if(x < 0 && y > 0)//coditions
        {
            Console.WriteLine("it is Quadrant 2");
        }
        else if ((x < 0 && y < 0))//conditions
        {
            Console.WriteLine("it is Quadrant 3");
        }
        else if (x > 0 && y < 0)//conditions
        {
            Console.WriteLine("it is Quadrant 4");
        }
        else if (x == 0 && y == 0)//conditions
        {
            Console.WriteLine("it is origins");
        }
        Console.ReadKey();
    }
}

