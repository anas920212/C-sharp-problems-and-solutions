// Ask user to enter password, and store
// ask user to enter password again, and store
//Check if they both contain something
//if so, check if they are the same
// if they are the same, print "Passwords match"
// if they are not the same, print "Passwords do not match"
//if they are empty, print "Please enter a password"

using System;
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Enter a password: ");
        string password = Console.ReadLine();

        Console.WriteLine("Enter the password again. ");
        string passwordC = Console.ReadLine();

        if (!password.Equals(string.Empty))
        {
            if(!passwordC.Equals(string.Empty))
            {
                if(password.Length >= 6 && passwordC.Length >= 6)
                {
                    if (password.Equals(passwordC))
                    {
                        Console.WriteLine("Passwords match! ");
                    }
                    else
                    {
                        Console.WriteLine("Passwords do not match! ");
                    }
                }
                else
                {
                    Console.WriteLine("Please enter 6 or more characters! ");
                }
                
            }
            else
            {
                Console.WriteLine("Please enter a password confirmation. ");
            }
            
        }
        else
        {
            Console.WriteLine("Please enter a password! ");
        }

        Console.ReadLine();
    }
}




