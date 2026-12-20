using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("Int64Meter", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class Int64MeterPropertyValidator : NumericPointerPropertyValidator
{
	protected override string ClassName => "Int64Meter";
}
