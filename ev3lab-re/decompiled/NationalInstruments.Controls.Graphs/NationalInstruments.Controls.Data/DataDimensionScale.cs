using System;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public abstract class DataDimensionScale
{
	private sealed class PredefinedImpl : DataDimensionScale
	{
		public static readonly PredefinedImpl IndependentInstance = new PredefinedImpl((Orientation)1);

		public static readonly PredefinedImpl DependentInstance = new PredefinedImpl((Orientation)0);

		private readonly Orientation _orientation;

		private PredefinedImpl(Orientation orientation)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			_orientation = orientation;
		}

		protected override IScale GetScaleCore(DataDimensionArgs args)
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return args.Context.GetAxis(args.Plot, _orientation);
		}

		protected override bool EqualsCore(DataDimensionScale other)
		{
			return object.ReferenceEquals(this, other);
		}

		public override string ToString()
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			if ((int)_orientation != 1)
			{
				return "Dependent";
			}
			return "Independent";
		}
	}

	private sealed class ScaleImpl : DataDimensionScale
	{
		private readonly IScale _scale;

		public ScaleImpl(IScale scale)
		{
			_scale = scale;
		}

		protected override IScale GetScaleCore(DataDimensionArgs args)
		{
			return _scale;
		}

		protected override bool EqualsCore(DataDimensionScale other)
		{
			ScaleImpl scaleImpl = other as ScaleImpl;
			if (!object.ReferenceEquals(scaleImpl, null))
			{
				return object.Equals(_scale, scaleImpl._scale);
			}
			return false;
		}

		public override string ToString()
		{
			return "Scale: " + _scale;
		}
	}

	private sealed class PropertyImpl : DataDimensionScale
	{
		private readonly DependencyProperty _property;

		private readonly Func<object, DataDimensionArgs, DataDimensionScale> _converter;

		private readonly SingleItemCache<Pair<object, DataDimensionArgs>, DataDimensionScale> _cache;

		public override bool IsInstanceSpecific => true;

		public PropertyImpl(DependencyProperty property, Func<object, DataDimensionArgs, DataDimensionScale> converter)
		{
			_property = property;
			_converter = converter;
			Func<Pair<object, DataDimensionArgs>, DataDimensionScale> createItem = (Pair<object, DataDimensionArgs> pair) => _converter(pair.Item1, pair.Item2);
			_cache = new SingleItemCache<Pair<object, DataDimensionArgs>, DataDimensionScale>(createItem);
		}

		protected override IScale GetScaleCore(DataDimensionArgs args)
		{
			object value = args.Source.GetValue(_property);
			Pair<object, DataDimensionArgs> source = Pair.Create(value, args);
			DataDimensionScale item = _cache.GetItem(source);
			this.GuardValue("converter").Satisfies(item != null, "Converter given to DataDimensionSource.FromProperty returned null.", new object[0]);
			return item.GetScale(args);
		}

		protected override bool EqualsCore(DataDimensionScale other)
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

	private sealed class InstanceDependentProxyImpl : DataDimensionScale
	{
		private readonly DataDimensionScale _scale;

		private readonly DependencyObject _instance;

		public InstanceDependentProxyImpl(DataDimensionScale scale, DependencyObject instance)
		{
			_scale = scale;
			_instance = instance;
		}

		protected override IScale GetScaleCore(DataDimensionArgs args)
		{
			DataDimensionArgs args2 = new DataDimensionArgs(_instance, args.Plot, args.Context);
			return _scale.GetScaleCore(args2);
		}

		protected override bool EqualsCore(DataDimensionScale other)
		{
			InstanceDependentProxyImpl instanceDependentProxyImpl = other as InstanceDependentProxyImpl;
			if (!object.ReferenceEquals(instanceDependentProxyImpl, null) && object.Equals(_scale, instanceDependentProxyImpl._scale))
			{
				return object.Equals(_instance, instanceDependentProxyImpl._instance);
			}
			return false;
		}

		public override string ToString()
		{
			return _scale.ToString() + ", Instance=" + _instance;
		}
	}

	public static DataDimensionScale IndependentScale => PredefinedImpl.IndependentInstance;

	public static DataDimensionScale DependentScale => PredefinedImpl.DependentInstance;

	public virtual bool IsInstanceSpecific => false;

	public static DataDimensionScale FromScale(IScale scale)
	{
		scale.GuardParam("scale").NotNull();
		return new ScaleImpl(scale);
	}

	public static DataDimensionScale FromProperty(DependencyProperty property, Func<object, DataDimensionArgs, DataDimensionScale> converter)
	{
		property.GuardParam<DependencyProperty>("property").NotNull();
		converter.GuardParam("converter").NotNull();
		return new PropertyImpl(property, converter);
	}

	public IScale GetScale(DataDimensionArgs args)
	{
		args.GuardParam("args").NotNull();
		return GetScaleCore(args);
	}

	protected abstract IScale GetScaleCore(DataDimensionArgs args);

	public sealed override bool Equals(object obj)
	{
		DataDimensionScale dataDimensionScale = obj as DataDimensionScale;
		if (!object.ReferenceEquals(dataDimensionScale, null))
		{
			return EqualsCore(dataDimensionScale);
		}
		return false;
	}

	protected abstract bool EqualsCore(DataDimensionScale other);

	public override int GetHashCode()
	{
		Log.Warning(typeof(DataDimensionScale).Name, "Data operation objects are not intended for use as dictionary keys.");
		return 0;
	}

	internal static DataDimensionScale GetInstanceSpecificProxy(DataDimensionScale scale, DependencyObject instance)
	{
		scale.GuardParam("scale").NotNull();
		instance.GuardParam<DependencyObject>("instance").NotNull();
		return new InstanceDependentProxyImpl(scale, instance);
	}
}
