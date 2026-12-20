using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(TextBox))]
public class StringConfigureRibbonContent : IProvideRibbonContent, IRibbonContentInfoRestrictions
{
	public AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element)
	{
		if (!typeof(TextBox).IsAssignableFrom(((object)element).GetType()) && !typeof(StringControl).IsAssignableFrom(((object)element).GetType()))
		{
			return AdornedTypeAcceptability.Reject;
		}
		return AdornedTypeAcceptability.Accept;
	}

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> selection)
	{
		if (selection.Count() != 0)
		{
			TextBoxConfigureRibbonContentViewModel dataContext = new TextBoxConfigureRibbonContentViewModel(selection.Select((IDesignerItem item) => item.View));
			StringControlConfigureRibbonGroup stringControlConfigureRibbonGroup = new StringControlConfigureRibbonGroup();
			((FrameworkElement)stringControlConfigureRibbonGroup).DataContext = dataContext;
			return new Control[1] { (Control)stringControlConfigureRibbonGroup };
		}
		return null;
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> selection)
	{
		return new string[1] { "ControlSelectionContext" };
	}
}
