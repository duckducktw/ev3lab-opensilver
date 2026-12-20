using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public abstract class VehicleNumericControl : NumericControl<double, double>
{
	public static readonly DependencyProperty MaximumValueProperty;

	public static readonly DependencyProperty PointerBrushProperty;

	public static readonly DependencyProperty WarningArcBrushProperty;

	public static readonly DependencyProperty WarningArcVisibilityProperty;

	private bool _privateBackingFieldForProperty_MaximumValue_RevertingDependencyPropertyChange_SL;

	[Category("Behavior")]
	public double MaximumValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(MaximumValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MaximumValueProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush PointerBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(PointerBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PointerBrushProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush WarningArcBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(WarningArcBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(WarningArcBrushProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Visibility WarningArcVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(WarningArcVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(WarningArcVisibilityProperty, (object)value);
		}
	}

	protected sealed override Range<double> ActualRange => new Range<double>(0.0, MaximumValue);

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static VehicleNumericControl()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		PointerBrushProperty = DependencyProperty.Register("PointerBrush", typeof(Brush), typeof(VehicleNumericControl), new PropertyMetadata((object)null));
		WarningArcBrushProperty = DependencyProperty.Register("WarningArcBrush", typeof(Brush), typeof(VehicleNumericControl), new PropertyMetadata((object)null));
		WarningArcVisibilityProperty = DependencyProperty.Register("WarningArcVisibility", typeof(Visibility), typeof(VehicleNumericControl), new PropertyMetadata((object)(Visibility)0));
		MaximumValueProperty = DependencyProperty.Register("MaximumValue", typeof(double), typeof(VehicleNumericControl), new PropertyMetadata((object)double.MaxValue, (PropertyChangedCallback)MaximumValueChangedShim));
	}

	protected virtual void OnMaximumValueChanged(double oldValue, double newValue)
	{
		OnMaximumValueChanged();
	}

	private static void MaximumValueChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		VehicleNumericControl vehicleNumericControl = (VehicleNumericControl)(object)d;
		if (!vehicleNumericControl._privateBackingFieldForProperty_MaximumValue_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsGreaterThanZeroAndNotSpecialValue<double>(newValue))
			{
				vehicleNumericControl._privateBackingFieldForProperty_MaximumValue_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)vehicleNumericControl).SetValue(MaximumValueProperty, e.OldValue);
				vehicleNumericControl._privateBackingFieldForProperty_MaximumValue_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'MaximumValue'.", newValue);
			}
			vehicleNumericControl.OnMaximumValueChanged((double)e.OldValue, (double)e.NewValue);
		}
	}

	private void OnMaximumValueChanged()
	{
		InvalidateCoercedValue();
	}

	private static bool MaximumValueValidate(object value)
	{
		double num = value.AssertType<double>(new string[0]);
		return num > 0.0;
	}
}
