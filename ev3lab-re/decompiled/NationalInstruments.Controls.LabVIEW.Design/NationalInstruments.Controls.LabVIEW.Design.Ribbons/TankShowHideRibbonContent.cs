using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideShowHideRibbonContent(typeof(XamlElement), typeof(Control))]
public class TankShowHideRibbonContent : IProvideShowHideRibbonContent, IRibbonContentInfoRestrictions
{
	private static PropertyInfoAndModelValueEntry[] _showHideEntries = new PropertyInfoAndModelValueEntry[1]
	{
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("PrimaryScaleVisibility"), "Primary Scale", typeof(Visibility))
	};

	private static ShowHideInfo _showHideInfo = new ShowHideInfo(_showHideEntries, showLabelCheck: true);

	public ShowHideInfo ShowHideInfo => _showHideInfo;

	public AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element)
	{
		if (!NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(((object)element).GetType(), typeof(NumericPointer<, >)))
		{
			return AdornedTypeAcceptability.Reject;
		}
		return AdornedTypeAcceptability.Accept;
	}
}
