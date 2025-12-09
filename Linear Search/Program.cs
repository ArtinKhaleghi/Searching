using System;
namespace Linear
{
    public class LinearS
    {
        public static bool LinearSearch(int[] t, int number)
        {
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] == number)
                {
                    return true;
                }
            }
            return false;
        }
    }
}
