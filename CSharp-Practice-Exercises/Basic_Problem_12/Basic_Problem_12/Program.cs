//write a program to check whether two integers are equal or not 

/*using System;
namespace Basic_Problem_12;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter two integers ");

        int num1 = int.Parse(Console.ReadLine());
        int num2 = int.Parse(Console.ReadLine());

        if (num1 == num2)
        {
            Console.WriteLine("The two numbers are equal ");
        }
        else
        {
            Console.WriteLine("The two numbers are not equal ");
        }
    }
}*/

//write a program to check  the inputs of the angles of a triangle and chaeck
//whether the triangle is valid or not

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the three angles of a triangle ");
        int angle1 = int.Parse(Console.ReadLine());
        int angle2 = int.Parse(Console.ReadLine());
        int angle3 =int.Parse(Console.ReadLine());

        if(angle1 + angle2 + angle3 == 180)
        {
            Console.WriteLine("The triangle is valid ");
        }
        else
        {
            Console.WriteLine("The triangle is not valid ");
        }
    }
}*/

//

//write a program to find the eligibility for admission to a professional course
// based on floowing criteria:
//marks in math >= 65, marks in pyhsics >= 55, marks in chemistry >= 50, total in three subjects >= 180 or
// Total in math and physics >= 140 or total in math and chemistry >= 120

/*using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the marks in MATHS ");
        int maths = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the marks in PHYSICS ");
        int physics = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the marks in CHEMISTRY ");
        int chemistry = int.Parse(Console.ReadLine());

        //calculating total marks
        int total = maths + physics + chemistry;

        //checking the eligibility
        if (maths >= 65 && physics >= 55 && chemistry >= 50 && total >= 180)
        {
            Console.WriteLine("Eligible for admission ");
        }
        else if (maths + physics >= 140)
        {
            Console.WriteLine("Eligiblke for admission too ");
        }
        else if (maths + chemistry >= 120)
        {
            Console.WriteLine("Eligible for admission three ");
        }
        else
        {
            Console.WriteLine("Not eligible for admission ");
        }
    }
}*/

//write a program to admit the students in the following uuniversities based on the marks
//of the students on the foloowiung subjects
// maths >= 80, physics >= 80, chemistry >= 80, biology >= 80 to BUET
// mathn >= 80, physics >= 80, chemistry >= 70, biology >= 70 to DU
// maths >= 80, physics >= 70, chemistry >= 70, biology >= 80 to DMC
// total in 4 subjects >= 320 IUT
// total in 4 subjects >= 360 USA

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the marks in maths ");
        int maths = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the marks in physics ");
        int physics = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the marks in chmistry ");
        int chemistry = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter the marks in biology ");
        int biology = int.Parse(Console.ReadLine());

        //calculating the total marks in four subjects
        int total = maths + physics + chemistry + biology;


        if (maths >= 80 && physics >= 80 && chemistry >= 80 && biology >= 80)
        {
            Console.WriteLine("Admitted to BUET ");
        }
        else if (maths >= 80 && physics >= 80 && chemistry >= 70 && biology >= 70)
        {
            Console.WriteLine("Admitted to DU ");
        }
        else if (maths >= 80 && physics >= 70 && chemistry >= 60 && biology >= 80)
        {
            Console.WriteLine("Admitted to DMC ");
        }
        else if (total >= 360)
        {
            Console.WriteLine("GOt 100% scholarship in USA");
        }
        else if (total >= 320)
        {
            Console.WriteLine("admitted to IUT");
        }
        else
        {
            Console.WriteLine("Te student is not eligible for admission this year ");
        }
    }
    
   

}
