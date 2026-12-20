using System;
using NationalInstruments.Controls.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal static class DataMapperExtensions
{
	private interface IDataMapperHelper
	{
		double UnsafeMap(IDataMapper dataMapper, object value);

		bool UnsafeTryInverseMap(IDataMapper dataMapper, double relativeValue, out object value);
	}

	private sealed class DataMapperHelper<TData> : IDataMapperHelper
	{
		public double UnsafeMap(IDataMapper dataMapper, object value)
		{
			return dataMapper.AssertType<IDataMapper<TData>>(new string[0]).Map((TData)value);
		}

		public bool UnsafeTryInverseMap(IDataMapper dataMapper, double relativeValue, out object value)
		{
			bool result = dataMapper.AssertType<IDataMapper<TData>>(new string[0]).TryInverseMap(relativeValue, out var value2);
			value = value2;
			return result;
		}
	}

	private static LazyMap<Type, IDataMapperHelper> _dataMapperHelpers;

	public static double UnsafeMap(this IDataMapper dataMapper, object value)
	{
		IDataMapperHelper helper = GetHelper(dataMapper.DataType);
		return helper.UnsafeMap(dataMapper, value);
	}

	public static bool UnsafeTryInverseMap(this IDataMapper dataMapper, double relativeValue, out object value)
	{
		IDataMapperHelper helper = GetHelper(dataMapper.DataType);
		return helper.UnsafeTryInverseMap(dataMapper, relativeValue, out value);
	}

	private static IDataMapperHelper GetHelper(Type dataType)
	{
		if (_dataMapperHelpers == null)
		{
			IGenericMaker<Func<IDataMapperHelper>> dataMapperHelperMaker = GenericMemberUtility.CreateTypeMaker<IDataMapperHelper>(new Type[1] { typeof(DataMapperHelper<>) });
			dataMapperHelperMaker.DisableCaching();
			_dataMapperHelpers = new LazyMap<Type, IDataMapperHelper>((Type t) => dataMapperHelperMaker.Make(t)());
		}
		return _dataMapperHelpers[dataType];
	}
}
