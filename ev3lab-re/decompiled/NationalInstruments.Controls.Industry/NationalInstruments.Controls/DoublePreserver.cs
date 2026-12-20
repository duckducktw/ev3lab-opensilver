using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public static class DoublePreserver
{
	public static readonly DependencyProperty InitialValueProperty;

	public static readonly DependencyProperty InitialIntervalProperty;

	public static readonly DependencyProperty InitialMinimumProperty;

	public static readonly DependencyProperty InitialMaximumProperty;

	public static readonly DependencyProperty InitialMaximumValueProperty;

	public static readonly DependencyProperty InitialWarningRangePercentageProperty;

	public static readonly DependencyProperty InitialWarningArcPercentageProperty;

	public static readonly DependencyProperty InitialWarningArcThresholdProperty;

	private static readonly IFormatProvider _serializationFormatProvider;

	private static readonly string[] _numericProperties;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static DoublePreserver()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Expected Obj, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Expected Obj, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected Obj, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Expected Obj, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Expected Obj, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Expected Obj, but got Unknown
		//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Expected Obj, but got Unknown
		_serializationFormatProvider = CultureInfo.InvariantCulture;
		_numericProperties = new string[7] { "Value", "Interval", "Minimum", "Maximum", "MaximumValue", "WarningArcPercentage", "WarningArcThreshold" };
		InitialValueProperty = DependencyProperty.RegisterAttached("InitialValue", typeof(string), typeof(DoublePreserver), new PropertyMetadata((object)null, (PropertyChangedCallback)InitialValueChanged));
		InitialIntervalProperty = DependencyProperty.RegisterAttached("InitialInterval", typeof(string), typeof(DoublePreserver), new PropertyMetadata((object)null, (PropertyChangedCallback)InitialIntervalChanged));
		InitialMinimumProperty = DependencyProperty.RegisterAttached("InitialMinimum", typeof(string), typeof(DoublePreserver), new PropertyMetadata((object)null, (PropertyChangedCallback)InitialMinimumChanged));
		InitialMaximumProperty = DependencyProperty.RegisterAttached("InitialMaximum", typeof(string), typeof(DoublePreserver), new PropertyMetadata((object)null, (PropertyChangedCallback)InitialMaximumChanged));
		InitialMaximumValueProperty = DependencyProperty.RegisterAttached("InitialMaximumValue", typeof(string), typeof(DoublePreserver), new PropertyMetadata((object)null, (PropertyChangedCallback)InitialMaximumValueChanged));
		InitialWarningRangePercentageProperty = DependencyProperty.RegisterAttached("InitialWarningRangePercentage", typeof(string), typeof(DoublePreserver), new PropertyMetadata((object)null, (PropertyChangedCallback)InitialWarningRangePercentageChanged));
		InitialWarningArcPercentageProperty = DependencyProperty.RegisterAttached("InitialWarningArcPercentage", typeof(string), typeof(DoublePreserver), new PropertyMetadata((object)null, (PropertyChangedCallback)InitialWarningArcPercentageChanged));
		InitialWarningArcThresholdProperty = DependencyProperty.RegisterAttached("InitialWarningArcThreshold", typeof(string), typeof(DoublePreserver), new PropertyMetadata((object)null, (PropertyChangedCallback)InitialWarningArcThresholdChanged));
	}

	public static string GetInitialValue(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (string)((DependencyObject)element).GetValue(InitialValueProperty);
	}

	public static void SetInitialValue(UIElement element, string value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(InitialValueProperty, (object)value);
	}

	public static string GetInitialInterval(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (string)((DependencyObject)element).GetValue(InitialIntervalProperty);
	}

	public static void SetInitialInterval(UIElement element, string value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(InitialIntervalProperty, (object)value);
	}

	public static string GetInitialMinimum(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (string)((DependencyObject)element).GetValue(InitialMinimumProperty);
	}

	public static void SetInitialMinimum(UIElement element, string value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(InitialMinimumProperty, (object)value);
	}

	public static string GetInitialMaximum(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (string)((DependencyObject)element).GetValue(InitialMaximumProperty);
	}

	public static void SetInitialMaximum(UIElement element, string value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(InitialMaximumProperty, (object)value);
	}

	public static string GetInitialMaximumValue(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (string)((DependencyObject)element).GetValue(InitialMaximumValueProperty);
	}

	public static void SetInitialMaximumValue(UIElement element, string value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(InitialMaximumValueProperty, (object)value);
	}

	public static string GetInitialWarningRangePercentage(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (string)((DependencyObject)element).GetValue(InitialWarningRangePercentageProperty);
	}

	public static void SetInitialWarningRangePercentage(UIElement element, string value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(InitialWarningRangePercentageProperty, (object)value);
	}

	public static string GetInitialWarningArcPercentage(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (string)((DependencyObject)element).GetValue(InitialWarningArcPercentageProperty);
	}

	public static void SetInitialWarningArcPercentage(UIElement element, string value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(InitialWarningArcPercentageProperty, (object)value);
	}

	public static string GetInitialWarningArcThreshold(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (string)((DependencyObject)element).GetValue(InitialWarningArcThresholdProperty);
	}

	public static void SetInitialWarningArcThreshold(UIElement element, string value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(InitialWarningArcThresholdProperty, (object)value);
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "Two return values are needed.")]
	public static bool IsPreservedProperty(string numericProperty, out string attachedProperty)
	{
		if (Enumerable.Contains(_numericProperties, numericProperty, StringComparer.Ordinal))
		{
			attachedProperty = "Initial" + numericProperty;
			return true;
		}
		attachedProperty = string.Empty;
		return false;
	}

	public static string ToRoundtripString(double value)
	{
		return value.ToString("R", _serializationFormatProvider);
	}

	private static void SetProperty(DependencyObject numeric, DependencyProperty property, object newValue)
	{
		if (numeric != null && newValue != null && double.TryParse(newValue.ToString(), NumberStyles.Any, _serializationFormatProvider, out var result))
		{
			numeric.SetValue(property, (object)result);
		}
	}

	private static void InitialValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		SetProperty(sender, NumericControl<double, double>.ValueProperty, e.NewValue);
	}

	private static void InitialIntervalChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		SetProperty(sender, NumericControl<double, double>.IntervalProperty, e.NewValue);
	}

	private static void InitialMinimumChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		SetProperty((DependencyObject)(object)(sender as FiniteNumericControl<double, double>), FiniteNumericControl<double, double>.MinimumProperty, e.NewValue);
		SetProperty((DependencyObject)(object)(sender as NumericTextBase<double, double>), NumericTextBase<double, double>.MinimumProperty, e.NewValue);
	}

	private static void InitialMaximumChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		SetProperty((DependencyObject)(object)(sender as FiniteNumericControl<double, double>), FiniteNumericControl<double, double>.MaximumProperty, e.NewValue);
		SetProperty((DependencyObject)(object)(sender as NumericTextBase<double, double>), NumericTextBase<double, double>.MaximumProperty, e.NewValue);
	}

	private static void InitialMaximumValueChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		SetProperty(sender, VehicleNumericControl.MaximumValueProperty, e.NewValue);
	}

	private static void InitialWarningRangePercentageChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		SetProperty(sender, FuelGauge.WarningArcPercentageProperty, e.NewValue);
	}

	private static void InitialWarningArcPercentageChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		SetProperty(sender, FuelGauge.WarningArcPercentageProperty, e.NewValue);
	}

	private static void InitialWarningArcThresholdChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
	{
		SetProperty((DependencyObject)(object)(sender as Speedometer), Speedometer.WarningArcThresholdProperty, e.NewValue);
		SetProperty((DependencyObject)(object)(sender as Tachometer), Tachometer.WarningArcThresholdProperty, e.NewValue);
	}
}
