using System;
using System.Collections.Generic;
using System.Text;

namespace ExceptionHandlingDemo
{

    internal class WelcomeName
    {
        class NameStartException : Exception
        {
            public NameStartException(string message) : base(message)
            {
            }
        }
        class NameLowerException : Exception
        {
            public NameLowerException(string message) : base(message)
            {
            }
        }
        static void Main4(string[] args)
        {
            try
            {
                Console.WriteLine("Enter the first name: ");
                string fname = Console.ReadLine();
                Console.WriteLine("Enter the last name: ");
                string lname = Console.ReadLine();
                if (fname[0].ToString() != fname[0].ToString().ToUpper() || lname[0].ToString() != lname[0].ToString().ToUpper())
                {
                    throw new NameStartException("First name and last name must start with an uppercase letter");
                }
                //all other letter should be in small letter
                else if (fname.Substring(1).ToLower() != fname.Substring(1) || lname.Substring(1).ToLower() != lname.Substring(1))
                {
                    throw new NameLowerException("First name and last name must contain only lowercase letters after the first character");
                }
                else
                {
                    Console.WriteLine($"Welcome {fname} {lname}");
                }
                


            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("Finally block executed");
            }
        }
    }
}
