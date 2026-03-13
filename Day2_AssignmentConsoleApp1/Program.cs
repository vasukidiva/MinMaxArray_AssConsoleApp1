using System;

class MinMax
{
    static void Main()
    {
        int[] arr = { 10, 5, 8, 20, 3 };

        int min = arr[0];
        int max = arr[0];

        foreach (int num in arr)
        {
            if (num < min)
                min = num;

            if (num > max)
                max = num;
        }

        Console.WriteLine("Minimum = " + min);
        Console.WriteLine("Maximum = " + max);
    }
}
