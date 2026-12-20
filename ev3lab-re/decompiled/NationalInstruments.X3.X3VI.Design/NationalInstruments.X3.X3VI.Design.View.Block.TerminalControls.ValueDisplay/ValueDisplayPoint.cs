using System;
using NationalInstruments.SourceModel.Modeling.Parsing;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public abstract class ValueDisplayPoint : ValueDisplayEntry
{
	public string StringValue { get; private set; }

	public string DisplayName { get; internal set; }

	public bool IgnoreImageInAdorner { get; set; }

	public ValueDisplayPoint(string stringValue, string imageSuffix)
		: base(imageSuffix)
	{
		StringValue = stringValue;
	}
}
public abstract class ValueDisplayPoint<T> : ValueDisplayPoint where T : IEquatable<T>
{
	public T ParsedValue { get; private set; }

	public ValueDisplayPoint(T value, string imageSuffix)
		: base(InlineWriter.ToEncodedTextWithoutTypeInEmptyArrays(value), imageSuffix)
	{
		Initialize(value);
	}

	private void Initialize(T parsedValue)
	{
		ParsedValue = parsedValue;
	}

	public ValueDisplayPoint(string valueString, string imageSuffix)
		: base(valueString, imageSuffix)
	{
		if (!ParseValue(valueString, out var parsedValue))
		{
			throw new ArgumentException("value not parseable");
		}
		Initialize(parsedValue);
	}

	protected abstract bool ParseValue(string configuredValue, out T parsedValue);

	public override bool Contains(string configuredValue)
	{
		if (ParseValue(configuredValue, out var parsedValue))
		{
			return ParsedValue.Equals(parsedValue);
		}
		return false;
	}
}
