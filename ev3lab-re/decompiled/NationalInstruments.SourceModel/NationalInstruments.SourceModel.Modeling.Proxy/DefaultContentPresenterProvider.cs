using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.SourceModel.Modeling.Proxy;

public class DefaultContentPresenterProvider : IContentPresenterProvider
{
	public FrameworkElement CreateEditingPresenter(FrameworkElement proxiedElement)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		Grid val = new Grid();
		((FrameworkElement)val).HorizontalAlignment = (HorizontalAlignment)0;
		((FrameworkElement)val).VerticalAlignment = (VerticalAlignment)0;
		((Panel)val).Background = (Brush)(object)Brushes.Transparent;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)proxiedElement);
		return (FrameworkElement)(object)val;
	}

	public void Initialize(XamlElement ownerModel)
	{
	}
}
