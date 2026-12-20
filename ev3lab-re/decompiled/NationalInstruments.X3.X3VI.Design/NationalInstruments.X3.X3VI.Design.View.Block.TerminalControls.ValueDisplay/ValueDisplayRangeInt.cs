using NationalInstruments.SourceModel.Modeling.Parsing;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ValueDisplayRangeInt : ValueDisplayRange<int>
{
	public ValueDisplayRangeInt(string start, string startInclusive, string end, string endInclusive, string imageSuffix)
		: base(start, startInclusive, end, endInclusive, imageSuffix)
	{
	}

	protected override bool ParseValue(string configuredValue, out int parsedValue)
	{
		return X3Serialization.TryParseInt32(configuredValue, out parsedValue);
	}
}
