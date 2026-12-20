using System;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data.Primitives;

public abstract class PowerOffsetUnitConverter
{
	private abstract class PowerOffsetUnitConverterBase<TData, THelper, TOperations> : PowerOffsetUnitConverter, IUnitConverter<TData> where TOperations : struct, IOpComparison<TData>, IOpNumeric<TData>, IOpComparison<THelper>, IOpNumeric<THelper>, IOpConversion<double, THelper>, IOpAddition<TData, THelper>, IOpSubtraction<TData, THelper>
	{
		protected static readonly TOperations Ops = default;

		private static readonly TData DataZero = ((IOpNumeric<TData>)Ops).Zero;

		private static readonly THelper HelperZero = ((IOpNumeric<THelper>)Ops).Zero;

		public PowerOffsetUnitConverterBase(Unit from, Unit to, RationalInt32 power, RationalInt32 offset)
			: base(typeof(TData), from, to, power, offset)
		{
		}

		public bool TryConvert(TData value, out TData result)
		{
			RationalInt32 power = Power;
			bool flag = TryApplyPower(value, power, out var result2);
			ConversionResult conversionResult = Ops.TryConvert((double)Offset, out var result3);
			flag &= IsValidConversionResult(conversionResult);
			return flag & TryApplyOffset(flag, add: true, result2, result3, out result);
		}

		public bool TryConvertBack(TData value, out TData result)
		{
			ConversionResult conversionResult = Ops.TryConvert((double)Offset, out var result2);
			bool flag = IsValidConversionResult(conversionResult);
			RationalInt32 power = -Power;
			flag &= TryApplyOffset(flag, add: false, value, result2, out var result3);
			return flag & TryApplyPower(result3, power, out result);
		}

		protected abstract bool TryApplyPower(TData value, RationalInt32 power, out TData result);

		protected static bool IsValidConversionResult(ConversionResult conversionResult)
		{
			switch (conversionResult)
			{
			case ConversionResult.Lossless:
			case ConversionResult.LossOfPrecision:
				return true;
			default:
				return false;
			}
		}

		protected static bool IsValidResult(TData value, TData result)
		{
			bool flag = Ops.IsDefined(result) && !Ops.IsInfinite(result);
			if (flag)
			{
				int num = Math.Sign(Ops.Compare(value, DataZero));
				int num2 = Math.Sign(Ops.Compare(result, DataZero));
				flag = num == num2;
			}
			return flag;
		}

		private static bool TryApplyOffset(bool success, bool add, TData value, THelper offset, out TData result)
		{
			int num = Ops.Compare(offset, HelperZero);
			if (success && num != 0)
			{
				if (add)
				{
					result = Ops.Add(value, offset);
				}
				else
				{
					result = Ops.Subtract(value, offset);
					num = -num;
				}
				int value2 = Ops.Compare(result, value);
				success = Math.Sign(num) == Math.Sign(value2);
			}
			else
			{
				result = value;
			}
			return success;
		}
	}

	private sealed class PowerImpl<TData, THelper, TPower, TOperations> : PowerOffsetUnitConverterBase<TData, THelper, TOperations> where TOperations : struct, IOpComparison<TData>, IOpNumeric<TData>, IOpComparison<THelper>, IOpNumeric<THelper>, IOpConversion<double, TData>, IOpConversion<double, THelper>, IOpAddition<TData, THelper>, IOpSubtraction<TData, THelper>, IOpMultiplication<TData, TPower>, IOpPower<TPower, TData>
	{
		public PowerImpl(Unit from, Unit to, RationalInt32 power, RationalInt32 offset)
			: base(from, to, power, offset)
		{
		}

		protected override bool TryApplyPower(TData value, RationalInt32 power, out TData result)
		{
			ConversionResult conversionResult = PowerOffsetUnitConverterBase<TData, THelper, TOperations>.Ops.TryConvert((double)power, out TData result2);
			TPower factor = PowerOffsetUnitConverterBase<TData, THelper, TOperations>.Ops.Power(PowerOffsetUnitConverterBase<TData, THelper, TOperations>.Ops.Base10, result2);
			result = PowerOffsetUnitConverterBase<TData, THelper, TOperations>.Ops.Multiply(value, factor);
			return PowerOffsetUnitConverterBase<TData, THelper, TOperations>.IsValidConversionResult(conversionResult) && PowerOffsetUnitConverterBase<TData, THelper, TOperations>.IsValidResult(value, result);
		}
	}

	private sealed class MultiplicationImpl<TData, THelper, TOperations> : PowerOffsetUnitConverterBase<TData, THelper, TOperations> where TOperations : struct, IOpComparison<TData>, IOpNumeric<TData>, IOpComparison<THelper>, IOpNumeric<THelper>, IOpScalarMultiplication<TData>, IOpConversion<double, THelper>, IOpAddition<TData, THelper>, IOpSubtraction<TData, THelper>
	{
		public MultiplicationImpl(Unit from, Unit to, RationalInt32 power, RationalInt32 offset)
			: base(from, to, power, offset)
		{
		}

		protected override bool TryApplyPower(TData value, RationalInt32 power, out TData result)
		{
			double num = Math.Pow(10.0, (double)power);
			ConversionResult conversionResult = PowerOffsetUnitConverterBase<TData, THelper, TOperations>.Ops.TryMultiply(value, num, out result);
			return !num.IsSpecialValue() && PowerOffsetUnitConverterBase<TData, THelper, TOperations>.IsValidConversionResult(conversionResult) && PowerOffsetUnitConverterBase<TData, THelper, TOperations>.IsValidResult(value, result);
		}
	}

	private readonly Type _type;

	private readonly Unit _from;

	private readonly Unit _to;

	private readonly RationalInt32 _power;

	private readonly RationalInt32 _offset;

	private static readonly IGenericMaker<Func<Unit, Unit, RationalInt32, RationalInt32, object>> ConverterMaker = GenericMemberUtility.CreateTypeMaker<Unit, Unit, RationalInt32, RationalInt32, object>(new Type[2]
	{
		typeof(PowerImpl<, , , >),
		typeof(MultiplicationImpl<, , >)
	});

	public Unit From => _from;

	public Unit To => _to;

	public Type Type => _type;

	public RationalInt32 Power => _power;

	public RationalInt32 Offset => _offset;

	public bool CanConvert => true;

	public bool CanConvertBack => true;

	public static IUnitConverter<TData> Create<TData>(Unit from, Unit to, RationalInt32 power, RationalInt32 offset)
	{
		from.GuardParam("from").NotNull();
		to.GuardParam("to").NotNull();
		Func<Unit, Unit, RationalInt32, RationalInt32, object> item = ConverterMaker.Make(typeof(TData));
		object valueOrDefault = item.GetValueOrDefault((Func<Unit, Unit, RationalInt32, RationalInt32, object> m) => m(from, to, power, offset));
		return valueOrDefault.AssertTypeOrNull<IUnitConverter<TData>>(new string[0]) ?? new NoOpUnitConverter<TData>(from, to);
	}

	public static IUnitConverter<TData> Create<TData>(Unit from, Unit to, RationalInt32 power)
	{
		return Create<TData>(from, to, power, RationalInt32.Zero);
	}

	public override string ToString()
	{
		return "PowerOffsetUnitConverter<{0}>: From={1}, To={2}, Power={3}, Offset={4}".FormatWithCurrentCulture(Type.Name, From, To, Power, Offset);
	}

	private PowerOffsetUnitConverter(Type type, Unit from, Unit to, RationalInt32 power, RationalInt32 offset)
	{
		_type = type;
		_from = from;
		_to = to;
		_power = power;
		_offset = offset;
	}
}
