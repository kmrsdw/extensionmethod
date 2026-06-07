using System;

public static class IntExtensions
{
    public static bool IsFibonacci(this int number)
    {
        int test1 = 5 * number * number + 4;
        int test2 = 5 * number * number - 4;

        return IsPerfectSquare(test1) || IsPerfectSquare(test2);
    }

    private static bool IsPerfectSquare(int x)
    {
        int s = (int)Math.Sqrt(x);
        return s * s == x;
    }
}
