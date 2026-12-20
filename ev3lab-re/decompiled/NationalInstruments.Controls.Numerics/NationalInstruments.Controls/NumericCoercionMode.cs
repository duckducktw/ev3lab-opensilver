using System;
using System.ComponentModel;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<NumericCoercionMode>))]
public abstract class NumericCoercionMode : EnumObject
{
	private sealed class NoneCoercionMode : NumericCoercionMode
	{
		public static readonly NumericCoercionMode Instance = new NoneCoercionMode();

		public override string Name => "None";

		private NoneCoercionMode()
		{
		}

		protected override TValue CoerceValueCore<TValue, TOffset>(INumericControl<TValue, TOffset> context, TValue value)
		{
			return value;
		}
	}

	private abstract class ToIntervalCoercionMode : NumericCoercionMode
	{
		private static readonly IGenericMaker<Func<object>> _numericCoercionModeOperationsMaker = GenericMemberUtility.CreateTypeMaker<object>(new Type[1] { typeof(NumericCoercionModeOperations<, , >) });

		protected sealed override TValue CoerceValueCore<TValue, TOffset>(INumericControl<TValue, TOffset> context, TValue value)
		{
			Log.Verbose(LogCategory, "Coercing {0} value '{1}' using {2} context '{3}'.", typeof(TValue), value, typeof(INumericControl<TValue, TOffset>), context);
			Log.Verbose(LogCategory, "Retrieving numeric operations for data type {0}.", typeof(TValue));
			INumericCoercionModeOperations<TValue, TOffset> numericCoercionModeOperations = GetNumericCoercionModeOperations<TValue, TOffset>();
			Log.Verbose(LogCategory, "Retrieving interval base using {0} context value '{1}'.", typeof(INumericControl<TValue, TOffset>), context);
			TValue intervalBase = GetIntervalBase(numericCoercionModeOperations, context);
			intervalBase.GuardValue("intervalBase").Satisfies(numericCoercionModeOperations.IsValidBasis(intervalBase), "{0} value '{1}' is not a valid interval base value.", typeof(TOffset), intervalBase);
			TValue val = numericCoercionModeOperations.CoerceValueToInterval(context, value, intervalBase);
			Log.Info(LogCategory, "Coerced {0} value '{1}' to '{1}'.", typeof(TValue), value, val);
			return val;
		}

		protected abstract TValue GetIntervalBase<TValue, TOffset>(INumericCoercionModeOperations<TValue, TOffset> ops, INumericControl<TValue, TOffset> context);

		private static INumericCoercionModeOperations<TValue, TOffset> GetNumericCoercionModeOperations<TValue, TOffset>()
		{
			Func<object> func = _numericCoercionModeOperationsMaker.Make(typeof(TValue), typeof(TOffset));
			func.GuardValue("TValue").Satisfies(func != null, "Data type {0} does not support required numeric operations for interval coercion.", typeof(TValue));
			object value = func();
			return value.AssertTypeOrNull<INumericCoercionModeOperations<TValue, TOffset>>(new string[0]);
		}
	}

	private sealed class ToIntervalFromMinimumCoercionMode : ToIntervalCoercionMode
	{
		public static readonly NumericCoercionMode Instance = new ToIntervalFromMinimumCoercionMode();

		public override string Name => "ToIntervalFromMinimum";

		private ToIntervalFromMinimumCoercionMode()
		{
		}

		protected override TValue GetIntervalBase<TValue, TOffset>(INumericCoercionModeOperations<TValue, TOffset> ops, INumericControl<TValue, TOffset> context)
		{
			TValue val = context.ActualRange.Minimum;
			if (ops.IsValidBasis(val))
			{
				Log.Info(LogCategory, "Using context range minimum value '{0}' for interval base.", val);
			}
			else
			{
				Log.Info(LogCategory, "Cannot use range minimum value '{0}' as interval base; reverting to fallback value '{1}'.", val, ops.DefaultBasis);
				val = ops.DefaultBasis;
			}
			return val;
		}
	}

	private sealed class ToIntervalFromBaseCoercionMode : ToIntervalCoercionMode
	{
		private readonly object _intervalBase;

		private readonly SingleItemCache<Type, object> _intervalBaseCache;

		public override string Name => "ToIntervalFromBase";

		public ToIntervalFromBaseCoercionMode(object intervalBase)
		{
			_intervalBase = intervalBase;
			_intervalBaseCache = new SingleItemCache<Type, object>(GetConvertedIntervalBase);
		}

		public override string ToString()
		{
			return Name + ": " + _intervalBase;
		}

		protected override int CompareParameters(EnumObject other)
		{
			return string.CompareOrdinal(ToString(), other.ToString());
		}

		protected override TValue GetIntervalBase<TValue, TOffset>(INumericCoercionModeOperations<TValue, TOffset> ops, INumericControl<TValue, TOffset> context)
		{
			return _intervalBaseCache.GetItem(typeof(TValue)).AssertType<TValue>(new string[0]);
		}

		private object GetConvertedIntervalBase(Type type)
		{
			Type type2 = ConversionUtility.GetType(_intervalBase);
			Log.Verbose(LogCategory, "Converting {0} interval base value '{1}' to type {2}.", type2, _intervalBase, type);
			object obj = ConversionUtility.ConvertToType(_intervalBase, type);
			Log.Info(LogCategory, "Successfully converted {0} interval base value '{1}' to {2} value '{3}'.", type2, _intervalBase, type, obj);
			return obj;
		}
	}

	private static readonly IGenericMaker<Func<object>> _numericControlOperationsMaker = GenericMemberUtility.CreateTypeMaker<object>(new Type[1] { typeof(NumericControlOperations<, , >) });

	public static NumericCoercionMode None => NoneCoercionMode.Instance;

	public static NumericCoercionMode ToIntervalFromMinimum => ToIntervalFromMinimumCoercionMode.Instance;

	public sealed override Type UnderlyingType => typeof(NumericCoercionMode);

	private string LogCategory => typeof(NumericCoercionMode).Name + " " + Name;

	public static NumericCoercionMode CreateToIntervalFromBaseMode(object intervalBase)
	{
		intervalBase.GuardParam("intervalBase").NotNull();
		return new ToIntervalFromBaseCoercionMode(intervalBase);
	}

	public TValue CoerceValue<TValue, TOffset>(INumericControl<TValue, TOffset> context, TValue value)
	{
		context.GuardParam("context").NotNull();
		return CoerceValueCore(context, value);
	}

	protected abstract TValue CoerceValueCore<TValue, TOffset>(INumericControl<TValue, TOffset> context, TValue value);

	public TValue GetMultipleIncrementValue<TValue, TOffset>(INumericControl<TValue, TOffset> context, TValue value, int multiple)
	{
		context.GuardParam("context").NotNull();
		return GetMultipleIncrementValueCore(context, value, multiple);
	}

	protected virtual TValue GetMultipleIncrementValueCore<TValue, TOffset>(INumericControl<TValue, TOffset> context, TValue value, int multiple)
	{
		Func<object> func = _numericControlOperationsMaker.Make(typeof(TValue), typeof(TOffset));
		INumericControlOperations<TValue, TOffset> numericControlOperations = func().AssertType<INumericControlOperations<TValue, TOffset>>(new string[0]);
		TOffset interval = context.Interval;
		TValue value2 = numericControlOperations.MultipleIncrement(value, interval, multiple);
		return CoerceValueCore(context, value2);
	}
}
