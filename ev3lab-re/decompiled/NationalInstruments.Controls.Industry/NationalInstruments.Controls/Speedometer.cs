using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class Speedometer : VehicleNumericControl
{
	public static readonly DependencyProperty ScaleTypeProperty;

	public static readonly DependencyProperty WarningArcThresholdProperty;

	public static readonly DependencyProperty ScaleArcProperty;

	public static readonly DependencyProperty ScaleProperty;

	private static readonly DependencyProperty IsAboveThresholdPropertyKey;

	internal static readonly DependencyProperty IsAboveThresholdProperty;

	private bool _privateBackingFieldForProperty_ScaleType_RevertingDependencyPropertyChange_SL;

	private bool _loaded;

	[Category("Appearance")]
	public SpeedometerScaleType ScaleType
	{
		get
		{
			return (SpeedometerScaleType)((DependencyObject)this).GetValue(ScaleTypeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleTypeProperty, (object)value);
		}
	}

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
	public PrimaryNumericScale Scale
	{
		get
		{
			return (PrimaryNumericScale)((DependencyObject)this).GetValue(ScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ScaleProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static Speedometer()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Expected Obj, but got Unknown
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected Obj, but got Unknown
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Expected Obj, but got Unknown
		ScaleTypeProperty = DependencyProperty.Register("ScaleType", typeof(SpeedometerScaleType), typeof(Speedometer), new PropertyMetadata((object)SpeedometerScaleType.Mph, (PropertyChangedCallback)ScaleTypeChangedShim));
		WarningArcThresholdProperty = DependencyProperty.Register("WarningArcThreshold", typeof(double), typeof(Speedometer), new PropertyMetadata((object)0.0, (PropertyChangedCallback)WarningArcThresholdChangedShim));
		IsAboveThresholdPropertyKey = DependencyProperty.Register("IsAboveThreshold", typeof(bool), typeof(Speedometer), new PropertyMetadata((object)false));
		IsAboveThresholdProperty = IsAboveThresholdPropertyKey;
		ScaleArcProperty = DependencyProperty.Register("ScaleArc", typeof(ArcSweep), typeof(Speedometer), new PropertyMetadata((object)new ArcSweep(120.0, 300.0).SafeFreeze(), (PropertyChangedCallback)ScaleArcChangedShim));
		ScaleProperty = DependencyProperty.Register("Scale", typeof(PrimaryNumericScale), typeof(Speedometer), new PropertyMetadata((object)new PrimaryNumericScale().SafeFreeze(), (PropertyChangedCallback)ScaleChangedShim));
	}

	public Speedometer()
	{
		base.DefaultStyleKey = typeof(Speedometer);
		InitializeInstance();
	}

	private static void ScaleTypeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Speedometer speedometer = (Speedometer)(object)d;
		if (!speedometer._privateBackingFieldForProperty_ScaleType_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!ScaleTypeValidate(newValue))
			{
				speedometer._privateBackingFieldForProperty_ScaleType_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)speedometer).SetValue(ScaleTypeProperty, e.OldValue);
				speedometer._privateBackingFieldForProperty_ScaleType_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'ScaleType'.", newValue);
			}
			speedometer.OnScaleTypeChanged();
		}
	}

	private static void WarningArcThresholdChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Speedometer speedometer = (Speedometer)(object)d;
		object newValue = e.NewValue;
		object obj = DependencyPropertyCallbacks.CoerceNonNegative<double>(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			((DependencyObject)speedometer).SetValue(WarningArcThresholdProperty, obj);
		}
		else
		{
			speedometer.OnWarningArcThresholdChanged();
		}
	}

	private static void ScaleArcChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Speedometer speedometer = (Speedometer)(object)d;
		object objA = ((DependencyObject)speedometer).ReadLocalValue(ScaleArcProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
	}

	private static void ScaleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		Speedometer speedometer = (Speedometer)(object)d;
		object objA = ((DependencyObject)speedometer).ReadLocalValue(ScaleProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
	}

	private void InitializeInstance()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		IsReadOnly = true;
		((FrameworkElement)this).Loaded += OnLoaded;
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

	private static bool ScaleTypeValidate(object value)
	{
		return !object.ReferenceEquals(value, null);
	}

	private void OnWarningArcThresholdChanged()
	{
		UpdateIsAboveThreshold();
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		if (ScaleType != null)
		{
			ScaleType.UpdateScales(this);
		}
		_loaded = true;
	}

	private void OnScaleTypeChanged()
	{
		if (_loaded && ScaleType != null)
		{
			ScaleType.UpdateScales(this);
		}
	}
}
