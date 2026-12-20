using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(ValueFormatterGroupConverter))]
public sealed class ValueFormatterGroup : ValuePresenter, IValueFormatter
{
	public static readonly DependencyProperty SeparatorProperty;

	public static readonly DependencyProperty DefaultFormatterProperty;

	public static readonly DependencyProperty ValueFormattersProperty;

	public static readonly DependencyProperty BackgroundProperty;

	public static readonly DependencyProperty ForegroundProperty;

	public static readonly DependencyProperty FontFamilyProperty;

	public static readonly DependencyProperty FontSizeProperty;

	public static readonly DependencyProperty FontStretchProperty;

	public static readonly DependencyProperty FontStyleProperty;

	public static readonly DependencyProperty FontWeightProperty;

	private bool _privateBackingFieldForProperty_Separator_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_DefaultFormatter_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_ValueFormatters_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Background_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Foreground_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_FontFamily_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_FontSize_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_FontStretch_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_FontStyle_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_FontWeight_RevertingDependencyPropertyChange_SL;

	public string Separator
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(SeparatorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SeparatorProperty, (object)value);
		}
	}

	public ValueFormatter DefaultFormatter
	{
		get
		{
			return (ValueFormatter)((DependencyObject)this).GetValue(DefaultFormatterProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DefaultFormatterProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
	public ValueFormatterCollection ValueFormatters
	{
		get
		{
			return (ValueFormatterCollection)((DependencyObject)this).GetValue(ValueFormattersProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ValueFormattersProperty, (object)value);
		}
	}

	public Brush Background
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BackgroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BackgroundProperty, (object)value);
		}
	}

	public Brush Foreground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(ForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ForegroundProperty, (object)value);
		}
	}

	public FontFamily FontFamily
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (FontFamily)((DependencyObject)this).GetValue(FontFamilyProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FontFamilyProperty, (object)value);
		}
	}

	public double? FontSize
	{
		get
		{
			return (double?)((DependencyObject)this).GetValue(FontSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FontSizeProperty, (object)value);
		}
	}

	public FontStretch? FontStretch
	{
		get
		{
			return (FontStretch?)((DependencyObject)this).GetValue(FontStretchProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FontStretchProperty, (object)value);
		}
	}

	public FontStyle? FontStyle
	{
		get
		{
			return (FontStyle?)((DependencyObject)this).GetValue(FontStyleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FontStyleProperty, (object)value);
		}
	}

	public FontWeight? FontWeight
	{
		get
		{
			return (FontWeight?)((DependencyObject)this).GetValue(FontWeightProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FontWeightProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ValueFormatterGroup()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Expected Obj, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Expected Obj, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_014a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Expected Obj, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected Obj, but got Unknown
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_019b: Expected Obj, but got Unknown
		//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected Obj, but got Unknown
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Expected Obj, but got Unknown
		//IL_0210: Unknown result type (might be due to invalid IL or missing references)
		//IL_021a: Expected Obj, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected Obj, but got Unknown
		//IL_0252: Unknown result type (might be due to invalid IL or missing references)
		//IL_025c: Expected Obj, but got Unknown
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected Obj, but got Unknown
		SeparatorProperty = DependencyProperty.Register("Separator", typeof(string), typeof(ValueFormatterGroup), new PropertyMetadata((object)CultureInfo.CurrentCulture.TextInfo.ListSeparator, (PropertyChangedCallback)SeparatorChangedShim));
		DefaultFormatterProperty = DependencyProperty.Register("DefaultFormatter", typeof(ValueFormatter), typeof(ValueFormatterGroup), new PropertyMetadata((object)new GeneralValueFormatter().SafeFreeze(), (PropertyChangedCallback)DefaultFormatterChangedShim));
		ValueFormattersProperty = DependencyProperty.Register("ValueFormatters", typeof(ValueFormatterCollection), typeof(ValueFormatterGroup), new PropertyMetadata((object)new ValueFormatterCollection().SafeFreeze(), (PropertyChangedCallback)ValueFormattersChangedShim));
		BackgroundProperty = DependencyProperty.Register("Background", typeof(Brush), typeof(ValueFormatterGroup), new PropertyMetadata((object)null, (PropertyChangedCallback)BackgroundChangedShim));
		ForegroundProperty = DependencyProperty.Register("Foreground", typeof(Brush), typeof(ValueFormatterGroup), new PropertyMetadata((object)null, (PropertyChangedCallback)ForegroundChangedShim));
		FontFamilyProperty = DependencyProperty.Register("FontFamily", typeof(FontFamily), typeof(ValueFormatterGroup), new PropertyMetadata((object)null, (PropertyChangedCallback)FontFamilyChangedShim));
		FontSizeProperty = DependencyProperty.Register("FontSize", typeof(double?), typeof(ValueFormatterGroup), new PropertyMetadata((object)(double?)null, (PropertyChangedCallback)FontSizeChangedShim));
		FontStretchProperty = DependencyProperty.Register("FontStretch", typeof(FontWeight?), typeof(ValueFormatterGroup), new PropertyMetadata((object)(FontWeight?)null, (PropertyChangedCallback)FontStretchChangedShim));
		FontStyleProperty = DependencyProperty.Register("FontStyle", typeof(FontWeight?), typeof(ValueFormatterGroup), new PropertyMetadata((object)(FontWeight?)null, (PropertyChangedCallback)FontStyleChangedShim));
		FontWeightProperty = DependencyProperty.Register("FontWeight", typeof(FontWeight?), typeof(ValueFormatterGroup), new PropertyMetadata((object)(FontWeight?)null, (PropertyChangedCallback)FontWeightChangedShim));
	}

	private static void SeparatorChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatterGroup valueFormatterGroup = (ValueFormatterGroup)(object)d;
		if (!valueFormatterGroup._privateBackingFieldForProperty_Separator_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatterGroup.IsFrozen)
			{
				valueFormatterGroup._privateBackingFieldForProperty_Separator_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(SeparatorProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_Separator_RevertingDependencyPropertyChange_SL = false;
				valueFormatterGroup.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatterGroup);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<string>(newValue))
			{
				valueFormatterGroup._privateBackingFieldForProperty_Separator_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(SeparatorProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_Separator_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Separator'.", newValue);
			}
			valueFormatterGroup.OnSubpropertyChanged();
		}
	}

	private static void DefaultFormatterChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatterGroup valueFormatterGroup = (ValueFormatterGroup)(object)d;
		if (!valueFormatterGroup._privateBackingFieldForProperty_DefaultFormatter_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatterGroup.IsFrozen)
			{
				valueFormatterGroup._privateBackingFieldForProperty_DefaultFormatter_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(DefaultFormatterProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_DefaultFormatter_RevertingDependencyPropertyChange_SL = false;
				valueFormatterGroup.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatterGroup);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<ValueFormatter>(newValue))
			{
				valueFormatterGroup._privateBackingFieldForProperty_DefaultFormatter_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(DefaultFormatterProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_DefaultFormatter_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'DefaultFormatter'.", newValue);
			}
			e.OldValue.SafeSubpropertyChanged(valueFormatterGroup.DefaultFormatterSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(valueFormatterGroup.DefaultFormatterSubpropertyChanged_SL, subscribe: true);
			valueFormatterGroup.OnSubpropertyChanged();
		}
	}

	private void DefaultFormatterSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void ValueFormattersChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatterGroup valueFormatterGroup = (ValueFormatterGroup)(object)d;
		if (!valueFormatterGroup._privateBackingFieldForProperty_ValueFormatters_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatterGroup.IsFrozen)
			{
				valueFormatterGroup._privateBackingFieldForProperty_ValueFormatters_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(ValueFormattersProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_ValueFormatters_RevertingDependencyPropertyChange_SL = false;
				valueFormatterGroup.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatterGroup);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<ValueFormatterCollection>(newValue))
			{
				valueFormatterGroup._privateBackingFieldForProperty_ValueFormatters_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(ValueFormattersProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_ValueFormatters_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'ValueFormatters'.", newValue);
			}
			e.OldValue.SafeSubpropertyChanged(valueFormatterGroup.ValueFormattersSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(valueFormatterGroup.ValueFormattersSubpropertyChanged_SL, subscribe: true);
			valueFormatterGroup.OnSubpropertyChanged();
		}
	}

	private void ValueFormattersSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void BackgroundChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatterGroup valueFormatterGroup = (ValueFormatterGroup)(object)d;
		if (!valueFormatterGroup._privateBackingFieldForProperty_Background_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatterGroup.IsFrozen)
			{
				valueFormatterGroup._privateBackingFieldForProperty_Background_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(BackgroundProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_Background_RevertingDependencyPropertyChange_SL = false;
				valueFormatterGroup.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatterGroup);
			}
			e.OldValue.SafeSubpropertyChanged(valueFormatterGroup.BackgroundSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(valueFormatterGroup.BackgroundSubpropertyChanged_SL, subscribe: true);
			valueFormatterGroup.OnSubpropertyChanged();
		}
	}

	private void BackgroundSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void ForegroundChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatterGroup valueFormatterGroup = (ValueFormatterGroup)(object)d;
		if (!valueFormatterGroup._privateBackingFieldForProperty_Foreground_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatterGroup.IsFrozen)
			{
				valueFormatterGroup._privateBackingFieldForProperty_Foreground_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(ForegroundProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_Foreground_RevertingDependencyPropertyChange_SL = false;
				valueFormatterGroup.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatterGroup);
			}
			e.OldValue.SafeSubpropertyChanged(valueFormatterGroup.ForegroundSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(valueFormatterGroup.ForegroundSubpropertyChanged_SL, subscribe: true);
			valueFormatterGroup.OnSubpropertyChanged();
		}
	}

	private void ForegroundSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void FontFamilyChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatterGroup valueFormatterGroup = (ValueFormatterGroup)(object)d;
		if (!valueFormatterGroup._privateBackingFieldForProperty_FontFamily_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatterGroup.IsFrozen)
			{
				valueFormatterGroup._privateBackingFieldForProperty_FontFamily_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(FontFamilyProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_FontFamily_RevertingDependencyPropertyChange_SL = false;
				valueFormatterGroup.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatterGroup);
			}
			valueFormatterGroup.OnSubpropertyChanged();
		}
	}

	private static void FontSizeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatterGroup valueFormatterGroup = (ValueFormatterGroup)(object)d;
		if (!valueFormatterGroup._privateBackingFieldForProperty_FontSize_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatterGroup.IsFrozen)
			{
				valueFormatterGroup._privateBackingFieldForProperty_FontSize_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(FontSizeProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_FontSize_RevertingDependencyPropertyChange_SL = false;
				valueFormatterGroup.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatterGroup);
			}
			valueFormatterGroup.OnSubpropertyChanged();
		}
	}

	private static void FontStretchChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatterGroup valueFormatterGroup = (ValueFormatterGroup)(object)d;
		if (!valueFormatterGroup._privateBackingFieldForProperty_FontStretch_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatterGroup.IsFrozen)
			{
				valueFormatterGroup._privateBackingFieldForProperty_FontStretch_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(FontStretchProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_FontStretch_RevertingDependencyPropertyChange_SL = false;
				valueFormatterGroup.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatterGroup);
			}
			valueFormatterGroup.OnSubpropertyChanged();
		}
	}

	private static void FontStyleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatterGroup valueFormatterGroup = (ValueFormatterGroup)(object)d;
		if (!valueFormatterGroup._privateBackingFieldForProperty_FontStyle_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatterGroup.IsFrozen)
			{
				valueFormatterGroup._privateBackingFieldForProperty_FontStyle_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(FontStyleProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_FontStyle_RevertingDependencyPropertyChange_SL = false;
				valueFormatterGroup.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatterGroup);
			}
			valueFormatterGroup.OnSubpropertyChanged();
		}
	}

	private static void FontWeightChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatterGroup valueFormatterGroup = (ValueFormatterGroup)(object)d;
		if (!valueFormatterGroup._privateBackingFieldForProperty_FontWeight_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatterGroup.IsFrozen)
			{
				valueFormatterGroup._privateBackingFieldForProperty_FontWeight_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatterGroup).SetValue(FontWeightProperty, e.OldValue);
				valueFormatterGroup._privateBackingFieldForProperty_FontWeight_RevertingDependencyPropertyChange_SL = false;
				valueFormatterGroup.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatterGroup);
			}
			valueFormatterGroup.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		DefaultFormatter.SafeFreeze();
		ValueFormatters.SafeFreeze();
		Background.SafeFreeze<Brush>();
		Foreground.SafeFreeze<Brush>();
	}

	public ValueFormatterGroup()
	{
	}

	public ValueFormatterGroup(string separator, ValueFormatter defaultFormatter)
	{
		Separator = separator;
		DefaultFormatter = defaultFormatter;
	}

	protected override UIElement VisualizeCore<TData>(TData value, ValuePresenterArgs args, UIElement existingVisual)
	{
		string formattedValue = FormatCore(value, args);
		return ValueFormatterHelper.Visualize(formattedValue, existingVisual, Background, Foreground ?? args.Foreground, FontFamily, FontSize, FontStretch, FontStyle, FontWeight);
	}

	public string Format<TData>(TData value, ValuePresenterArgs args)
	{
		args.GuardParam("args").NotNull();
		return FormatCore(value, args);
	}

	public override string ToString()
	{
		List<ValueFormatter> list = new List<ValueFormatter>(ValueFormatters);
		list.Add(DefaultFormatter);
		return "Group:" + string.Join(";", list);
	}

	private string FormatCore<TData>(TData value, ValuePresenterArgs args)
	{
		IEnumerable values = SplitValues(value);
		return JoinFormattedValues(values, args);
	}

	private static IEnumerable SplitValues<TData>(TData value)
	{
		IEnumerable enumerable = value as IEnumerable;
		if (enumerable == null && value is IRange range)
		{
			enumerable = new object[2]
			{
				range.GetMinimum(),
				range.GetMaximum()
			};
		}
		if (enumerable == null)
		{
			enumerable = new TData[1] { value };
		}
		return enumerable;
	}

	private string JoinFormattedValues(IEnumerable values, ValuePresenterArgs args)
	{
		ValueFormatterCollection valueFormatters = ValueFormatters;
		ValueFormatter defaultFormatter = DefaultFormatter;
		List<string> list = new List<string>();
		int num = 0;
		foreach (object value in values)
		{
			ValueFormatter valueFormatter = ((num < valueFormatters.Count) ? valueFormatters[num] : defaultFormatter);
			string item = valueFormatter.FormatInternal(value, args);
			list.Add(item);
			num++;
		}
		return string.Join(Separator, list);
	}
}
