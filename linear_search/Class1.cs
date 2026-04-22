using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace linear_search
{

    
    internal class Class1
    {
        // Method to perform binary search on a sorted array
        public static int Search(int[] arr, int target)
        {
            int left = 0;
            int right = arr.Length - 1;//pointing to the last index of the array
            while (left <= right)
            {
                int mid = left + (right - left) / 2;// Calculate the mid index to avoid overflow
                if (arr[mid] == target)
                {
                    return mid; // Element found at index mid
                }
                else if (arr[mid] < target)
                {
                    left = mid + 1; // Move the left pointer to mid + 1
                }
                else
                {
                    right = mid - 1; // Move the right pointer to mid - 1
                }
            }
            return -1; // Element not found in the array
        }


    }
}
