using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Controls;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.ShellControls.Internal;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT009:PublicTypesAreNotInInternalNamespaces", Justification = "TODO")]
public static class NullableNumericTextBoxOperationsFactory
{
	internal class NullableNumericTextBoxOperations<TData, TOperations> : INullableNumericTextBoxOperations<TData> where TOperations : IOpNumeric<TData>, IOpBounded<TData>, IOpComparison<TData>, new()
	{
		private Range<TData> _defaultRange;

		private TOperations _ops = new TOperations();

		public TData DefaultInterval => _ops.One;

		public Range<TData> DefaultRange => _defaultRange;

		public NullableNumericTextBoxOperations()
		{
			TData minimum = _ops.MinValue;
			TData val = _ops.MaxValue;
			if (_ops is IOpInfinity<TData> opInfinity)
			{
				val = opInfinity.Infinity;
				if (_ops is IOpSigned<TData> opSigned)
				{
					minimum = opSigned.Negate(val);
				}
			}
			_defaultRange = new Range<TData>(minimum, val, _ops);
		}
	}

	private static Dictionary<Type, Func<object>> _lookup = new Dictionary<Type, Func<object>>
	{
		{
			typeof(double),
			() => new NullableNumericTextBoxOperations<double, DoubleDescriptor>()
		},
		{
			typeof(float),
			() => new NullableNumericTextBoxOperations<float, SingleDescriptor>()
		},
		{
			typeof(ulong),
			() => new NullableNumericTextBoxOperations<ulong, UInt64Descriptor>()
		},
		{
			typeof(uint),
			() => new NullableNumericTextBoxOperations<uint, UInt32Descriptor>()
		},
		{
			typeof(ushort),
			() => new NullableNumericTextBoxOperations<ushort, UInt16Descriptor>()
		},
		{
			typeof(byte),
			() => new NullableNumericTextBoxOperations<byte, ByteDescriptor>()
		},
		{
			typeof(long),
			() => new NullableNumericTextBoxOperations<long, Int64Descriptor>()
		},
		{
			typeof(int),
			() => new NullableNumericTextBoxOperations<int, Int32Descriptor>()
		},
		{
			typeof(short),
			() => new NullableNumericTextBoxOperations<short, Int16Descriptor>()
		},
		{
			typeof(sbyte),
			() => new NullableNumericTextBoxOperations<sbyte, SByteDescriptor>()
		}
	};

	public static INullableNumericTextBoxOperations<TData> GetOps<TData>()
	{
		if (_lookup.TryGetValue(typeof(TData), out var value))
		{
			return (INullableNumericTextBoxOperations<TData>)value();
		}
		return GetNullableNumericTextBoxOperations<TData>();
	}

	private static INullableNumericTextBoxOperations<TData> GetNullableNumericTextBoxOperations<TData>()
	{
		IGenericMaker<Func<INullableNumericTextBoxOperations<TData>>> genericMaker = GenericMemberUtility.CreateTypeMaker<INullableNumericTextBoxOperations<TData>>(new Type[1] { typeof(NullableNumericTextBoxOperations<, >) });
		Func<INullableNumericTextBoxOperations<TData>> func = genericMaker.Make(typeof(TData));
		func.GuardValue("TData").Satisfies(func != null, "Data type {0} does not support required numeric operations for GetNullableNumericTextBoxOperations<{0}>.", typeof(TData));
		return func();
	}
}
