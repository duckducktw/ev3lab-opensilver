using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public class NumericTextBox<TData> : NumericTextBase<TData, TData>
{
	private static readonly INumericTextBoxOperations<TData> _ops;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty AllowUndefinedValuesProperty;

	[Category("Behavior")]
	public bool AllowUndefinedValues
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(AllowUndefinedValuesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AllowUndefinedValuesProperty, (object)value);
		}
	}

	protected override TData ClipCoercedValue(TData coercedValue)
	{
		return (AllowUndefinedValues && !_ops.IsDefined(coercedValue)) ? coercedValue : base.ClipCoercedValue(coercedValue);
	}

	protected override string FormatValue(TData value)
	{
		return _ops.ToString(value, "G", CultureInfo.CurrentCulture);
	}

	protected override TData ParseFormattedValue(string input)
	{
		return _ops.ParseFormattedValue(input);
	}

	private static INumericTextBoxOperations<TData> GetOperations()
	{
		IGenericMaker<Func<INumericTextBoxOperations<TData>>> genericMaker = GenericMemberUtility.CreateTypeMaker<INumericTextBoxOperations<TData>>(new Type[1] { typeof(NumericTextBoxOperations<, >) });
		Func<INumericTextBoxOperations<TData>> func = genericMaker.Make(typeof(TData));
		func.GuardValue("TData").Satisfies(func != null, "Data type {0} does not support required numeric operations for {1}.", typeof(TData), typeof(NumericTextBox<TData>).Name);
		return func();
	}

	private void OnAllowUndefinedValuesChanged()
	{
		if (!_ops.IsDefined(Value))
		{
			InvalidateCoercedValue();
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static NumericTextBox()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		_ops = GetOperations();
		AllowUndefinedValuesProperty = DependencyProperty.Register("AllowUndefinedValues", typeof(bool), typeof(NumericTextBox<TData>), new PropertyMetadata((object)true, (PropertyChangedCallback)AllowUndefinedValuesChangedShim));
	}

	private static void AllowUndefinedValuesChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		NumericTextBox<TData> numericTextBox = (NumericTextBox<TData>)(object)d;
		numericTextBox.OnAllowUndefinedValuesChanged();
	}
}
