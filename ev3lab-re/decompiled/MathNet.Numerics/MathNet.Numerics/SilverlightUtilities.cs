namespace MathNet.Numerics;

public static class SilverlightUtilities
{
	public static long DivRem(long a, long b, out long result)
	{
		result = a % b;
		return a / b;
	}
}
