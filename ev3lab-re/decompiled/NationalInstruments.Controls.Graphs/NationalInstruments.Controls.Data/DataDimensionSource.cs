using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public abstract class DataDimensionSource
{
	private sealed class PredefinedImpl : DataDimensionSource
	{
		public static readonly PredefinedImpl SampleInstance = new PredefinedImpl();

		public static readonly PredefinedImpl IndexInstance = new PredefinedImpl();

		private PredefinedImpl()
		{
		}

		protected override PlotDimensionReference? GetPlotDimensionReferenceCore(PlotDimensionReference currentPlotDimension, DataDimensionArgs args)
		{
			return currentPlotDimension;
		}

		protected override Buffer<TData> GetFallbackDataCore<TData>(int size, DataDimensionArgs args)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		protected override bool EqualsCore(DataDimensionSource other)
		{
			return object.ReferenceEquals(this, other);
		}

		public override string ToString()
		{
			if (!object.ReferenceEquals(this, SampleInstance))
			{
				return "Index";
			}
			return "Sample";
		}
	}

	private sealed class DefaultValueImpl : DataDimensionSource
	{
		private readonly object _value;

		public DefaultValueImpl(object value)
		{
			_value = value;
		}

		protected override PlotDimensionReference? GetPlotDimensionReferenceCore(PlotDimensionReference currentPlotDimension, DataDimensionArgs args)
		{
			return null;
		}

		protected override Buffer<TData> GetFallbackDataCore<TData>(int size, DataDimensionArgs args)
		{
			TData value = ConversionUtility.ConvertToType<TData>(_value);
			return SequenceBufferPool.CreateConstantBuffer(size, Unit.None, value);
		}

		protected override bool EqualsCore(DataDimensionSource other)
		{
			DefaultValueImpl defaultValueImpl = other as DefaultValueImpl;
			if (!object.ReferenceEquals(defaultValueImpl, null))
			{
				return object.Equals(_value, defaultValueImpl._value);
			}
			return false;
		}

		public override string ToString()
		{
			return "DefaultValue: " + _value;
		}
	}

	private sealed class PlotImpl : DataDimensionSource
	{
		private readonly int _plotIndex;

		private readonly int _dimension;

		public PlotImpl(int plotIndex, int dimension)
		{
			_plotIndex = plotIndex;
			_dimension = dimension;
		}

		protected override PlotDimensionReference? GetPlotDimensionReferenceCore(PlotDimensionReference currentPlotDimension, DataDimensionArgs args)
		{
			int plotIndex = ((_plotIndex < 0) ? currentPlotDimension.PlotIndex : _plotIndex);
			return new PlotDimensionReference(plotIndex, _dimension);
		}

		protected override Buffer<TData> GetFallbackDataCore<TData>(int size, DataDimensionArgs args)
		{
			throw ExceptionBuilderBase.NotSupported();
		}

		protected override bool EqualsCore(DataDimensionSource other)
		{
			PlotImpl plotImpl = other as PlotImpl;
			if (!object.ReferenceEquals(plotImpl, null))
			{
				int plotIndex = _plotIndex;
				if (plotIndex.Equals(plotImpl._plotIndex))
				{
					int dimension = _dimension;
					return dimension.Equals(plotImpl._dimension);
				}
			}
			return false;
		}

		public override string ToString()
		{
			string format = ((_plotIndex < 0) ? "CurrentPlot: Dimension={1}" : "Plot: Index={0}, Dimension={1}");
			return format.FormatWithCurrentCulture(_plotIndex, _dimension);
		}
	}

	private sealed class PropertyImpl : DataDimensionSource
	{
		private readonly DependencyProperty _property;

		private readonly Func<object, DataDimensionArgs, DataDimensionSource> _converter;

		private readonly SingleItemCache<Pair<object, DataDimensionArgs>, DataDimensionSource> _cache;

		public override bool IsInstanceSpecific => true;

		public PropertyImpl(DependencyProperty property, Func<object, DataDimensionArgs, DataDimensionSource> converter)
		{
			_property = property;
			_converter = converter;
			Func<Pair<object, DataDimensionArgs>, DataDimensionSource> createItem = (Pair<object, DataDimensionArgs> pair) => _converter(pair.Item1, pair.Item2);
			_cache = new SingleItemCache<Pair<object, DataDimensionArgs>, DataDimensionSource>(createItem);
		}

		protected override IEnumerable<Trait> GetTraitsCore(DataDimensionArgs args)
		{
			DataDimensionSource source = GetSource(args);
			return source.GetTraitsCore(args);
		}

		protected override PlotDimensionReference? GetPlotDimensionReferenceCore(PlotDimensionReference currentPlotDimension, DataDimensionArgs args)
		{
			DataDimensionSource source = GetSource(args);
			return source.GetPlotDimensionReferenceCore(currentPlotDimension, args);
		}

		protected override Buffer<TData> GetFallbackDataCore<TData>(int size, DataDimensionArgs args)
		{
			DataDimensionSource source = GetSource(args);
			return source.GetFallbackDataCore<TData>(size, args);
		}

		private DataDimensionSource GetSource(DataDimensionArgs args)
		{
			object value = args.Source.GetValue(_property);
			Pair<object, DataDimensionArgs> source = Pair.Create(value, args);
			DataDimensionSource item = _cache.GetItem(source);
			this.GuardValue("converter").Satisfies(item != null, "Converter given to DataDimensionSource.FromProperty returned null.", new object[0]);
			return item;
		}

		protected override bool EqualsCore(DataDimensionSource other)
		{
			PropertyImpl propertyImpl = other as PropertyImpl;
			if (!object.ReferenceEquals(propertyImpl, null) && object.Equals(_property, propertyImpl._property))
			{
				return object.Equals(_converter, propertyImpl._converter);
			}
			return false;
		}

		public override string ToString()
		{
			return "Property: " + _property;
		}
	}

	private sealed class InstanceDependentProxyImpl : DataDimensionSource
	{
		private readonly DataDimensionSource _source;

		private readonly DependencyObject _instance;

		public InstanceDependentProxyImpl(DataDimensionSource source, DependencyObject instance)
		{
			_source = source;
			_instance = instance;
		}

		protected override IEnumerable<Trait> GetTraitsCore(DataDimensionArgs args)
		{
			DataDimensionArgs instanceArgs = GetInstanceArgs(args);
			return _source.GetTraitsCore(instanceArgs);
		}

		protected override PlotDimensionReference? GetPlotDimensionReferenceCore(PlotDimensionReference currentPlotDimension, DataDimensionArgs args)
		{
			DataDimensionArgs instanceArgs = GetInstanceArgs(args);
			return _source.GetPlotDimensionReferenceCore(currentPlotDimension, instanceArgs);
		}

		protected override Buffer<TData> GetFallbackDataCore<TData>(int size, DataDimensionArgs args)
		{
			DataDimensionArgs instanceArgs = GetInstanceArgs(args);
			return _source.GetFallbackDataCore<TData>(size, instanceArgs);
		}

		private DataDimensionArgs GetInstanceArgs(DataDimensionArgs args)
		{
			return new DataDimensionArgs(_instance, args.Plot, args.Context);
		}

		protected override bool EqualsCore(DataDimensionSource other)
		{
			InstanceDependentProxyImpl instanceDependentProxyImpl = other as InstanceDependentProxyImpl;
			if (!object.ReferenceEquals(instanceDependentProxyImpl, null) && object.Equals(_source, instanceDependentProxyImpl._source))
			{
				return object.Equals(_instance, instanceDependentProxyImpl._instance);
			}
			return false;
		}

		public override string ToString()
		{
			return _source.ToString() + ", Instance=" + _instance;
		}
	}

	private sealed class TraitProxyImpl : DataDimensionSource
	{
		private readonly DataDimensionSource _source;

		private readonly Trait[] _traits;

		public override bool IsInstanceSpecific => _source.IsInstanceSpecific;

		public TraitProxyImpl(DataDimensionSource source, Trait[] traits)
		{
			_source = source;
			_traits = traits;
		}

		protected override IEnumerable<Trait> GetTraitsCore(DataDimensionArgs args)
		{
			return _traits.Concat(_source.GetTraitsCore(args));
		}

		protected override PlotDimensionReference? GetPlotDimensionReferenceCore(PlotDimensionReference currentPlotDimension, DataDimensionArgs args)
		{
			return _source.GetPlotDimensionReferenceCore(currentPlotDimension, args);
		}

		protected override Buffer<TData> GetFallbackDataCore<TData>(int size, DataDimensionArgs args)
		{
			return _source.GetFallbackDataCore<TData>(size, args);
		}

		protected override bool EqualsCore(DataDimensionSource other)
		{
			TraitProxyImpl traitProxyImpl = other as TraitProxyImpl;
			if (!object.ReferenceEquals(traitProxyImpl, null) && object.Equals(_source, traitProxyImpl._source))
			{
				return Enumerable.SequenceEqual(_traits, traitProxyImpl._traits);
			}
			return false;
		}

		public override string ToString()
		{
			return _source.ToString() + ", Traits=" + _traits.Length;
		}
	}

	public static DataDimensionSource SampleData => PredefinedImpl.SampleInstance;

	public static DataDimensionSource IndexData => PredefinedImpl.IndexInstance;

	public virtual bool IsInstanceSpecific => false;

	public static DataDimensionSource FromDefaultValue(object value)
	{
		return new DefaultValueImpl(value);
	}

	public static DataDimensionSource FromCurrentPlot(int dimension)
	{
		dimension.GuardParam("dimension").NonNegative();
		return new PlotImpl(-1, dimension);
	}

	internal static DataDimensionSource FromPlot(int plotIndex, int dimension)
	{
		plotIndex.GuardParam("plotIndex").NonNegative();
		dimension.GuardParam("dimension").NonNegative();
		return new PlotImpl(plotIndex, dimension);
	}

	public static DataDimensionSource FromProperty(DependencyProperty property, Func<object, DataDimensionArgs, DataDimensionSource> converter)
	{
		property.GuardParam<DependencyProperty>("property").NotNull();
		converter.GuardParam("converter").NotNull();
		return new PropertyImpl(property, converter);
	}

	public static DataDimensionSource WithTraits(DataDimensionSource source, IEnumerable<Trait> traits)
	{
		Trait[] array = traits?.ToArray();
		source.GuardParam("source").NotNull();
		array.GuardParam("traits").NotNull().NoNullElements();
		if (array.Length != 0)
		{
			return new TraitProxyImpl(source, array);
		}
		return source;
	}

	public static DataDimensionSource WithTraits(DataDimensionSource source, params Trait[] traits)
	{
		return WithTraits(source, (IEnumerable<Trait>)traits);
	}

	public IEnumerable<Trait> GetTraits(DataDimensionArgs args)
	{
		args.GuardParam("args").NotNull();
		return GetTraitsCore(args);
	}

	protected virtual IEnumerable<Trait> GetTraitsCore(DataDimensionArgs args)
	{
		return Default<Trait>.EmptyArray;
	}

	public PlotDimensionReference? GetPlotDimensionReference(PlotDimensionReference currentPlotDimension, DataDimensionArgs args)
	{
		args.GuardParam("args").NotNull();
		return GetPlotDimensionReferenceCore(currentPlotDimension, args);
	}

	protected abstract PlotDimensionReference? GetPlotDimensionReferenceCore(PlotDimensionReference currentPlotDimension, DataDimensionArgs args);

	public Buffer<TData> GetFallbackData<TData>(int size, DataDimensionArgs args)
	{
		args.GuardParam("args").NotNull();
		size.GuardParam("size").NonNegative();
		Buffer<TData> fallbackDataCore = GetFallbackDataCore<TData>(size, args);
		IEnumerable<Trait> traitsCore = GetTraitsCore(args);
		fallbackDataCore.Traits.UnionWith(traitsCore);
		return fallbackDataCore;
	}

	protected abstract Buffer<TData> GetFallbackDataCore<TData>(int size, DataDimensionArgs args);

	public sealed override bool Equals(object obj)
	{
		DataDimensionSource dataDimensionSource = obj as DataDimensionSource;
		if (!object.ReferenceEquals(dataDimensionSource, null))
		{
			return EqualsCore(dataDimensionSource);
		}
		return false;
	}

	protected abstract bool EqualsCore(DataDimensionSource other);

	public override int GetHashCode()
	{
		Log.Warning(typeof(DataDimensionSource).Name, "Data operation objects are not intended for use as dictionary keys.");
		return 0;
	}

	internal static DataDimensionSource GetInstanceSpecificProxy(DataDimensionSource source, DependencyObject instance)
	{
		source.GuardParam("source").NotNull();
		instance.GuardParam<DependencyObject>("instance").NotNull();
		return new InstanceDependentProxyImpl(source, instance);
	}
}
