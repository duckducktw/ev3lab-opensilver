using System;

namespace MathNet.Numerics;

public static class Combinatorics
{
	public static double Variations(int n, int k)
	{
		if (k < 0 || n < 0 || k > n)
		{
			return 0.0;
		}
		return Math.Floor(0.5 + Math.Exp(SpecialFunctions.FactorialLn(n) - SpecialFunctions.FactorialLn(n - k)));
	}

	public static double VariationsWithRepetition(int n, int k)
	{
		if (k < 0 || n < 0)
		{
			return 0.0;
		}
		return Math.Pow(n, k);
	}

	public static double Combinations(int n, int k)
	{
		return SpecialFunctions.Binomial(n, k);
	}

	public static double CombinationsWithRepetition(int n, int k)
	{
		if (k < 0 || n < 0 || (n == 0 && k > 0))
		{
			return 0.0;
		}
		if (n == 0 && k == 0)
		{
			return 1.0;
		}
		return Math.Floor(0.5 + Math.Exp(SpecialFunctions.FactorialLn(n + k - 1) - SpecialFunctions.FactorialLn(k) - SpecialFunctions.FactorialLn(n - 1)));
	}

	public static double Permutations(int n)
	{
		return SpecialFunctions.Factorial(n);
	}
}
