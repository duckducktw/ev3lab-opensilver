namespace NationalInstruments.ShellControls;

public abstract class MathExtensions
{
	public static double Pin(double proposed, double min, double max)
	{
		if (proposed < min)
		{
			return min;
		}
		if (proposed > max)
		{
			return max;
		}
		return proposed;
	}
}
