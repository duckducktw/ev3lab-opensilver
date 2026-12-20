using NationalInstruments.SourceModel.Modeling.Parsing;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ValueDisplayPointInt : ValueDisplayPoint<int>
{
	public ValueDisplayPointInt(string value, string imageSuffix)
		: base(value, imageSuffix)
	{
	}

	protected override bool ParseValue(string configuredValue, out int parsedValue)
	{
		return X3Serialization.TryParseInt32(configuredValue, out parsedValue);
	}
}
