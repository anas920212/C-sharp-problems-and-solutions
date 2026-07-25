//List related problems in C#

using System;
using System.Collections.Generic;
namespace Basic_Problem_36;
class Program
{
    static void Main(string[] args)
    {
        //create a list named subjects that contain 2 elements
        List<string> subjects = new List<string>() { "English", "Maths", "Chemistry"};

        //iterate through the subjects list

        subjects.Add("Physics");  //Adding a single element to the list
        subjects.Remove("Maths");  //Removing a single element to the list
        subjects.Sort();  // sorting the list
        subjects[0] = "Biology";  //updating a single element of the list


        //converting the list to an array

        string[] subjectsArray = subjects.ToArray();

        //display array elements
        Console.WriteLine("Array elements: ");
        for(int i = 0; i < subjectsArray.Length; i++)
        {
            Console.WriteLine(subjectsArray[i]);
        }
        
        //

        /*for (int i = 0; i < subjects.Count; i++)

        Console.WriteLine(subjects[i]);*/

        //Console.WriteLine("The fisrt element of the list is: " + subjects[0]);
        //Console.WriteLine("The second element of the list is: " + subjects[1]);
        //Console.WriteLine("The third element of the list is: " + subjects[2]);

        

        


    }
}

