using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NationalInstruments.Controls;

public class LVTabItem : TabItem
{
	public static readonly DependencyProperty UnselectedBrushProperty = DependencyProperty.Register("UnselectedBrush", typeof(Brush), typeof(LVTabItem), (PropertyMetadata)null);

	public static readonly DependencyProperty HeaderForegroundProperty = DependencyProperty.Register("HeaderForeground", typeof(Brush), typeof(LVTabItem), new PropertyMetadata((object)new SolidColorBrush(Colors.Black)));

	[Category("Appearance")]
	public Brush UnselectedBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(UnselectedBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UnselectedBrushProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush HeaderForeground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(HeaderForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderForegroundProperty, (object)value);
		}
	}

	public LVTabItem()
	{
		base.DefaultStyleKey = typeof(LVTabItem);
	}

	static LVTabItem()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected Obj, but got Unknown
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
	}
}
