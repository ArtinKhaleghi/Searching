using System;
using UserInput;
using SortingArr;
namespace SearchingMeth
{
    public class Ingridients
    {
        public static void Ingri()
        {
            int[] t = SortedT.T();
            int num = Input.GetNumber();
            int[] bineryArr = (int[])t.Clone();
            int Bnum = (int)num;
            BineryS.BinerySearch(bineryArr, Bnum);
            int[] linearArr = (int[])t.Clone();
            int Lnum = (int)num;
            LinearS.LinearSearch(linearArr, Lnum);
        }
    }
    public class BineryS
    {
        public static bool BinerySearch(int[] y, int num)
        {
            int left = 0;
            int right = y.Length - 1;
            while (left <= right)
            {
                int mid = left + (right - left) / 2;
                if (y[mid] == num)
                {
                    return true;
                }
                else if (y[mid] < num)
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
    public class LinearS
    {
        public static bool LinearSearch(int[] t, int num)
        {
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] == num)
                {
                    return true;
                }
            }
            return false;
        }
    }
}