using System;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Primitives;

namespace NationalInstruments.Controls.Internal;

internal abstract class CursorDataTypeHelper
{
	private sealed class NullImpl : CursorDataTypeHelper
	{
		protected override Type DataType => null;

		protected override object Min
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		protected override object Max
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		internal override IRange ConvertRange(IRange oldRange)
		{
			return null;
		}

		internal override IRange CreateRange(object dataMin, object dataMax)
		{
			throw new NotSupportedException();
		}

		protected override int Compare(object left, object right)
		{
			throw new NotSupportedException();
		}
	}

	private sealed class TypedImpl<TData, TOperations> : CursorDataTypeHelper where TOperations : struct, IOpComparison<TData>, IOpBounded<TData>
	{
		private static readonly TOperations _ops = default;

		protected override Type DataType => typeof(TData);

		protected override object Min => _ops.MinValue;

		protected override object Max => _ops.MaxValue;

		protected override int Compare(object left, object right)
		{
			TData left2 = (TData)left;
			TData right2 = (TData)right;
			return _ops.Compare(left2, right2);
		}

		internal override IRange CreateRange(object dataMin, object dataMax)
		{
			return new Range<TData>((TData)(dataMin ?? ((object)_ops.MinValue)), (TData)(dataMax ?? ((object)_ops.MaxValue)));
		}

		internal override IRange ConvertRange(IRange oldRange)
		{
			IRange result = null;
			if (oldRange is Range<TData>)
			{
				result = oldRange;
			}
			else if (oldRange != null)
			{
				ConversionResult conversionResult = ConversionUtility.TryConvertToType(oldRange.GetMinimum(), DataType, out var result2);
				if (result2 != null || conversionResult == ConversionResult.LossOfRange)
				{
					conversionResult = ConversionUtility.TryConvertToType(oldRange.GetMaximum(), DataType, out var result3);
					if (result3 != null || conversionResult == ConversionResult.LossOfRange)
					{
						TData minimum = (TData)(result2 ?? ((object)_ops.MinValue));
						TData maximum = (TData)(result3 ?? ((object)_ops.MaxValue));
						result = new Range<TData>(minimum, maximum);
					}
				}
			}
			return result;
		}
	}

	private static IGenericMaker<Func<CursorDataTypeHelper>> _implementationMaker;

	private static CursorDataTypeHelper _nullImplementation;

	internal static CursorDataTypeHelper NullImplementation
	{
		get
		{
			if (_nullImplementation == null)
			{
				_nullImplementation = new NullImpl();
			}
			return _nullImplementation;
		}
	}

	protected abstract Type DataType { get; }

	protected abstract object Min { get; }

	protected abstract object Max { get; }

	internal static CursorDataTypeHelper Create(Type type)
	{
		if (_implementationMaker == null)
		{
			_implementationMaker = GenericMemberUtility.CreateTypeMaker<CursorDataTypeHelper>(new Type[1] { typeof(TypedImpl<, >) });
			_implementationMaker.Cache(() => new TypedImpl<int, Int32Descriptor>(), Tuple.Create(typeof(int), typeof(Int32Descriptor)));
			_implementationMaker.Cache(() => new TypedImpl<double, DoubleDescriptor>(), Tuple.Create(typeof(double), typeof(DoubleDescriptor)));
			_implementationMaker.Cache(() => new TypedImpl<DateTime, TimeDescriptor>(), Tuple.Create(typeof(DateTime), typeof(TimeDescriptor)));
		}
		Func<CursorDataTypeHelper> func = _implementationMaker.Make(type);
		return func();
	}

	internal abstract IRange ConvertRange(IRange oldRange);

	internal abstract IRange CreateRange(object dataMin, object dataMax);

	protected abstract int Compare(object left, object right);

	internal static CursorDataTypeHelper ChangeHelper(IQueryableGraph axisGraph, IScale newAxis, CursorDataTypeHelper oldHelper)
	{
		Type dataType = oldHelper.DataType;
		Type type = ((newAxis != null) ? newAxis.GetDataMapper(axisGraph).DataType : NullImplementation.DataType);
		if (!object.ReferenceEquals(dataType, type))
		{
			if (newAxis == null)
			{
				return NullImplementation;
			}
			return Create(type);
		}
		return oldHelper;
	}

	internal static bool TryChangeHelperAndValue(IQueryableGraph axisGraph, IScale axis, object oldValue, CursorDataTypeHelper oldHelper, out object newValue, out CursorDataTypeHelper newHelper)
	{
		newValue = oldValue;
		newHelper = ChangeHelper(axisGraph, axis, oldHelper);
		bool flag = !object.Equals(newHelper.DataType, oldHelper.DataType);
		if (flag && oldValue != null)
		{
			ConversionResult conversionResult = ConversionUtility.TryConvertToType(oldValue, newHelper.DataType, out newValue);
			if (conversionResult == ConversionResult.LossOfRange)
			{
				ConversionUtility.TryConvertToType(newHelper.Min, oldHelper.DataType, out var result);
				switch (conversionResult)
				{
				case ConversionResult.Lossless:
				case ConversionResult.LossOfPrecision:
				{
					bool flag3 = oldHelper.Compare(oldValue, result) <= 0;
					newValue = (flag3 ? newHelper.Min : newHelper.Max);
					break;
				}
				case ConversionResult.LossOfRange:
				{
					conversionResult = ConversionUtility.TryConvertToType(newHelper.Max, oldHelper.DataType, out var result2);
					if (conversionResult == ConversionResult.Lossless || conversionResult == ConversionResult.LossOfPrecision)
					{
						bool flag2 = oldHelper.Compare(oldValue, result2) >= 0;
						newValue = (flag2 ? newHelper.Max : newHelper.Min);
					}
					break;
				}
				}
			}
		}
		return flag;
	}
}
