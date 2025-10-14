namespace MathExtensions;

public static class MathExtensions
{
    public static double FindKthBiggestNumberOutOfNumbersDivisibleBy(
        this IEnumerable<double> numbers, IEnumerable<int> dividers, int k)
    {
        if (k <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(k), "K cannot be less or equal to 0");
        }

        if (numbers is null || !numbers.Any())
        {
            throw new ArgumentException("List of numbers is null or empty", nameof(numbers));
        }

        int lcm = FindLeastCommonMultiply(dividers);

        var filteredSortedNumbers = numbers
            .Where(n => n % lcm == 0)
            .OrderByDescending(n => n)
            .ToList();

        if (k > filteredSortedNumbers.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(k), "K is larger than the number of valid elements");
        }

        return filteredSortedNumbers[k - 1];
    }

    private static int FindLeastCommonMultiply(IEnumerable<int> numbers)
    {
        if (numbers is null || !numbers.Any())
        {
            throw new ArgumentException("List of numbers is null or empty");
        }

        return numbers.Aggregate(1, FindLeastCommonMultiply);
    }


    private static int FindLeastCommonMultiply(int a, int b)
    {
        if (a == 0 || b == 0)
        {
            return 0;
        }

        return Math.Abs(a * b) / FindGreatestCommonDenominator(a, b);
    }

    private static int FindGreatestCommonDenominator(int a, int b)
    {
        // Euclidean algorithm
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return Math.Abs(a);
    }
}

/*
define:
numbers - n
dividers - m
k 

GCD O(log max(a,b)) - negligible as usually tiny, can be treated as a constant C
LCM - O(m) = O(m * C) - does GCD for m elements 
Filter: iterate over divisible numbers - O(n)
Sorting - O(n log n) (heapsort/quicksort average time complexity)
access item - O(1)

overall = O(nlogn)

can optimize via heap instead of sorting 
*/