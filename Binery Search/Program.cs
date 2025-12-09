using System;
using UserInput;
using SortingArr;
namespace Binery
{
    public class BineryS
    {
        public static bool BinerySearch(int[] y, int num)
        {
            int left = 0;
            int right = y.Length - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (y[mid] == number)
                {
                    return true;
                }
                else if (y[mid] < number)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }
            return false;
        }
    }
}
