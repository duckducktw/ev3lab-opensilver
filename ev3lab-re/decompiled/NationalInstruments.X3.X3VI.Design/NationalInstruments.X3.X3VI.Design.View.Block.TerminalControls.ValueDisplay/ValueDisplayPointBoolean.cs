using NationalInstruments.SourceModel.Modeling.Parsing;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ValueDisplayPointBoolean : ValueDisplayPoint<bool>
{
	public ValueDisplayPointBoolean(string value, string imageSuffix)
		: base(value, imageSuffix)
	{
	}

	protected override bool ParseValue(string configuredValue, out bool parsedValue)
	{
		return X3Serialization.TryParseBoolean(configuredValue, out parsedValue);
	}
}
