using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.OldNumericMutation;

[ExportPropertyValidator("BitSwitchNumeric", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class OldBitSwitchPropertyValidator : OldNumericsSimpleNameChangePropertyValidator
{
	protected override string NewClassName => "BitSwitchNumeric";

	protected override string OldDefaultRepresentation => "I32";
}
