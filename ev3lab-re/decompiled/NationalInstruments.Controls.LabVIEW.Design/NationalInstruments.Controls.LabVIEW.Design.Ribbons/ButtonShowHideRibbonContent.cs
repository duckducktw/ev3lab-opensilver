using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideShowHideRibbonContent(typeof(XamlElement), typeof(ButtonBase))]
public class ButtonShowHideRibbonContent : IProvideShowHideRibbonContent, IRibbonContentInfoRestrictions
{
	private static PropertyInfoAndModelValueEntry[] _showHideEntries = new PropertyInfoAndModelValueEntry[1]
	{
		new PropertyInfoAndModelValueEntry(new PropertyIdentifier("ContentVisibility"), "Content", typeof(Visibility))
	};

	private static ShowHideInfo _showHideInfo = new ShowHideInfo(_showHideEntries, showLabelCheck: true);

	private static readonly Type[] _contentVisibilityBooleanTypes = new Type[5]
	{
		typeof(NIButton),
		typeof(RoundButton),
		typeof(ArrowButton),
		typeof(LVCheckBox),
		typeof(LVRadioButton)
	};

	public ShowHideInfo ShowHideInfo => _showHideInfo;

	public AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element)
	{
		Type type = ((object)element).GetType();
		return (!Enumerable.Contains(_contentVisibilityBooleanTypes, type)) ? AdornedTypeAcceptability.Reject : AdornedTypeAcceptability.Accept;
	}
}
