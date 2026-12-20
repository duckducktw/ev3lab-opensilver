using System;
using NationalInstruments.SourceModel.Modeling.Parsing;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public abstract class ValueDisplayRange<T> : ValueDisplayEntry where T : IComparable<T>
{
	private T Start { get; set; }

	private bool StartInclusive { get; set; }

	private T End { get; set; }

	private bool EndInclusive { get; set; }

	protected abstract bool ParseValue(string configuredValue, out T parsedValue);

	public ValueDisplayRange(T start, bool startInclusive, T end, bool endInclusive, string imageSuffix)
		: base(imageSuffix)
	{
		Initialize(start, startInclusive, end, endInclusive);
	}

	private void Initialize(T start, bool startInclusive, T end, bool endInclusive)
	{
		Start = start;
		StartInclusive = startInclusive;
		End = end;
		EndInclusive = endInclusive;
	}

	public ValueDisplayRange(string start, string startInclusive, string end, string endInclusive, string imageSuffix)
		: base(imageSuffix)
	{
		if (!ParseValue(start, out var parsedValue))
		{
			throw new ArgumentException("start not parseable");
		}
		if (!X3Serialization.TryParseBoolean(startInclusive, out var result))
		{
			throw new ArgumentException("startInclusive not parseable");
		}
		if (!ParseValue(end, out var parsedValue2))
		{
			throw new ArgumentException("end not parseable");
		}
		if (!X3Serialization.TryParseBoolean(endInclusive, out var result2))
		{
			throw new ArgumentException("endInclusive not parseable");
		}
		Initialize(parsedValue, result, parsedValue2, result2);
	}

	public override bool Contains(string configuredValue)
	{
		if (ParseValue(configuredValue, out var parsedValue))
		{
			T start = Start;
			int num = parsedValue.CompareTo(start);
			T end = End;
			int num2 = parsedValue.CompareTo(end);
			if (StartInclusive)
			{
				if (num < 0)
				{
					return false;
				}
			}
			else if (num <= 0)
			{
				return false;
			}
			if (EndInclusive)
			{
				if (num2 > 0)
				{
					return false;
				}
			}
			else if (num2 >= 0)
			{
				return false;
			}
			return true;
		}
		return false;
	}
}
