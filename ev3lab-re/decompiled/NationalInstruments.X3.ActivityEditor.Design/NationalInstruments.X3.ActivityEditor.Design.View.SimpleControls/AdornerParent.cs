using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.X3.ActivityEditor.Design.View.SimpleControls;

public partial class AdornerParent : UserControl
{


	public FrameworkElement AdornedElement
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Expected Obj, but got Unknown
			return (FrameworkElement)((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children)[0];
		}
	}

	public Adorner Adorner => (Adorner)(object)((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children)[1];

	private AdornerParent()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		InitializeComponent();
		TranslateTransform val = new TranslateTransform();
		val.Y = 4.0;
		((UIElement)this).RenderTransform = (Transform)(object)val;
	}

	public AdornerParent(FrameworkElement AdornedFrameworkElement)
		: this()
	{
		if (AdornedFrameworkElement == null)
		{
			throw new ArgumentException("AdornedFrameworkElement cannot be null");
		}
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Insert(0, (UIElement)(object)AdornedFrameworkElement);
		Adorner adorner = new Adorner();
		((UIElement)adorner).Visibility = (Visibility)1;
		((FrameworkElement)adorner).HorizontalAlignment = (HorizontalAlignment)0;
		((FrameworkElement)adorner).VerticalAlignment = (VerticalAlignment)0;
		Adorner adorner2 = adorner;
		adorner2.SetAdornerParent(this);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Insert(1, (UIElement)(object)adorner2);
	}

}
