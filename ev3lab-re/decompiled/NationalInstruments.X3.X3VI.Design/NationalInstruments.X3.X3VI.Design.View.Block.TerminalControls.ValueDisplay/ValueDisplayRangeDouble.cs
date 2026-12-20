using NationalInstruments.SourceModel.Modeling.Parsing;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ValueDisplayRangeDouble : ValueDisplayRange<double>
{
	public ValueDisplayRangeDouble(string start, string startInclusive, string end, string endInclusive, string imageSuffix)
		: base(start, startInclusive, end, endInclusive, imageSuffix)
	{
	}

	protected override bool ParseValue(string configuredValue, out double parsedValue)
	{
		return X3Serialization.TryParseDouble(configuredValue, out parsedValue);
	}
}
