using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls;

public class FuelGauge : VehicleNumericControl
{
	public static readonly DependencyProperty WarningArcPercentageProperty;

	public static readonly DependencyProperty LowFuelBrushProperty;

	public static readonly DependencyProperty ScaleProperty;

	private static readonly DependencyProperty IsLowOnFuelPropertyKey;

	internal static readonly DependencyProperty IsLowOnFuelProperty;

	[Category("Behavior")]
	public double WarningArcPercentage
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(WarningArcPercentageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WarningArcPercentageProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush LowFuelBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(LowFuelBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LowFuelBrushProperty, (object)value);
		}
	}

	[Category("Data")]
	public bool IsLowOnFuel
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsLowOnFuelProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(IsLowOnFuelPropertyKey, (object)value);
		}
	}

	[Category("Appearance")]
	public NumericScale Scale
	{
		get
		{
			return (NumericScale)((DependencyObject)this).GetValue(ScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static FuelGauge()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		LowFuelBrushProperty = DependencyProperty.Register("LowFuelBrush", typeof(Brush), typeof(FuelGauge), new PropertyMetadata((object)null));
		WarningArcPercentageProperty = DependencyProperty.Register("WarningArcPercentage", typeof(double), typeof(FuelGauge), new PropertyMetadata((object)0.0, (PropertyChangedCallback)WarningArcPercentageChangedShim));
		IsLowOnFuelPropertyKey = DependencyProperty.Register("IsLowOnFuel", typeof(bool), typeof(FuelGauge), new PropertyMetadata((object)false));
		IsLowOnFuelProperty = IsLowOnFuelPropertyKey;
		ScaleProperty = DependencyProperty.Register("Scale", typeof(NumericScale), typeof(FuelGauge), new PropertyMetadata((object)new NumericScale().SafeFreeze(), (PropertyChangedCallback)ScaleChangedShim));
	}

	public FuelGauge()
	{
		base.DefaultStyleKey = typeof(FuelGauge);
		InitializeInstance();
	}

	private static void WarningArcPercentageChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FuelGauge fuelGauge = (FuelGauge)(object)d;
		fuelGauge.OnWarningArcPercentageChanged();
	}

	private static void ScaleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FuelGauge fuelGauge = (FuelGauge)(object)d;
		object objA = ((DependencyObject)fuelGauge).ReadLocalValue(ScaleProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
	}

	private void InitializeInstance()
	{
		IsReadOnly = true;
		UpdateIsLowOnFuel();
	}

	protected override void OnCoercedValueChanged(double oldValue, double newValue)
	{
		base.OnCoercedValueChanged(oldValue, newValue);
		UpdateIsLowOnFuel();
	}

	protected override void OnMaximumValueChanged(double oldValue, double newValue)
	{
		base.OnMaximumValueChanged(oldValue, newValue);
		UpdateIsLowOnFuel();
	}

	private void OnWarningArcPercentageChanged()
	{
		UpdateIsLowOnFuel();
	}

	private void UpdateIsLowOnFuel()
	{
		IsLowOnFuel = CoercedValue <= MaximumValue * WarningArcPercentage;
	}
}
