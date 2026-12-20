using NationalInstruments.SourceModel.Modeling.Parsing;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

public class ValueDisplayPointDouble : ValueDisplayPoint<double>
{
	public ValueDisplayPointDouble(string value, string imageSuffix)
		: base(value, imageSuffix)
	{
	}

	protected override bool ParseValue(string configuredValue, out double parsedValue)
	{
		return X3Serialization.TryParseDouble(configuredValue, out parsedValue);
	}
}
