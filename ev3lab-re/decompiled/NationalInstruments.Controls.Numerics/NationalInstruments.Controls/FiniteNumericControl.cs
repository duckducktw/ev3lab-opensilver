using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

public abstract class FiniteNumericControl<TValue, TOffset> : NumericControl<TValue, TOffset>, IRangedNumeric<TValue>
{
	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty RangeProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty MinimumProperty;

	[SuppressMessage("Microsoft.Design", "CA1000:DoNotDeclareStaticMembersOnGenericTypes", Justification = "Part of standard property implementation.")]
	public static readonly DependencyProperty MaximumProperty;

	private NumericRangeHelper<TValue> _privateBackingFieldForProperty_MinMaxHelper;

	private bool _privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Minimum_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_Maximum_RevertingDependencyPropertyChange_SL;

	private static readonly Range<TValue> _defaultRange;

	[Category("Behavior")]
	public Range<TValue> Range
	{
		get
		{
			return (Range<TValue>)((DependencyObject)this).GetValue(RangeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RangeProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Security", "CA2119:SealMethodsThatSatisfyPrivateInterfaces", Justification = "Required to add Silverlight type converters to generic fields")]
	[Category("Behavior")]
	public virtual TValue Minimum
	{
		get
		{
			return (TValue)((DependencyObject)this).GetValue(MinimumProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MinimumProperty, (object)value);
		}
	}

	[Category("Behavior")]
	[SuppressMessage("Microsoft.Security", "CA2119:SealMethodsThatSatisfyPrivateInterfaces", Justification = "Required to add Silverlight type converters to generic fields")]
	public virtual TValue Maximum
	{
		get
		{
			return (TValue)((DependencyObject)this).GetValue(MaximumProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MaximumProperty, (object)value);
		}
	}

	private NumericRangeHelper<TValue> MinMaxHelper
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_MinMaxHelper, null))
			{
				MinMaxHelper = new NumericRangeHelper<TValue>(this);
			}
			return _privateBackingFieldForProperty_MinMaxHelper;
		}
		set
		{
			if (!EqualityComparer<NumericRangeHelper<TValue>>.Default.Equals(_privateBackingFieldForProperty_MinMaxHelper, value))
			{
				_privateBackingFieldForProperty_MinMaxHelper = value;
			}
		}
	}

	protected sealed override Range<TValue> ActualRange => Range;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static FiniteNumericControl()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Expected Obj, but got Unknown
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Expected Obj, but got Unknown
		_defaultRange = GenerateDefaultRange();
		RangeProperty = DependencyProperty.Register("Range", typeof(Range<TValue>), typeof(FiniteNumericControl<TValue, TOffset>), new PropertyMetadata((object)_defaultRange, (PropertyChangedCallback)RangeChangedShim));
		MinimumProperty = DependencyProperty.Register("Minimum", typeof(TValue), typeof(FiniteNumericControl<TValue, TOffset>), new PropertyMetadata((object)_defaultRange.Minimum, (PropertyChangedCallback)MinimumChangedShim));
		MaximumProperty = DependencyProperty.Register("Maximum", typeof(TValue), typeof(FiniteNumericControl<TValue, TOffset>), new PropertyMetadata((object)_defaultRange.Maximum, (PropertyChangedCallback)MaximumChangedShim));
	}

	protected virtual void OnRangeChanged(Range<TValue> oldValue, Range<TValue> newValue)
	{
		OnRangeChanged();
	}

	private static void RangeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FiniteNumericControl<TValue, TOffset> finiteNumericControl = (FiniteNumericControl<TValue, TOffset>)(object)d;
		if (!finiteNumericControl._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsNotEmptyOrInfiniteRange<TValue>(newValue))
			{
				finiteNumericControl._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)finiteNumericControl).SetValue(RangeProperty, e.OldValue);
				finiteNumericControl._privateBackingFieldForProperty_Range_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Range'.", newValue);
			}
			finiteNumericControl.OnRangeChanged((Range<TValue>)e.OldValue, (Range<TValue>)e.NewValue);
		}
	}

	private static void MinimumChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FiniteNumericControl<TValue, TOffset> finiteNumericControl = (FiniteNumericControl<TValue, TOffset>)(object)d;
		if (!finiteNumericControl._privateBackingFieldForProperty_Minimum_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!MinimumValidate(newValue))
			{
				finiteNumericControl._privateBackingFieldForProperty_Minimum_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)finiteNumericControl).SetValue(MinimumProperty, e.OldValue);
				finiteNumericControl._privateBackingFieldForProperty_Minimum_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Minimum'.", newValue);
			}
			finiteNumericControl.OnMinimumChanged();
		}
	}

	private static void MaximumChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		FiniteNumericControl<TValue, TOffset> finiteNumericControl = (FiniteNumericControl<TValue, TOffset>)(object)d;
		if (!finiteNumericControl._privateBackingFieldForProperty_Maximum_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!MaximumValidate(newValue))
			{
				finiteNumericControl._privateBackingFieldForProperty_Maximum_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)finiteNumericControl).SetValue(MaximumProperty, e.OldValue);
				finiteNumericControl._privateBackingFieldForProperty_Maximum_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'Maximum'.", newValue);
			}
			finiteNumericControl.OnMaximumChanged();
		}
	}

	private static Range<TValue> GenerateDefaultRange()
	{
		IDataTypeDescriptor<TValue> descriptor = Default<TValue>.Descriptor;
		IOpBounded<TValue> opBounded = descriptor.AssertType<IOpBounded<TValue>>(new string[0]);
		return new Range<TValue>(opBounded.MinValue, opBounded.MaxValue);
	}

	private void OnRangeChanged()
	{
		InvalidateCoercedValue();
		MinMaxHelper.OnRangeChanged();
	}

	private void OnMinimumChanged()
	{
		MinMaxHelper.OnMinOrMaxChanged();
	}

	private void OnMaximumChanged()
	{
		MinMaxHelper.OnMinOrMaxChanged();
	}

	private static bool MinimumValidate(object value)
	{
		return NumericRangeHelper<TValue>.ValidateMinimumOrMaximum(value, allowInfinity: false);
	}

	private static bool MaximumValidate(object value)
	{
		return NumericRangeHelper<TValue>.ValidateMinimumOrMaximum(value, allowInfinity: false);
	}
}
