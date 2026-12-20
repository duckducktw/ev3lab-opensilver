using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace NationalInstruments.Controls;

[DefaultProperty("Value")]
public class LVProgressBar : ProgressBar
{
	public static readonly DependencyProperty IsPercentVisibleProperty;

	public static readonly DependencyProperty FillBrushProperty;

	private static readonly DependencyProperty FillPercentPropertyKey;

	internal static readonly DependencyProperty FillPercentProperty;

	[Category("Appearance")]
	public bool IsPercentVisible
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsPercentVisibleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsPercentVisibleProperty, (object)value);
		}
	}

	[Category("Data")]
	public int FillPercent
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(FillPercentProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(FillPercentPropertyKey, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush FillBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FillBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FillBrushProperty, (object)value);
		}
	}

	public void UpdateFillPercent()
	{
		double num = (((RangeBase)this).Value - ((RangeBase)this).Minimum) / (((RangeBase)this).Maximum - ((RangeBase)this).Minimum) * 100.0;
		if (!double.IsNaN(num))
		{
			FillPercent = (int)num;
		}
	}

	protected override void OnValueChanged(double oldValue, double newValue)
	{
		UpdateFillPercent();
		base.OnValueChanged(oldValue, newValue);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static LVProgressBar()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		IsPercentVisibleProperty = DependencyProperty.Register("IsPercentVisible", typeof(bool), typeof(LVProgressBar), new PropertyMetadata((object)false));
		FillBrushProperty = DependencyProperty.Register("FillBrush", typeof(Brush), typeof(LVProgressBar), new PropertyMetadata((object)null));
		FillPercentPropertyKey = DependencyProperty.Register("FillPercent", typeof(int), typeof(LVProgressBar), new PropertyMetadata((object)0));
		FillPercentProperty = FillPercentPropertyKey;
	}

	public LVProgressBar()
	{
		base.DefaultStyleKey = typeof(LVProgressBar);
	}
}
