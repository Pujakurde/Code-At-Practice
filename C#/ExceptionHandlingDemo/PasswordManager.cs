using System;
using System.Collections.Generic;
using System.Text;

namespace ExceptionHandlingDemo
{
    class PassShortException : Exception
    {
        public PassShortException(string message) : base(message)
        {
        }
    }
    class PassLongException : Exception
    {
        public PassLongException(string message) : base(message)
        {
        }
    }
    internal class PasswordManager
    {
        static void Main5(string[] args)
        {
            try
            {
                Console.WriteLine("Enter the Password");
                string pwd = Console.ReadLine();
                
                if (string.IsNullOrEmpty(pwd)||pwd.Length < 8)
                {
                    throw new PassShortException("Password should be at least 8 characters long");
                }
                else if (pwd.Length > 12)
                {
                    throw new PassLongException("Password is too long");
                }
                else
                {
                    Console.WriteLine("Password is valid");
                }

            }
            
            catch(PassShortException ex)
            {
                Console.WriteLine($"Short Password Exception: {ex.Message}");
            }
            catch(PassLongException ex)
            {
                Console.WriteLine($"Long Password Exception: {ex.Message}");
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
            }
            finally
            {
                Console.WriteLine("Finally block executed");
            }
        }
    }
}
