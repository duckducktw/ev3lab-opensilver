using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideShowHideRibbonContent(typeof(XamlElement), typeof(TextBox))]
public class TextBoxControlShowHideRibbonContent : IProvideShowHideRibbonContent, IRibbonContentInfoRestrictions
{
	private static readonly PropertyIdentifier _vScrollBarVisIdentifier = new PropertyIdentifier("VerticalScrollBarVisibility");

	private static readonly PropertyIdentifier _hScrollBarVisIdentifier = new PropertyIdentifier("HorizontalScrollBarVisibility");

	private static PropertyInfoAndModelValueEntry[] _showHideEntries = new PropertyInfoAndModelValueEntry[2]
	{
		new PropertyInfoAndModelValueEntry(_vScrollBarVisIdentifier, "Vertical Scroll Bar", typeof(ScrollBarVisibility)),
		new PropertyInfoAndModelValueEntry(_hScrollBarVisIdentifier, "Horizontal Scroll Bar", typeof(ScrollBarVisibility))
	};

	private static ShowHideInfo _showHideInfo = new ShowHideInfo(_showHideEntries, showLabelCheck: true);

	public ShowHideInfo ShowHideInfo => _showHideInfo;

	public AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element)
	{
		if (!typeof(TextBox).IsAssignableFrom(((object)element).GetType()) && !typeof(StringControl).IsAssignableFrom(((object)element).GetType()))
		{
			return AdornedTypeAcceptability.Reject;
		}
		return AdornedTypeAcceptability.Accept;
	}
}
