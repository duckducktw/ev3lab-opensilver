using System;
using System.Windows;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal static class DependencyPropertyCallbacks
{
	[Flags]
	private enum NumericValueResult
	{
		Zero = 1,
		PositiveNormal = 5,
		NegativeNormal = 9,
		Undefined = 2,
		PositiveSpecial = 6,
		NegativeSpecial = 0xA,
		Normal = Zero,
		Special = Undefined,
		Positive = 4,
		Negative = 8
	}

	private interface INumericValueOperations
	{
		object Zero { get; }

		NumericValueResult TestValue(object value);
	}

	private sealed class NumericValueOperations<TData, TOperations> : INumericValueOperations where TOperations : struct, IOpComparison<TData>, IOpNumeric<TData>
	{
		private static readonly TOperations _ops = default;

		public object Zero => _ops.Zero;

		public NumericValueResult TestValue(object sourceValue)
		{
			TData val = sourceValue.AssertType<TData>(new string[0]);
			int num = _ops.Compare(val, _ops.Zero);
			if (!_ops.IsDefined(val))
			{
				return NumericValueResult.Undefined;
			}
			if (num == 0)
			{
				return NumericValueResult.Zero;
			}
			NumericValueResult numericValueResult = ((num > 0) ? NumericValueResult.Positive : NumericValueResult.Negative);
			NumericValueResult numericValueResult2 = ((!_ops.IsInfinite(val)) ? NumericValueResult.Zero : NumericValueResult.Undefined);
			return numericValueResult | numericValueResult2;
		}
	}

	private static readonly LazyMap<Type, INumericValueOperations> _opsCache = new LazyMap<Type, INumericValueOperations>(GetNumericValueOperations);

	private static readonly IGenericMaker<Func<INumericValueOperations>> _numericValueOperationsMaker = GenericMemberUtility.CreateTypeMaker<INumericValueOperations>(new Type[1] { typeof(NumericValueOperations<, >) }).DisableCaching();

	public static bool IsValidEnum<T>(object value) where T : struct
	{
		Enum value2 = value.AssertType<Enum>(new string[0]);
		return value2.IsDefined();
	}

	public static bool IsNotNull<T>(object value) where T : class
	{
		return !object.ReferenceEquals(value, null);
	}

	public static bool IsNotEmptyRange<TData>(object value)
	{
		return !value.AssertType<Range<TData>>(new string[0]).IsEmpty;
	}

	public static bool IsNotEmptyOrInfiniteRange<TData>(object value)
	{
		Range<TData> range = value.AssertType<Range<TData>>(new string[0]);
		return !range.IsEmpty && !range.IsInfinite;
	}

	public static bool IsNotSpecialValue<T>(object value)
	{
		INumericValueOperations numericValueOperations = _opsCache[typeof(T)];
		NumericValueResult numericValueResult = numericValueOperations.TestValue(value);
		return !numericValueResult.HasFlag(NumericValueResult.Undefined);
	}

	public static bool IsNotNegative<T>(object value)
	{
		INumericValueOperations numericValueOperations = _opsCache[typeof(T)];
		NumericValueResult numericValueResult = numericValueOperations.TestValue(value);
		return numericValueResult == NumericValueResult.Zero || numericValueResult.HasFlag(NumericValueResult.Positive);
	}

	public static bool IsNotNegativeOrSpecialValue<T>(object value)
	{
		INumericValueOperations numericValueOperations = _opsCache[typeof(T)];
		NumericValueResult numericValueResult = numericValueOperations.TestValue(value);
		return numericValueResult == NumericValueResult.Zero || numericValueResult == NumericValueResult.PositiveNormal;
	}

	public static bool IsGreaterThanZeroAndNotSpecialValue<T>(object value)
	{
		INumericValueOperations numericValueOperations = _opsCache[typeof(T)];
		NumericValueResult numericValueResult = numericValueOperations.TestValue(value);
		return numericValueResult == NumericValueResult.PositiveNormal;
	}

	public static object CoerceNonNegative<T>(DependencyObject element, object value)
	{
		element.GuardParam<DependencyObject>("element").NotNull();
		INumericValueOperations numericValueOperations = _opsCache[typeof(T)];
		NumericValueResult numericValueResult = numericValueOperations.TestValue(value);
		return numericValueResult.HasFlag(NumericValueResult.Negative) ? numericValueOperations.Zero : value;
	}

	private static INumericValueOperations GetNumericValueOperations(Type type)
	{
		Func<INumericValueOperations> func = _numericValueOperationsMaker.Make(type);
		return func();
	}
}
