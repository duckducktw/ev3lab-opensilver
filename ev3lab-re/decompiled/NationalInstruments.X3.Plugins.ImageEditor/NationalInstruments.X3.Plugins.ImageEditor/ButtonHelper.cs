using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.X3.Plugins.ImageEditor;

public class ButtonHelper : ContentControl
{
	public static readonly DependencyProperty Foreground1Property = DependencyProperty.Register("Foreground1", typeof(Brush), typeof(ButtonHelper), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty Foreground2Property = DependencyProperty.Register("Foreground2", typeof(Brush), typeof(ButtonHelper), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(ButtonHelper), new PropertyMetadata((PropertyChangedCallback)null));

	public Brush Foreground1
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(Foreground1Property);
		}
		set
		{
			((DependencyObject)this).SetValue(Foreground1Property, (object)value);
		}
	}

	public Brush Foreground2
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(Foreground2Property);
		}
		set
		{
			((DependencyObject)this).SetValue(Foreground2Property, (object)value);
		}
	}

	public static CornerRadius GetCornerRadius(DependencyObject obj)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return (CornerRadius)obj.GetValue(CornerRadiusProperty);
	}

	public static void SetCornerRadius(DependencyObject obj, CornerRadius value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		obj.SetValue(CornerRadiusProperty, (object)value);
	}

	static ButtonHelper()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
	}
}
