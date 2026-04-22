using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace linear_search
{
    internal class Program
    {

        //Linear Search Method
        public static int LinearSearch(int[] arr, int target)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i] == target)
                {
                    return i; // Return the index of the found element
                }
            }
            return -1; // Return -1 if the element is not found
        }
        static void Main(string[] args)
        {

            Console.WriteLine("Enter the size of the array:");
            int size = int.Parse(Console.ReadLine());//taking input for size of array
            int[] arr = new int[size];//creating an array of given size
            Console.WriteLine("Enter the elements of the array:");
            for (int i = 0; i < size; i++)
            {
                arr[i] = int.Parse(Console.ReadLine());//taking input for elements of array
            }
            Console.WriteLine("Enter the element to be searched:");
            int element = int.Parse(Console.ReadLine());//taking input for element to be searched
            Console.WriteLine("Linear Search Result:");

            int linearSearchResult = LinearSearch(arr, element);
            //calling the linear search method and storing the result in a variable
            if (linearSearchResult != -1)//this condition is used to check if the element is found in the array or not.
                                         //If the element is found, it will return the index of the element in the array,
                                         //otherwise it will return -1.
            {

                Console.WriteLine($"Element found at index: {linearSearchResult}");
            }
            else
            {
                Console.WriteLine("Element not found in the array.");
            }

            int binaryResult = Class1.Search(arr, element);

            if (binaryResult != -1)//this condition is used to check if the element is found in the array or not.
                                         //If the element is found, it will return the index of the element in the array,
                                         //otherwise it will return -1.
            {

                Console.WriteLine($"Element found at index: {binaryResult}");
            }
            else
            {
                Console.WriteLine("Element not found in the array.");
            }




        }
    }
}
