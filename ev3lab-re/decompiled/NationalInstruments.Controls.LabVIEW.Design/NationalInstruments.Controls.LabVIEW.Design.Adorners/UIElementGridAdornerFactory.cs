using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

[ExportMetadata("AdornedType", typeof(FrameworkElement))]
[ExportMetadata("ModelType", typeof(XamlElement))]
[ExportMetadata("CanvasType", typeof(Grid))]
[Export(typeof(IPushAdornerFactory))]
public class UIElementGridAdornerFactory : IPushAdornerFactory
{
	public Adorner CreateInstance(UIElement adornedElement)
	{
		FrameworkElement val = (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null);
		if (val != null)
		{
			return new UIElementGridAdorner(val);
		}
		return null;
	}
}
