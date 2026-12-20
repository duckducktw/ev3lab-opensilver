using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using NationalInstruments.Controls.Converters;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls;

[TypeConverter(typeof(EnumObjectConverter<RangeScaleKind>))]
public abstract class RangeScaleKind : EnumObject
{
	private abstract class MakerImpl : RangeScaleKind
	{
		private readonly IGenericMaker<Func<IDataMapper>> _maker;

		protected MakerImpl(Type dataMapperType)
		{
			_maker = GenericMemberUtility.CreateTypeMaker<IDataMapper>(new Type[1] { dataMapperType });
		}

		public override IRangeDataMapper<TData> CreateDataMapper<TData>()
		{
			Func<IDataMapper> func = _maker.Make(typeof(TData));
			func.GuardValue("TData").Satisfies(func != null, "Could not create a data mapper for data type '{0}'.", typeof(TData));
			return func().AssertType<IRangeDataMapper<TData>>(new string[0]);
		}
	}

	private sealed class LinearImpl : MakerImpl
	{
		public static readonly LinearImpl Instance = new LinearImpl();

		public override string Name => "Linear";

		private LinearImpl()
			: base(typeof(LinearRangeDataMapper<, , >))
		{
		}
	}

	private abstract class LogarithmMakerImpl : MakerImpl
	{
		private static readonly IGenericMaker<Func<LogarithmMakerImpl, IDataMapper, object>> _configureMaker = GenericMemberUtility.CreateMethodMaker<LogarithmMakerImpl, IDataMapper, object>(new Expression<Func<object>>[1]
		{
			() => ConfigureDataMapper<object, object>(null, null)
		});

		protected LogarithmMakerImpl()
			: base(typeof(LogarithmicRangeDataMapper<, , , , >))
		{
		}

		public override IRangeDataMapper<TData> CreateDataMapper<TData>()
		{
			IRangeDataMapper<TData> rangeDataMapper = base.CreateDataMapper<TData>();
			ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments = GenericMemberUtility.GetAssignedTypeArguments(typeof(ILogarithmicRangeDataMapper<, >), rangeDataMapper.GetType());
			Type type = assignedTypeArguments[0].Assignments[1];
			Func<LogarithmMakerImpl, IDataMapper, object> func = _configureMaker.Make(typeof(TData), type);
			func(this, rangeDataMapper);
			return rangeDataMapper;
		}

		protected abstract void ConfigureDataMapper<TData, TLog>(ILogarithmicRangeDataMapper<TData, TLog> mapper);

		private static object ConfigureDataMapper<TData, TLog>(LogarithmMakerImpl self, ILogarithmicRangeDataMapper<TData, TLog> mapper)
		{
			self.ConfigureDataMapper(mapper);
			return null;
		}
	}

	private sealed class LogarithmBase10Impl : LogarithmMakerImpl
	{
		public static readonly LogarithmBase10Impl Instance = new LogarithmBase10Impl();

		public override string Name => "LogarithmBase10";

		private LogarithmBase10Impl()
		{
		}

		protected override void ConfigureDataMapper<TData, TLog>(ILogarithmicRangeDataMapper<TData, TLog> mapper)
		{
		}
	}

	private sealed class LogarithmBase2Impl : LogarithmMakerImpl
	{
		public static readonly LogarithmBase2Impl Instance = new LogarithmBase2Impl();

		public override string Name => "LogarithmBase2";

		private LogarithmBase2Impl()
		{
		}

		protected override void ConfigureDataMapper<TData, TLog>(ILogarithmicRangeDataMapper<TData, TLog> mapper)
		{
			IOpPower<TData, TLog> opPower = mapper.Descriptor.AssertType<IOpPower<TData, TLog>>(new string[0]);
			mapper.LogarithmBase = opPower.Base2;
		}
	}

	private sealed class LogarithmBaseEImpl : LogarithmMakerImpl
	{
		public static readonly LogarithmBaseEImpl Instance = new LogarithmBaseEImpl();

		public override string Name => "LogarithmBaseE";

		private LogarithmBaseEImpl()
		{
		}

		protected override void ConfigureDataMapper<TData, TLog>(ILogarithmicRangeDataMapper<TData, TLog> mapper)
		{
			IOpPower<TData, TLog> opPower = mapper.Descriptor.AssertType<IOpPower<TData, TLog>>(new string[0]);
			mapper.LogarithmBase = opPower.BaseE;
		}
	}

	private sealed class ArbitraryLogarithmImpl : LogarithmMakerImpl
	{
		private readonly object _logarithmBase;

		private readonly SingleItemCache<Type, object> _logarithmBaseCache;

		public override string Name => "Logarithm";

		public ArbitraryLogarithmImpl(object logarithmBase)
		{
			_logarithmBase = logarithmBase;
			_logarithmBaseCache = new SingleItemCache<Type, object>(GetConvertedLogarithmBase);
		}

		protected override void ConfigureDataMapper<TData, TLog>(ILogarithmicRangeDataMapper<TData, TLog> mapper)
		{
			TLog logarithmBase = _logarithmBaseCache.GetItem(typeof(TLog)).AssertType<TLog>(new string[0]);
			mapper.LogarithmBase = logarithmBase;
		}

		public override string ToString()
		{
			return Name + ": " + _logarithmBase;
		}

		protected override int CompareParameters(EnumObject other)
		{
			return string.CompareOrdinal(ToString(), other.ToString());
		}

		private object GetConvertedLogarithmBase(Type type)
		{
			Type type2 = ConversionUtility.GetType(_logarithmBase);
			Log.Verbose(LogCategory, "Converting {0} logarithm base value '{1}' to type {2}.", type2, _logarithmBase, type);
			object obj = ConversionUtility.ConvertToType(_logarithmBase, type);
			Log.Info(LogCategory, "Successfully converted {0} logarithm base value '{1}' to {2} value '{3}'.", type2, _logarithmBase, type, obj);
			return obj;
		}
	}

	public static RangeScaleKind Linear => LinearImpl.Instance;

	public static RangeScaleKind LogarithmBase10 => LogarithmBase10Impl.Instance;

	public static RangeScaleKind LogarithmBase2 => LogarithmBase2Impl.Instance;

	public static RangeScaleKind LogarithmBaseE => LogarithmBaseEImpl.Instance;

	public sealed override Type UnderlyingType => typeof(RangeScaleKind);

	private string LogCategory => typeof(RangeScaleKind).Name + " " + Name;

	public static RangeScaleKind CreateLogarithmKind(object logarithmBase)
	{
		logarithmBase.GuardParam("logarithmBase").NotNull();
		return new ArbitraryLogarithmImpl(logarithmBase);
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Method creates a data mapper based on the specified type argument.")]
	public abstract IRangeDataMapper<TData> CreateDataMapper<TData>();
}
