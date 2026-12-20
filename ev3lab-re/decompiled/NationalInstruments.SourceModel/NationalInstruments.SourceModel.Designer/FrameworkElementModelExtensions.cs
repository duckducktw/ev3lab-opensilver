using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.SourceModel.Designer;

public static class FrameworkElementModelExtensions
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Proxied", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	public static FrameworkElement GetProxiedObject(this FrameworkElementModel element, DesignerEditControl editControl)
	{
		if (editControl != null)
		{
			FrameworkElement reference = editControl.TryGetVisualForModel(element);
			object obj = element.ProxiedObjectFromReference(reference);
			return (FrameworkElement)((obj is FrameworkElement) ? obj : null);
		}
		return null;
	}
}
