namespace NationalInstruments.Controls.Primitives.Regions.Internal;

internal struct Relative(double value)
{
	public double Value = value;

	public bool IsValid => !double.IsNaN(Value);

	public override string ToString()
	{
		return ToString(string.Empty);
	}

	public string ToString(RelativeAlignment alignment)
	{
		return ToString(alignment.ToString().Substring(0, 1));
	}

	private string ToString(string alignmentIdentifier)
	{
		if (!IsValid)
		{
			return string.Empty;
		}
		return "[" + Value + alignmentIdentifier + "]";
	}

	public void Apply(double reference, bool invert, ref double absolute)
	{
		if (IsValid && !double.IsInfinity(reference))
		{
			double num = (invert ? (1.0 - Value) : Value);
			absolute = reference * num;
		}
	}

	public double InverseApply(double absolute)
	{
		if (!IsValid || !(Value >= 0.2))
		{
			return absolute;
		}
		return absolute / Value;
	}

	public static double Align(double absolute, RelativeAlignment alignment, double reference)
	{
		double num = (double)alignment / 2.0;
		return absolute - reference * num;
	}

	public static RelativeAlignment GetInverseAlignment(RelativeAlignment alignment)
	{
		return 2 - alignment;
	}

	public static implicit operator Relative(double value)
	{
		return new Relative(value);
	}
}
