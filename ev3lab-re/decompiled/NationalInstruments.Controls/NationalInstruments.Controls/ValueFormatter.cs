using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(ValueFormatterConverter))]
public abstract class ValueFormatter : ValuePresenter, IValueFormatter
{
	public static readonly DependencyProperty BackgroundProperty;

	public static readonly DependencyProperty ForegroundProperty;

	public static readonly DependencyProperty FontFamilyProperty;

	public static readonly DependencyProperty FontSizeProperty;

	public static readonly DependencyProperty FontStretchProperty;

	public static readonly DependencyProperty FontStyleProperty;

	public static readonly DependencyProperty FontWeightProperty;

	private bool _privateBackingFieldForProperty_Background_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Foreground_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_FontFamily_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_FontSize_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_FontStretch_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_FontStyle_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_FontWeight_RevertingDependencyPropertyChange_SL;

	private static readonly IGenericMaker<Func<ValueFormatter, object, ValuePresenterArgs, string>> _formatInternalMaker;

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
	static ValueFormatter()
	{
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Expected Obj, but got Unknown
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Expected Obj, but got Unknown
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Expected Obj, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011f: Expected Obj, but got Unknown
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Expected Obj, but got Unknown
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Expected Obj, but got Unknown
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Expected Obj, but got Unknown
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a3: Expected Obj, but got Unknown
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected Obj, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected Obj, but got Unknown
		//IL_021a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0224: Expected Obj, but got Unknown
		//IL_021f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Expected Obj, but got Unknown
		_formatInternalMaker = GenericMemberUtility.CreateMethodMaker<ValueFormatter, object, ValuePresenterArgs, string>(new Expression<Func<string>>[1]
		{
			() => FormatInternal<object>(null, null, null)
		});
		BackgroundProperty = DependencyProperty.Register("Background", typeof(Brush), typeof(ValueFormatter), new PropertyMetadata((object)null, (PropertyChangedCallback)BackgroundChangedShim));
		ForegroundProperty = DependencyProperty.Register("Foreground", typeof(Brush), typeof(ValueFormatter), new PropertyMetadata((object)null, (PropertyChangedCallback)ForegroundChangedShim));
		FontFamilyProperty = DependencyProperty.Register("FontFamily", typeof(FontFamily), typeof(ValueFormatter), new PropertyMetadata((object)null, (PropertyChangedCallback)FontFamilyChangedShim));
		FontSizeProperty = DependencyProperty.Register("FontSize", typeof(double?), typeof(ValueFormatter), new PropertyMetadata((object)(double?)null, (PropertyChangedCallback)FontSizeChangedShim));
		FontStretchProperty = DependencyProperty.Register("FontStretch", typeof(FontWeight?), typeof(ValueFormatter), new PropertyMetadata((object)(FontWeight?)null, (PropertyChangedCallback)FontStretchChangedShim));
		FontStyleProperty = DependencyProperty.Register("FontStyle", typeof(FontWeight?), typeof(ValueFormatter), new PropertyMetadata((object)(FontWeight?)null, (PropertyChangedCallback)FontStyleChangedShim));
		FontWeightProperty = DependencyProperty.Register("FontWeight", typeof(FontWeight?), typeof(ValueFormatter), new PropertyMetadata((object)(FontWeight?)null, (PropertyChangedCallback)FontWeightChangedShim));
	}

	private static void BackgroundChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatter valueFormatter = (ValueFormatter)(object)d;
		if (!valueFormatter._privateBackingFieldForProperty_Background_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatter.IsFrozen)
			{
				valueFormatter._privateBackingFieldForProperty_Background_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatter).SetValue(BackgroundProperty, e.OldValue);
				valueFormatter._privateBackingFieldForProperty_Background_RevertingDependencyPropertyChange_SL = false;
				valueFormatter.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatter);
			}
			e.OldValue.SafeSubpropertyChanged(valueFormatter.BackgroundSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(valueFormatter.BackgroundSubpropertyChanged_SL, subscribe: true);
			valueFormatter.OnSubpropertyChanged();
		}
	}

	private void BackgroundSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void ForegroundChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatter valueFormatter = (ValueFormatter)(object)d;
		if (!valueFormatter._privateBackingFieldForProperty_Foreground_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatter.IsFrozen)
			{
				valueFormatter._privateBackingFieldForProperty_Foreground_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatter).SetValue(ForegroundProperty, e.OldValue);
				valueFormatter._privateBackingFieldForProperty_Foreground_RevertingDependencyPropertyChange_SL = false;
				valueFormatter.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatter);
			}
			e.OldValue.SafeSubpropertyChanged(valueFormatter.ForegroundSubpropertyChanged_SL, subscribe: false);
			e.NewValue.SafeSubpropertyChanged(valueFormatter.ForegroundSubpropertyChanged_SL, subscribe: true);
			valueFormatter.OnSubpropertyChanged();
		}
	}

	private void ForegroundSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnSubpropertyChanged();
	}

	private static void FontFamilyChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatter valueFormatter = (ValueFormatter)(object)d;
		if (!valueFormatter._privateBackingFieldForProperty_FontFamily_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatter.IsFrozen)
			{
				valueFormatter._privateBackingFieldForProperty_FontFamily_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatter).SetValue(FontFamilyProperty, e.OldValue);
				valueFormatter._privateBackingFieldForProperty_FontFamily_RevertingDependencyPropertyChange_SL = false;
				valueFormatter.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatter);
			}
			valueFormatter.OnSubpropertyChanged();
		}
	}

	private static void FontSizeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatter valueFormatter = (ValueFormatter)(object)d;
		if (!valueFormatter._privateBackingFieldForProperty_FontSize_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatter.IsFrozen)
			{
				valueFormatter._privateBackingFieldForProperty_FontSize_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatter).SetValue(FontSizeProperty, e.OldValue);
				valueFormatter._privateBackingFieldForProperty_FontSize_RevertingDependencyPropertyChange_SL = false;
				valueFormatter.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatter);
			}
			valueFormatter.OnSubpropertyChanged();
		}
	}

	private static void FontStretchChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatter valueFormatter = (ValueFormatter)(object)d;
		if (!valueFormatter._privateBackingFieldForProperty_FontStretch_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatter.IsFrozen)
			{
				valueFormatter._privateBackingFieldForProperty_FontStretch_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatter).SetValue(FontStretchProperty, e.OldValue);
				valueFormatter._privateBackingFieldForProperty_FontStretch_RevertingDependencyPropertyChange_SL = false;
				valueFormatter.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatter);
			}
			valueFormatter.OnSubpropertyChanged();
		}
	}

	private static void FontStyleChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatter valueFormatter = (ValueFormatter)(object)d;
		if (!valueFormatter._privateBackingFieldForProperty_FontStyle_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatter.IsFrozen)
			{
				valueFormatter._privateBackingFieldForProperty_FontStyle_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatter).SetValue(FontStyleProperty, e.OldValue);
				valueFormatter._privateBackingFieldForProperty_FontStyle_RevertingDependencyPropertyChange_SL = false;
				valueFormatter.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatter);
			}
			valueFormatter.OnSubpropertyChanged();
		}
	}

	private static void FontWeightChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ValueFormatter valueFormatter = (ValueFormatter)(object)d;
		if (!valueFormatter._privateBackingFieldForProperty_FontWeight_RevertingDependencyPropertyChange_SL)
		{
			if (valueFormatter.IsFrozen)
			{
				valueFormatter._privateBackingFieldForProperty_FontWeight_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)valueFormatter).SetValue(FontWeightProperty, e.OldValue);
				valueFormatter._privateBackingFieldForProperty_FontWeight_RevertingDependencyPropertyChange_SL = false;
				valueFormatter.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", valueFormatter);
			}
			valueFormatter.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
		Background.SafeFreeze<Brush>();
		Foreground.SafeFreeze<Brush>();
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

	protected abstract string FormatCore<TData>(TData value, ValuePresenterArgs args);

	public abstract TData Parse<TData>(string value, ValuePresenterArgs args);

	public abstract bool TryParse<TData>(string value, ValuePresenterArgs args, out TData parsedValue);

	internal string FormatInternal(object value, ValuePresenterArgs args)
	{
		Func<ValueFormatter, object, ValuePresenterArgs, string> func = _formatInternalMaker.Make(ConversionUtility.GetType(value));
		return func(this, value, args);
	}

	private static string FormatInternal<TData>(ValueFormatter formatter, TData value, ValuePresenterArgs args)
	{
		return formatter.FormatCore(value, args);
	}
}
