namespace assign_two_eligiblity;

class Program
{
    static void Main(string[] args)
    {
        //implement variable
        int maths, physics, chemistry;
        int total,MathsPhysicsTotal;


        //getting user inputs
        Console.WriteLine("enter the marks for maths; ");
        maths = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("enter the marks for Physics; ");
        physics = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("enter the marks for chemistry; ");
        chemistry = Convert.ToInt32(Console.ReadLine());

        //calculations
        total = maths + physics + chemistry;
        MathsPhysicsTotal = maths + physics;


        //conditions for admission eligiblity
        if (maths >= 65 && physics >= 55 && chemistry >= 50 && total >= 180 || MathsPhysicsTotal >= 140)
            Console.WriteLine("the following student is eligible for admission... ");
        else
            Console.WriteLine("the following student is not eligible for admission,please try again later... ");

        Console.ReadKey();
    }
}
