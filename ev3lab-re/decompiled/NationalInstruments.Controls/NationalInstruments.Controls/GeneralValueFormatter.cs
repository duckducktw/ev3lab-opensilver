using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class GeneralValueFormatter : ValueFormatter
{
	public static readonly DependencyProperty FormatProperty;

	private bool _privateBackingFieldForProperty_Format_RevertingDependencyPropertyChange_SL;

	public new string Format
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(FormatProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FormatProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static GeneralValueFormatter()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		FormatProperty = DependencyProperty.Register("Format", typeof(string), typeof(GeneralValueFormatter), new PropertyMetadata((object)string.Empty, (PropertyChangedCallback)FormatChangedShim));
	}

	private static void FormatChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		GeneralValueFormatter generalValueFormatter = (GeneralValueFormatter)(object)d;
		if (!generalValueFormatter._privateBackingFieldForProperty_Format_RevertingDependencyPropertyChange_SL)
		{
			if (generalValueFormatter.IsFrozen)
			{
				generalValueFormatter._privateBackingFieldForProperty_Format_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)generalValueFormatter).SetValue(FormatProperty, e.OldValue);
				generalValueFormatter._privateBackingFieldForProperty_Format_RevertingDependencyPropertyChange_SL = false;
				generalValueFormatter.GuardValue("this").Satisfies(false, "Cannot set a property on object '{0}' because it is in a read-only state.", generalValueFormatter);
			}
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotNull<string>(newValue))
			{
				generalValueFormatter._privateBackingFieldForProperty_Format_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)generalValueFormatter).SetValue(FormatProperty, e.OldValue);
				generalValueFormatter._privateBackingFieldForProperty_Format_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Format'.", newValue);
			}
			generalValueFormatter.OnSubpropertyChanged();
		}
	}

	protected override void FreezeProperties()
	{
		base.FreezeProperties();
	}

	public GeneralValueFormatter()
	{
	}

	public GeneralValueFormatter(string format)
	{
		Format = format ?? string.Empty;
	}

	protected override string FormatCore<TData>(TData value, ValuePresenterArgs args)
	{
		IOpFormat<TData> formatter = Default<TData>.Formatter;
		if (formatter != null)
		{
			return formatter.ToString(value, Format, args.Culture);
		}
		if (value == null)
		{
			return string.Empty;
		}
		if (value is IFormattable formattable)
		{
			return formattable.ToString(Format, args.Culture);
		}
		return value.ToString();
	}

	public override TData Parse<TData>(string value, ValuePresenterArgs args)
	{
		args.GuardParam("args").NotNull();
		IOpFormat<TData> formatter = Default<TData>.Formatter;
		typeof(TData).GuardValue("TData").Satisfies(formatter != null, "Cannot parse TData: could not find IOpFormat for TData", new object[0]);
		return formatter.Parse(value, null, args.Culture);
	}

	public override bool TryParse<TData>(string value, ValuePresenterArgs args, out TData parsedValue)
	{
		args.GuardParam("args").NotNull();
		IOpFormat<TData> formatter = Default<TData>.Formatter;
		bool result;
		if (formatter == null)
		{
			result = false;
			parsedValue = default;
		}
		else
		{
			result = formatter.TryParse(value, null, args.Culture, out parsedValue);
		}
		return result;
	}

	public override string ToString()
	{
		return "General:" + Format;
	}
}
