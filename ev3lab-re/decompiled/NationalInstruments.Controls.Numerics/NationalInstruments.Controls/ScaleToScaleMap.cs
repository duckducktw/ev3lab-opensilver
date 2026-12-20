using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<ScaleToScaleMap>))]
public abstract class ScaleToScaleMap : EnumObject
{
	private class ConstantFactorImpl : ScaleToScaleMap
	{
		private readonly string _factorText;

		private readonly Dictionary<Type, object> _boxedValues = new Dictionary<Type, object>();

		public override string Name => "ConstantFactor";

		public ConstantFactorImpl(string factorText)
		{
			_factorText = factorText;
		}

		public override TData PrimaryToDependent<TData>(IRangeDataMapper<TData> primaryMapper, TData value)
		{
			TData valueForType = GetValueForType(primaryMapper.Descriptor);
			IOpMultiplication<TData, TData> opMultiplication = (IOpMultiplication<TData, TData>)primaryMapper.Descriptor;
			return opMultiplication.Multiply(value, valueForType);
		}

		public override TData DependentToPrimary<TData>(IRangeDataMapper<TData> primaryMapper, TData value)
		{
			TData valueForType = GetValueForType(primaryMapper.Descriptor);
			IOpDivision<TData, TData> opDivision = (IOpDivision<TData, TData>)primaryMapper.Descriptor;
			return opDivision.Divide(value, valueForType);
		}

		public override IRangeDataMapper<TData> CreateDependentMapper<TData>(IRangeDataMapper<TData> primaryMapper, bool isPrimaryInverted)
		{
			TData val = PrimaryToDependent(primaryMapper, primaryMapper.Range.Minimum);
			TData val2 = PrimaryToDependent(primaryMapper, primaryMapper.Range.Maximum);
			IOpComparison<TData> opComparison = (IOpComparison<TData>)primaryMapper.Descriptor;
			bool flag = opComparison.Compare(val2, val) < 0;
			if (flag)
			{
				TData val3 = val;
				val = val2;
				val2 = val3;
			}
			if (isPrimaryInverted)
			{
				flag = !flag;
			}
			IRangeDataMapper<TData> rangeDataMapper = CreateNewMapperOfSameType(primaryMapper);
			rangeDataMapper.IsInverted = flag;
			Range<TData> range = new Range<TData>(val, val2);
			if (rangeDataMapper.CanAcceptRange(range))
			{
				rangeDataMapper.Range = range;
			}
			else
			{
				Range<TData> range2 = rangeDataMapper.CoerceRange(range);
				rangeDataMapper.Range = range2;
			}
			return rangeDataMapper;
		}

		protected override int CompareParameters(EnumObject other)
		{
			ConstantFactorImpl constantFactorImpl = other.AssertType<ConstantFactorImpl>(new string[0]);
			return string.CompareOrdinal(_factorText, constantFactorImpl._factorText);
		}

		public override string ToString()
		{
			return "ConstantFactor:" + _factorText;
		}

		private TData GetValueForType<TData>(IDataTypeDescriptor<TData> descriptor)
		{
			Type typeFromHandle = typeof(TData);
			if (!_boxedValues.TryGetValue(typeFromHandle, out var value))
			{
				TData result;
				if (string.IsNullOrEmpty(_factorText))
				{
					IOpNumeric<TData> opNumeric = (IOpNumeric<TData>)descriptor;
					result = opNumeric.One;
				}
				else
				{
					IOpFormat<TData> opFormat = (IOpFormat<TData>)descriptor;
					bool condition = opFormat.TryParse(_factorText, null, CultureInfo.CurrentCulture, out result);
					NIValidation.GuardCondition(condition, "String '{0}' cannot be parsed for data type {1}.", this, typeof(TData));
				}
				_boxedValues[typeFromHandle] = result;
				return result;
			}
			return (TData)value;
		}
	}

	public sealed override Type UnderlyingType => typeof(ScaleToScaleMap);

	public static ScaleToScaleMap CreateConstantFactor(string factorText)
	{
		return new ConstantFactorImpl(factorText);
	}

	public abstract IRangeDataMapper<TData> CreateDependentMapper<TData>(IRangeDataMapper<TData> primaryMapper, bool isPrimaryInverted);

	public abstract TData PrimaryToDependent<TData>(IRangeDataMapper<TData> primaryMapper, TData value);

	public abstract TData DependentToPrimary<TData>(IRangeDataMapper<TData> primaryMapper, TData value);

	protected static IRangeDataMapper<TData> CreateNewMapperOfSameType<TData>(IRangeDataMapper<TData> primaryMapper)
	{
		Type type = primaryMapper.GetType();
		object obj = Activator.CreateInstance(type);
		return (IRangeDataMapper<TData>)obj;
	}
}
