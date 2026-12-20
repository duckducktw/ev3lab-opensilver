using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace NationalInstruments.X3.Base.View;

public class ImageToggleButton2 : ToggleButton
{
	public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(ImageSource), typeof(ImageToggleButton2), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceToggledProperty = DependencyProperty.Register("ImageSourceToggled", typeof(ImageSource), typeof(ImageToggleButton2), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourcePressedProperty = DependencyProperty.Register("ImageSourcePressed", typeof(ImageSource), typeof(ImageToggleButton2), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceToggledPressedProperty = DependencyProperty.Register("ImageSourceToggledPressed", typeof(ImageSource), typeof(ImageToggleButton2), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceMouseOverProperty = DependencyProperty.Register("ImageSourceMouseOver", typeof(ImageSource), typeof(ImageToggleButton2), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceToggledMouseOverProperty = DependencyProperty.Register("ImageSourceToggledMouseOver", typeof(ImageSource), typeof(ImageToggleButton2), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceDisabledProperty = DependencyProperty.Register("ImageSourceDisabled", typeof(ImageSource), typeof(ImageToggleButton2), (PropertyMetadata)null);

	public static readonly DependencyProperty ImageSourceToggledDisabledProperty = DependencyProperty.Register("ImageSourceToggledDisabled", typeof(ImageSource), typeof(ImageToggleButton2), (PropertyMetadata)null);

	private string _commonState;

	private string _checkState;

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

	public ImageSource ImageSourceToggled
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceToggledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceToggledProperty, (object)value);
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

	public ImageSource ImageSourceToggledPressed
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceToggledPressedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceToggledPressedProperty, (object)value);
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

	public ImageSource ImageSourceToggledMouseOver
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceToggledMouseOverProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceToggledMouseOverProperty, (object)value);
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

	public ImageSource ImageSourceToggledDisabled
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ImageSource)((DependencyObject)this).GetValue(ImageSourceToggledDisabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ImageSourceToggledDisabledProperty, (object)value);
		}
	}

	public ImageToggleButton2()
	{
		base.DefaultStyleKey = typeof(ImageToggleButton2);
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
		VisualStateGroup val3 = list.Find((VisualStateGroup a) => a.Name == "CheckStates");
		val3.CurrentStateChanged += CheckedStates_CurrentStateChanged;
		_commonState = val2.CurrentState.Name;
		_checkState = val3.CurrentState.Name;
	}

	private void CommonStates_CurrentStateChanged(object sender, VisualStateChangedEventArgs e)
	{
		_commonState = e.NewState.Name;
		UpdateZIndex();
	}

	private void CheckedStates_CurrentStateChanged(object sender, VisualStateChangedEventArgs e)
	{
		_checkState = e.NewState.Name;
		UpdateZIndex();
	}

	private void UpdateZIndex()
	{
		if (_checkState == "Checked")
		{
			((DependencyObject)this).SetValue(Canvas.ZIndexProperty, (object)2);
		}
		else if (_commonState == "MouseOver" || _commonState == "Pressed")
		{
			((DependencyObject)this).SetValue(Canvas.ZIndexProperty, (object)2);
		}
		else
		{
			((DependencyObject)this).SetValue(Canvas.ZIndexProperty, (object)0);
		}
	}
}
