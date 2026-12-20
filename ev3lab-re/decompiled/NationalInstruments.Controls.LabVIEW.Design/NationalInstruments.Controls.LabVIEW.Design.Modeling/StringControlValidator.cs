using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Modeling;

[ExportPropertyValidator("StringControl", "http://schemas.ni.com/controls/2009/xaml/presentation")]
public class StringControlValidator : IPropertyValidator
{
	private const string SilverlightSelectionBackgroundName = "SelectionBackground";

	private const string WPFSelectionBackgroundName = "SelectionBrush";

	public void ValidateProperties(TypelessXamlElement elementToValidate)
	{
		if (elementToValidate.HasNamedAttribute("SelectionBackground"))
		{
			if (!elementToValidate.HasNamedAttribute("SelectionBrush"))
			{
				elementToValidate.RenameAttribute("SelectionBackground", "SelectionBrush");
			}
			else
			{
				elementToValidate.RemoveNamedAttribute("SelectionBackground");
			}
		}
		if (elementToValidate.TryGetNamedAttributeStringValue("SelectionForeground", out var _))
		{
			elementToValidate.RemoveNamedAttribute("SelectionForeground");
		}
	}
}
