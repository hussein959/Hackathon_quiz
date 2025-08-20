using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter the array of numbers (space separated): ");
        var input = Console.ReadLine();
        int[] arr = Array.ConvertAll(input.Split(' '), int.Parse);

        Sort(arr);

        int[][] gaps = FindGaps(arr);
        int[] longestGap = FindLongestGap(gaps);
        int totalMissing = CountMissing(gaps);

        PrintReport(gaps, longestGap, totalMissing);
    }

    static void Sort(int[] arr)
    {
        int n = arr.Length;
        for (int i = 0; i < n - 1; i++)
        {
            int minIdx = i;
            for (int j = i + 1; j < n; j++)
            {
                if (arr[j] < arr[minIdx])
                    minIdx = j;
            }
            if (minIdx != i)
            {
                int tmp = arr[i];
                arr[i] = arr[minIdx];
                arr[minIdx] = tmp;
            }
        }
    }

    static int[][] FindGaps(int[] arr)
    {
        int gapCount = 0;

        for (int i = 0; i < arr.Length - 1; i++)
        {
            int start = arr[i] + 1;
            int end   = arr[i + 1] - 1;
            if (start <= end) gapCount++;
        }

        int[][] gaps = new int[gapCount][];
        int gi = 0;

        for (int i = 0; i < arr.Length - 1; i++)
        {
            int start = arr[i] + 1;
            int end = arr[i + 1] - 1;
            if (start <= end)
            {
                gaps[gi] = new int[2] { start, end };
                gi++;
            }
        }

        return gaps;
    }

    static int[] FindLongestGap(int[][] gaps)
    {
        if (gaps.Length == 0) return [];
        if (gaps.Length == 1) return gaps[0];

        int[] longest = gaps[0];
        int maxLen = longest[1] - longest[0] + 1;

        for (int i = 1; i < gaps.Length; i++)
        {
            int len = gaps[i][1] - gaps[i][0] + 1;
            if (len > maxLen)
            {
                maxLen = len;
                longest = gaps[i];
            }
        }
        return longest;
    }

    static int CountMissing(int[][] gaps)
    {
        int total = 0;
        for (int i = 0; i < gaps.Length; i++)
        {
            total += gaps[i][1] - gaps[i][0] + 1;
        }
        return total;
    }
    
    static void PrintReport(int[][] gaps, int[] longestGap, int totalMissing)
    {

        Console.Write("gaps: [");
        for (int i = 0; i < gaps.Length; i++)
        {
            Console.Write("[" + gaps[i][0] + ", " + gaps[i][1] + "]");
            if (i + 1 < gaps.Length) Console.Write(", ");
        }
        Console.Write("], ");

        if (longestGap != null)
            Console.Write("longest_gap: [" + longestGap[0] + ", " + longestGap[1] + "], ");
        else
            Console.Write("longest_gap: null, ");

        Console.Write("missing_total: " + totalMissing);

    }
}
