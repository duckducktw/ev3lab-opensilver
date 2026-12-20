using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;

namespace NationalInstruments.Controls;

public class Tachometer : VehicleNumericControl
{
	public static readonly DependencyProperty WarningArcThresholdProperty;

	public static readonly DependencyProperty ScaleArcProperty;

	public static readonly DependencyProperty ScaleProperty;

	private static readonly DependencyProperty IsAboveThresholdPropertyKey;

	internal static readonly DependencyProperty IsAboveThresholdProperty;

	[Category("Behavior")]
	public double WarningArcThreshold
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(WarningArcThresholdProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WarningArcThresholdProperty, (object)value);
		}
	}

	[Category("Data")]
	public bool IsAboveThreshold
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsAboveThresholdProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(IsAboveThresholdPropertyKey, (object)value);
		}
	}

	[Category("Appearance")]
	public ArcSweep ScaleArc
	{
		get
		{
			return (ArcSweep)((DependencyObject)this).GetValue(ScaleArcProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleArcProperty, (object)value);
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
	static Tachometer()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		WarningArcThresholdProperty = DependencyProperty.Register("WarningArcThreshold", typeof(double), typeof(Tachometer), new PropertyMetadata((object)0.0, (PropertyChangedCallback)WarningArcThresholdChangedShim));
		IsAboveThresholdPropertyKey = DependencyProperty.Register("IsAboveThreshold", typeof(bool), typeof(Tachometer), new PropertyMetadata((object)false));
		IsAboveThresholdProperty = IsAboveThresholdPropertyKey;
		ScaleArcProperty = DependencyProperty.Register("ScaleArc", typeof(ArcSweep), typeof(Tachometer), new PropertyMetadata((object)new ArcSweep(120.0, 300.0).SafeFreeze(), (PropertyChangedCallback)ScaleArcChangedShim));
		ScaleProperty = DependencyProperty.Register("Scale", typeof(NumericScale), typeof(Tachometer), new PropertyMetadata((object)new NumericScale().SafeFreeze(), (PropertyChangedCallback)ScaleChangedShim));
	}

	public Tachometer()
	{
		base.DefaultStyleKey = typeof(Tachometer);
		InitializeInstance();
	}

	private static void WarningArcThresholdChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Tachometer tachometer = (Tachometer)(object)d;
		object newValue = e.NewValue;
		object obj = DependencyPropertyCallbacks.CoerceNonNegative<double>(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)tachometer).SetValue(WarningArcThresholdProperty, obj);
		}
		else
		{
			tachometer.OnWarningArcThresholdChanged();
		}
	}

	private static void ScaleArcChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Tachometer tachometer = (Tachometer)(object)d;
		object objA = ((DependencyObject)tachometer).ReadLocalValue(ScaleArcProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
	}

	private static void ScaleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Tachometer tachometer = (Tachometer)(object)d;
		object objA = ((DependencyObject)tachometer).ReadLocalValue(ScaleProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
	}

	private void InitializeInstance()
	{
		IsReadOnly = true;
		UpdateIsAboveThreshold();
	}

	protected override void OnCoercedValueChanged(double oldValue, double newValue)
	{
		base.OnCoercedValueChanged(oldValue, newValue);
		UpdateIsAboveThreshold();
	}

	private void UpdateIsAboveThreshold()
	{
		IsAboveThreshold = CoercedValue > WarningArcThreshold;
	}

	private void OnWarningArcThresholdChanged()
	{
		UpdateIsAboveThreshold();
	}
}
