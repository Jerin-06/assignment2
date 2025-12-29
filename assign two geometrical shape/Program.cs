namespace assign_two_geometrical_shape;

class Program
{
    static void Main(string[] args)
        {
            int choice;
            double length, Base, width, height, radius, answer;


            //menu driven using d-while
            do
            {
                Console.WriteLine("AREA CALCULATION MENU");
                Console.WriteLine("1. Area of Circle");
                Console.WriteLine("2. Area of Rectangle");
                Console.WriteLine("3. Area of Triangle");
                Console.WriteLine("4. Area of Square");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Enter the radius: ");
                        radius = Convert.ToDouble(Console.ReadLine());
                        answer = radius * radius * 3.14;
                        Console.WriteLine("Area of circle: " + answer);
                        break;
                    case 2:
                        Console.WriteLine("Enter the length: ");
                        length = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Enter the width: ");
                        width = Convert.ToDouble(Console.ReadLine());
                        answer = length * width;
                        Console.WriteLine("Area of Rectangle: " + answer);
                        break;
                    case 3:
                        Console.WriteLine("Enter the height: ");
                        height = Convert.ToDouble(Console.ReadLine());
                        Console.WriteLine("Enter the base: ");
                        Base = Convert.ToDouble(Console.ReadLine());
                        answer = 0.5 * height * Base;
                        Console.WriteLine("Area of triangle: " + answer);
                        break;
                    case 4:
                        Console.WriteLine("Enter the length: ");
                        length = Convert.ToDouble(Console.ReadLine());
                        answer = length * length;
                        Console.WriteLine("Area of square: " + answer);
                        break;
                    case 5:
                        Console.WriteLine("Exiting the program...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }
            } while (choice != 5);
            Console.ReadKey();
            }
    }
