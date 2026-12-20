using System.Windows;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideShowHideRibbonContent(typeof(XamlElement), typeof(SliderSwitchHorizontal))]
public class SliderSwitchHorizontalShowHideRibbonContent : IProvideShowHideRibbonContent, IRibbonContentInfoRestrictions
{
	private static PropertyInfoAndModelValueEntry[] _showHideEntries = new PropertyInfoAndModelValueEntry[1]
	{
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("ContentVisibility"), "Content", typeof(Visibility))
	};

	private static ShowHideInfo _showHideInfo = new ShowHideInfo(_showHideEntries, showLabelCheck: true);

	public ShowHideInfo ShowHideInfo => _showHideInfo;

	public AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element)
	{
		if ((object)((object)element).GetType() != typeof(SliderSwitchHorizontal))
		{
			return AdornedTypeAcceptability.Reject;
		}
		return AdornedTypeAcceptability.Accept;
	}
}
