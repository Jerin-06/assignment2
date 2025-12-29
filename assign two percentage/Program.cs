namespace assign_two_percentage;

class Program
{
    static void Main(string[] args)
    {
        //declaring variable
        int Rollno, subject_mark1, subject_mark2, subject_mark3;
        int total,average = 0;
        string division;

        //getting user inputs
        Console.WriteLine("enter the rollno; ");
        Rollno = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("enter the Division; ");
        division = Console.ReadLine();
        Console.WriteLine("enter the subject 1 mark; ");
        subject_mark1 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("enter the subject 2 mark; ");
        subject_mark2 = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("enter the subject 3 mark; ");
        subject_mark3 = Convert.ToInt32(Console.ReadLine());


        //to calculate the percentage
        average = (subject_mark1 + subject_mark2 + subject_mark3) / 3;

        //printing the coordinates
        Console.WriteLine("RollNo:{0} \n Division:{1} \n Subject 1 mark:{2} \n Subject 2 mark:{3} \n Subject 3 mark:{4} \n percentage:{5}", Rollno,division,subject_mark1,subject_mark2,subject_mark3,average);
        Console.ReadKey();


    }
}
