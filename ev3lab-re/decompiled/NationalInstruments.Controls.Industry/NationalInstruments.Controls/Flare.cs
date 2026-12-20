using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls;

[TemplatePart(Name = "PART_FlameHost", Type = typeof(Grid))]
public class Flare : Control
{
	private const string LayoutRootPartName = "PART_FlameHost";

	private Grid _root;

	public static readonly DependencyProperty ValuePercentProperty = DependencyProperty.Register("Value", typeof(double), typeof(Flare), new PropertyMetadata((object)100.0, (PropertyChangedCallback)ValuePercentChanged));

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

	public Flare()
	{
		base.DefaultStyleKey = typeof(Flare);
	}

	public override void OnApplyTemplate()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		DependencyObject templateChild = base.GetTemplateChild("PART_FlameHost");
		_root = (Grid)(object)((templateChild is Grid) ? templateChild : null);
		if (_root != null)
		{
			((PresentationFrameworkCollection<RowDefinition>)(object)_root.RowDefinitions).Clear();
			((PresentationFrameworkCollection<RowDefinition>)(object)_root.RowDefinitions).Add(new RowDefinition());
			((PresentationFrameworkCollection<RowDefinition>)(object)_root.RowDefinitions).Add(new RowDefinition());
		}
		OnValuePercentChanged();
		VisualStateManager.GoToState((Control)(object)this, "Normal", false);
	}

	private static void ValuePercentChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		Flare flare = (Flare)sender;
		flare.OnValuePercentChanged();
	}

	protected virtual void OnValuePercentChanged()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (_root != null)
		{
			double num = Math.Max(0.0, Math.Min(100.0, ValuePercent)) / 100.0;
			((PresentationFrameworkCollection<RowDefinition>)(object)_root.RowDefinitions)[0].Height = new GridLength(1.0 - num, (GridUnitType)2);
			((PresentationFrameworkCollection<RowDefinition>)(object)_root.RowDefinitions)[1].Height = new GridLength(num, (GridUnitType)2);
		}
	}

	static Flare()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
	}
}
