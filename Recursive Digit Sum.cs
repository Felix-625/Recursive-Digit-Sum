using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Text;
using System;

class Result
{

    /*
     * Complete the 'superDigit' function below.
     *
     * The function is expected to return an INTEGER.
     * The function accepts following parameters:
     *  1. STRING n
     *  2. INTEGER k
     */

    public static int superDigit(string n, int k)
    {
        // First, calculate the sum of digits of n
    long sum = 0;
    foreach (char c in n)
    {
        sum += (c - '0');
    }
    
    // Multiply by k since we're concatenating n, k times
    sum *= k;
    
    // Now find the super digit of this sum
    return (int)CalculateSuperDigit(sum);
}

private static long CalculateSuperDigit(long num)
{
    // Base case: if num is a single digit, return it
    if (num < 10)
        return num;
    
    // Calculate sum of digits
    long sum = 0;
    while (num > 0)
    {
        sum += num % 10;
        num /= 10;
    }
    
    // Recursively find super digit of the sum
    return CalculateSuperDigit(sum);
    }

}

class Solution
{
    public static void Main(string[] args)
    {
        TextWriter textWriter = new StreamWriter(@System.Environment.GetEnvironmentVariable("OUTPUT_PATH"), true);

        string[] firstMultipleInput = Console.ReadLine().TrimEnd().Split(' ');

        string n = firstMultipleInput[0];

        int k = Convert.ToInt32(firstMultipleInput[1]);

        int result = Result.superDigit(n, k);

        textWriter.WriteLine(result);

        textWriter.Flush();
        textWriter.Close();
    }
}
