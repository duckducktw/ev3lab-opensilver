using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.Controls.LabVIEW.Design.Ribbons;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(Control))]
public class NumericConfigureRibbonContent : IProvideRibbonContent, IRibbonContentInfoRestrictions
{
	private NumericConfigureRibbonGroup _group;

	[Import]
	public ICompositionHost Host { get; set; }

	public AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element)
	{
		if (!CanAcceptType(element))
		{
			return AdornedTypeAcceptability.Reject;
		}
		return AdornedTypeAcceptability.Accept;
	}

	private bool CanAcceptType(FrameworkElement element)
	{
		if (!(element is AttitudeIndicator))
		{
			return NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(((object)element).GetType(), typeof(NumericControl<, >));
		}
		return true;
	}

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		if (elements.Any((IDesignerItem element) => !CanAcceptType(element.View)))
		{
			return null;
		}
		if (_group == null)
		{
			_group = new NumericConfigureRibbonGroup(elements.Select((IDesignerItem item) => item.View));
			Host.CompositionContainer.SatisfyImportsOnce(_group);
		}
		else
		{
			_group.InitializeFromElements(elements.Select((IDesignerItem item) => item.View));
		}
		return new Control[1] { (Control)_group };
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		if (elements.Select((IDesignerItem item) => item.View).Any(CanAcceptType))
		{
			return new string[1] { "ControlSelectionContext" };
		}
		return null;
	}
}
