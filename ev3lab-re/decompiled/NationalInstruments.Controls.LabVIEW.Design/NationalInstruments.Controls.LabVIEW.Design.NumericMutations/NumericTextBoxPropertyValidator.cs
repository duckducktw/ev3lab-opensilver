using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.NumericMutations;

[ExportPropertyValidator("NumericTextBox", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class NumericTextBoxPropertyValidator : IPropertyValidator
{
	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		elementToValidate.RenameAttribute("RangeAllowsUndefinedValues", "AllowUndefinedValues");
	}
}
