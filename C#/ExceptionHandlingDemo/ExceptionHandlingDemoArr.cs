using System.Transactions;

namespace ExceptionHandlingDemo
{
    internal class ExceptionHandlingDemoArr
    {
        static void Main1(string[] args)
        {
            try
            {
                Console.WriteLine("Enter the size of Array: ");
                int size = Convert.ToInt32(Console.ReadLine());

                if(size > 0)
                {
                    Console.WriteLine("Enter the index of the element you want to access: ");
                    int index = Convert.ToInt32(Console.ReadLine());
                    int[] arr = new int[size];
                    for (int i = 0; i < size; i++)
                    {
                        Console.WriteLine($"Enter element {i + 1}: ");
                        arr[i] = Convert.ToInt32(Console.ReadLine());
                    }
                    Console.WriteLine($"Element at index {index} is: {arr[index]}");
                }
                else
                {
                    throw new IndexOutOfRangeException();
                }

            }
            
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Index Out Of Range Exception: {ex.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"General Exception: {ex.Message}");
            }
            finally
            {
                Console.WriteLine();
            }
        }
    }
}
