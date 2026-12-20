using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

[ExportProvideRibbonContent(typeof(XamlElement), typeof(Control))]
public class ArrayViewerConfigureRibbonContent : IRibbonContentInfoRestrictions, IProvideRibbonContent
{
	private ArrayViewerConfigureRibbonGroup _group;

	public AdornedTypeAcceptability CanAcceptAdornedType(FrameworkElement element)
	{
		ArrayViewer arrayViewer = GetArrayViewer(element);
		if (arrayViewer == null)
		{
			return AdornedTypeAcceptability.Reject;
		}
		return AdornedTypeAcceptability.Accept;
	}

	public IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> elements)
	{
		IEnumerable<ArrayViewerProxy> enumerable = elements.Select((IDesignerItem item) => item.Model).OfType<ArrayViewerProxy>();
		if (enumerable.Any())
		{
			if (_group == null)
			{
				_group = new ArrayViewerConfigureRibbonGroup(enumerable);
			}
			else
			{
				_group.UpdateFromElements(enumerable);
			}
			return new Control[1] { (Control)_group };
		}
		return null;
	}

	public IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> elements)
	{
		return new string[1] { "ControlSelectionContext" };
	}

	private static ArrayViewer GetArrayViewer(FrameworkElement element)
	{
		ArrayViewer arrayViewer = element as ArrayViewer;
		if (arrayViewer == null)
		{
			XamlElement xamlElement = ((!(DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)element) is XamlElement xamlElement2)) ? null : (xamlElement2.Parent as XamlElement));
			ArrayViewerProxy arrayViewerProxy = ((xamlElement == null) ? null : (xamlElement.OwningXamlElement as ArrayViewerProxy));
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)element);
			object reference = designer.TryGetVisualForModel(arrayViewerProxy);
			arrayViewer = ((arrayViewerProxy == null) ? null : (arrayViewerProxy.ProxiedObjectFromReference(reference) as ArrayViewer));
		}
		return arrayViewer;
	}
}
