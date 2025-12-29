namespace assign_two_calculation
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region IF

            //Get Input from the user to find Even or odd

            //Declare Variable
            int inputNumber = 0;
            Console.Write("Enter a number :");
            //inputNumber=int.Parse(Console.ReadLine());
            inputNumber = Convert.ToInt32(Console.ReadLine());

            //Condition check
            if (inputNumber % 2 == 0)
                Console.WriteLine("Even number");
            else
                Console.WriteLine("Odd number");

            Console.ReadKey();




            #endregion

            #region IF- ELSE
            #endregion

            #region SWITCH
            /*
            // Menu Driven - Mathematocal Operations

            int firstNumber = 0, secondNumber = 0;

            //Get Input from the user
            Console.WriteLine("Enter first number:");
            firstNumber = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter second number :");
            secondNumber = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("1.Addition");
            Console.WriteLine("2.Subtraction");
            Console.WriteLine("3.Multiplication");
            Console.WriteLine("4.Division");

            //Get choice from the user
            Console.Write("Enter your choice :");
            int choice = Convert.ToInt32(Console.ReadLine());

            //Logic
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Sum is :" + (firstNumber + secondNumber));
                    break;
                case 2:
                    Console.WriteLine("Difference is :" + (firstNumber - secondNumber));
                    break;
                case 3:
                    Console.WriteLine("Product is :" + (firstNumber * secondNumber));
                    break;
                case 4:
                    Console.WriteLine("Quotient is :" + (firstNumber / secondNumber));
                    break;
                default:
                    Console.WriteLine("Invalid choice...!");
                    break;

            }

            //Ask user if they want to continue
            Console.WriteLine("Do you want to perform another operation?\n\t (y to continue, n to exit)v:");
            continueChoice =Convert.ToChar(Console.ReadLine());
            */
            #endregion

            #region WHILE
            /*
            //Multiplication Table 
            //Get input from the user
            int inputNumber  = 1;
            
            //Lopping
            while (inputNumber<=10)
            {
                                  //5 x                   =      (1*5)5
                Console.WriteLine(" 5 x" + inputNumber + "=" + inputNumber * 5);
                inputNumber++;

            }*/
            #endregion

            #region DO WHILE

            int firstNumber, secondNumber = 0;
            char continuechoice = 'n';

            //Menu Driven
            do
            {
                //Dislay menu options
                //Get input from the user
                Console.WriteLine("Enter first Number :");
                firstNumber = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine(); //blank line

                //show menu
                Console.WriteLine("1.Addition");
                Console.WriteLine("2.Subtraction");
                Console.WriteLine("3.Multiplication");
                Console.WriteLine("4.Division");

            } while (continuechoice == 'y');
            #endregion













            Console.WriteLine("press any key to exit...");
            Console.ReadKey();
        }
    }
}