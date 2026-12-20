using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace NationalInstruments.X3.Base.View;

public class ImageButton : Button
{
	public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(ImageButton), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourcePressedProperty = DependencyProperty.Register("ImageSourcePressed", typeof(ImageSource), typeof(ImageButton), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceMouseOverProperty = DependencyProperty.Register("ImageSourceMouseOver", typeof(ImageSource), typeof(ImageButton), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceDisabledProperty = DependencyProperty.Register("ImageSourceDisabled", typeof(ImageSource), typeof(ImageButton), (PropertyMetadata)null);

	public ImageSource ImageSource
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceProperty, (object)value);
		}
	}

	public ImageSource ImageSourcePressed
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourcePressedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourcePressedProperty, (object)value);
		}
	}

	public ImageSource ImageSourceMouseOver
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceMouseOverProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceMouseOverProperty, (object)value);
		}
	}

	public ImageSource ImageSourceDisabled
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceDisabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceDisabledProperty, (object)value);
		}
	}

	public ImageButton()
	{
		base.DefaultStyleKey = typeof(ImageButton);
	}

	public override void OnApplyTemplate()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		Grid val = (Grid)VisualTreeHelper.GetChild((DependencyObject)(object)this, 0);
		IList<VisualStateGroup> list = (IList<VisualStateGroup>)VisualStateManager.GetVisualStateGroups((FrameworkElement)(object)val);
		VisualStateGroup val2 = list.Find((VisualStateGroup a) => a.Name == "CommonStates");
		val2.CurrentStateChanged += CommonStates_CurrentStateChanged;
	}

	private void CommonStates_CurrentStateChanged(object sender, VisualStateChangedEventArgs e)
	{
		if (e.NewState.Name == "MouseOver" || e.NewState.Name == "Pressed")
		{
			((DependencyObject)this).SetValue(Canvas.ZIndexProperty, (object)2);
		}
		else
		{
			((DependencyObject)this).SetValue(Canvas.ZIndexProperty, (object)0);
		}
	}
}
