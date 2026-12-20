using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideShowHideRibbonContent(typeof(XamlElement), typeof(Control))]
public class RadixNumericTextBoxShowHideRibbonContent : IProvideShowHideRibbonContent, IRibbonContentInfoRestrictions
{
	private static PropertyInfoAndModelValueEntry[] _valueProperties = new PropertyInfoAndModelValueEntry[2]
	{
		new NumericShowArrowsPropertyInfoAndModelValueEntry(),
		new NumericShowRadixPropertyInfoAndModelValueEntry()
	};

	private static ShowHideInfo _showHideInfo = new ShowHideInfo(_valueProperties, showLabelCheck: true);

	public ShowHideInfo ShowHideInfo => _showHideInfo;

	public AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element)
	{
		if (!NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(((object)element).GetType(), typeof(RadixNumericTextBox<>)))
		{
			return AdornedTypeAcceptability.Reject;
		}
		return AdornedTypeAcceptability.Accept;
	}
}
