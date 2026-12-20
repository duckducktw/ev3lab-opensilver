using System;
using System.Collections.Generic;
using System.ComponentModel;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<NumericPointerCoercionMode>))]
public abstract class NumericPointerCoercionMode : EnumObject
{
	private sealed class NumericCoercionModeProxy : NumericPointerCoercionMode, IProxy<NumericCoercionMode>
	{
		private readonly NumericCoercionMode _mode;

		public override string Name => _mode.Name;

		bool IProxy<NumericCoercionMode>.CanUpdate => false;

		NumericCoercionMode IProxy<NumericCoercionMode>.Value => _mode;

		public NumericCoercionModeProxy(NumericCoercionMode mode)
		{
			_mode = mode;
		}

		public override string ToString()
		{
			return _mode.ToString();
		}

		protected override int CompareParameters(EnumObject other)
		{
			NumericCoercionModeProxy numericCoercionModeProxy = other.AssertType<NumericCoercionModeProxy>(new string[0]);
			return _mode.CompareTo(numericCoercionModeProxy._mode);
		}

		protected sealed override TValue CoerceValueCore<TValue, TOffset>(INumericPointerControl<TValue, TOffset> context, TValue value)
		{
			return _mode.CoerceValue(context, value);
		}

		void IProxy<NumericCoercionMode>.Update(NumericCoercionMode value)
		{
			throw ExceptionBuilderBase.NotSupported();
		}
	}

	private sealed class ToDivisionsImpl : NumericPointerCoercionMode
	{
		public static readonly ToDivisionsImpl Instance = new ToDivisionsImpl();

		public override string Name => "ToDivisions";

		private ToDivisionsImpl()
		{
		}

		protected override TValue CoerceValueCore<TValue, TOffset>(INumericPointerControl<TValue, TOffset> context, TValue value)
		{
			Func<object> func = _numericControlOperationsMaker.Make(typeof(TValue), typeof(TOffset));
			INumericControlOperations<TValue, TOffset> numericControlOperations = func().AssertType<INumericControlOperations<TValue, TOffset>>(new string[0]);
			IList<TValue> divisions = context.Scale.GetDivisions<TValue>(context);
			divisions.GuardValue("divisions").Satisfies(divisions.Count >= 2, "There must be at least two divisions on scale", new object[0]);
			if (numericControlOperations.Compare(value, divisions[0]) <= 0)
			{
				return divisions[0];
			}
			if (numericControlOperations.Compare(divisions[divisions.Count - 1], value) <= 0)
			{
				return divisions[divisions.Count - 1];
			}
			bool flag = false;
			int num = 0;
			while (!flag)
			{
				if (numericControlOperations.Compare(divisions[num], value) <= 0 && numericControlOperations.Compare(divisions[num + 1], value) >= 0)
				{
					flag = true;
				}
				num++;
			}
			num--;
			TOffset left = numericControlOperations.Difference(value, divisions[num]);
			TOffset right = numericControlOperations.Difference(divisions[num + 1], value);
			if (numericControlOperations.Compare(left, right) <= 0)
			{
				return divisions[num];
			}
			return divisions[num + 1];
		}
	}

	private static readonly NumericPointerCoercionMode _noneMode = new NumericCoercionModeProxy(NumericCoercionMode.None);

	private static readonly NumericPointerCoercionMode _toIntervalFromMinimumMode = new NumericCoercionModeProxy(NumericCoercionMode.ToIntervalFromMinimum);

	private static readonly IGenericMaker<Func<object>> _numericControlOperationsMaker = GenericMemberUtility.CreateTypeMaker<object>(new Type[1] { typeof(NumericControlOperations<, , >) });

	public static NumericPointerCoercionMode None => _noneMode;

	public static NumericPointerCoercionMode ToIntervalFromMinimum => _toIntervalFromMinimumMode;

	public static NumericPointerCoercionMode ToDivisions => ToDivisionsImpl.Instance;

	public sealed override Type UnderlyingType => typeof(NumericPointerCoercionMode);

	public static NumericPointerCoercionMode CreateToIntervalFromBaseMode(object intervalBase)
	{
		NumericCoercionMode mode = NumericCoercionMode.CreateToIntervalFromBaseMode(intervalBase);
		return new NumericCoercionModeProxy(mode);
	}

	public static NumericPointerCoercionMode FromNumericCoercionMode(NumericCoercionMode mode)
	{
		if (mode == null || mode == NumericCoercionMode.None)
		{
			return None;
		}
		if (mode == NumericCoercionMode.ToIntervalFromMinimum)
		{
			return ToIntervalFromMinimum;
		}
		return new NumericCoercionModeProxy(mode);
	}

	public static implicit operator NumericPointerCoercionMode(NumericCoercionMode mode)
	{
		return FromNumericCoercionMode(mode);
	}

	public TValue CoerceValue<TValue, TOffset>(INumericPointerControl<TValue, TOffset> context, TValue value)
	{
		context.GuardParam("context").NotNull();
		return CoerceValueCore(context, value);
	}

	protected abstract TValue CoerceValueCore<TValue, TOffset>(INumericPointerControl<TValue, TOffset> context, TValue value);

	public TValue GetMultipleIncrementValue<TValue, TOffset>(INumericPointerControl<TValue, TOffset> context, TValue value, int multiple)
	{
		context.GuardParam("context").NotNull();
		return GetMultipleIncrementValueCore(context, value, multiple);
	}

	protected virtual TValue GetMultipleIncrementValueCore<TValue, TOffset>(INumericPointerControl<TValue, TOffset> context, TValue value, int multiple)
	{
		TValue multipleIncrementValue = NumericCoercionMode.None.GetMultipleIncrementValue(context, value, multiple);
		return CoerceValueCore(context, multipleIncrementValue);
	}
}
