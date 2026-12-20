using NationalInstruments.SourceModel.Modeling.Parsing;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ValueDisplayPointString : ValueDisplayPoint<string>
{
	public ValueDisplayPointString(string value, string imageSuffix)
		: base(value, imageSuffix)
	{
	}

	protected override bool ParseValue(string configuredValue, out string parsedValue)
	{
		return X3Serialization.TryParseString(configuredValue, out parsedValue);
	}
}
