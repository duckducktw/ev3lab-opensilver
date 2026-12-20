using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

[DefaultProperty("ValuePercent")]
public class BunsenBurner : Control
{
	private Flame _flame;

	public static readonly DependencyProperty ValuePercentProperty = DependencyProperty.Register("ValuePercent", typeof(double), typeof(BunsenBurner), new PropertyMetadata((object)100.0, (PropertyChangedCallback)ValuePercentChanged));

	[Category("Appearance")]
	public double ValuePercent
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ValuePercentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValuePercentProperty, (object)value);
		}
	}

	public BunsenBurner()
	{
		base.DefaultStyleKey = typeof(BunsenBurner);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		_flame = base.GetTemplateChild("PART_Flame") as Flame;
		OnValuePercentChanged();
	}

	private static void ValuePercentChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		BunsenBurner bunsenBurner = (BunsenBurner)sender;
		bunsenBurner.OnValuePercentChanged();
	}

	protected virtual void OnValuePercentChanged()
	{
		if (_flame != null)
		{
			_flame.ValuePercent = ValuePercent;
		}
	}

	static BunsenBurner()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
	}
}
