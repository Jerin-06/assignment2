namespace assign_two_vote;

    internal class Program
    {
        static void Main(string[] args)
        {
            //declaring varaible
            string name;
            string gender;
            byte age;

            Console.Write("==========Voter Eligibility checker=========== \n");

            //getting the user inputs
            
            Console.Write("Enter the name :");
            name = Console.ReadLine();
            Console.Write("Enter the gender :");
            gender = Console.ReadLine();



            //Console.Write("Enter the age :");
            //age = byte.Parse(Console.ReadLine());


            //kepp asking until valid byte input is recieved
            while (true)
            {

                Console.Write("Enter the age (0-255) :");
                string input = Console.ReadLine();

                //try ro parsethe input as byte
                if (byte.TryParse(input, out age))
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid! please enter a number between 0 to 255");
                }
            }
            //conditonal operators for checking
            if (age >= 18)
            {
                Console.WriteLine("the corressponding user name:{0} \n age:{1} \n gender:{2} is eligible to vote", name, age, gender);
            }
            else 
            {
                Console.WriteLine("the corressponding user name:{0} \n age:{1} \n gender:{2} is not eligible to vote", name, age, gender);
            }

            Console.WriteLine("press any key to exit....");
            Console.ReadKey();

        }
    }
    