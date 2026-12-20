using System;
using System.Collections.ObjectModel;
using System.Linq.Expressions;
using System.Threading;
using NationalInstruments.Controls.Data;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

public static class Proxy
{
	private sealed class DataMapperProxy<TData> : IDataMapperProxy<TData>, IProxy<IDataMapper<TData>>, IProxy<IDataMapper>, IDataMapper<TData>, IDataMapper
	{
		private IDataMapper<TData> _value;

		public bool CanUpdate => true;

		public IDataMapper<TData> DataMapper => _value;

		public IDataMapper<TData> Value => _value;

		IDataMapper IProxy<IDataMapper>.Value => _value;

		public Type DataType => typeof(TData);

		public IDataTypeDescriptor<TData> Descriptor => Value.Descriptor;

		public event EventHandler<DataMapperChangedEventArgs> DataMapperChanged;

		public DataMapperProxy(IDataMapper<TData> value)
		{
			Update(value);
		}

		public void Update(IDataMapper<TData> value)
		{
			value.GuardParam("value").NotNull();
			if (!object.ReferenceEquals(value, _value))
			{
				_value.IfNotNull((IDataMapper<TData> i) =>
				{
					i.DataMapperChanged -= OnInnerChanged;
				});
				_value = value;
				_value.DataMapperChanged += OnInnerChanged;
				DataMapperChangedEventArgs e = new DataMapperChangedEventArgs("Update");
				OnDataMapperChanged(e);
			}
		}

		void IProxy<IDataMapper>.Update(IDataMapper value)
		{
			IDataMapper<TData> value2 = value.GuardParam("value").NotNull().Is<IDataMapper<TData>>()
				.Value;
			Update(value2);
		}

		public override string ToString()
		{
			return "Proxy" + Value.ToString();
		}

		private void OnInnerChanged(object sender, DataMapperChangedEventArgs e)
		{
			OnDataMapperChanged(e);
		}

		private void OnDataMapperChanged(DataMapperChangedEventArgs e)
		{
			EventHandler<DataMapperChangedEventArgs> eventHandler = Interlocked.CompareExchange(ref DataMapperChanged, null, null);
			if (!object.ReferenceEquals(eventHandler, null))
			{
				eventHandler(this, e);
			}
		}

		public void Transform(double panFactor, double zoomFactor)
		{
			Value.Transform(panFactor, zoomFactor);
		}

		public bool Contains(TData value)
		{
			return Value.Contains(value);
		}

		public void AdjustRange(BufferCollection<TData> data)
		{
			Value.AdjustRange(data);
		}

		public Buffer<double> Map(Buffer<TData> values)
		{
			return Value.Map(values);
		}

		public double Map(TData value)
		{
			return Value.Map(value);
		}

		public Buffer<TData> InverseMap(Buffer<double> relativeValues, Unit unit)
		{
			return Value.InverseMap(relativeValues, unit);
		}

		public bool TryInverseMap(double relativeValue, out TData value)
		{
			return Value.TryInverseMap(relativeValue, out value);
		}
	}

	private static readonly IGenericMaker<Func<object, object>> _weakUnwrapMaker = GenericMemberUtility.CreateMethodMaker<object, object>(new Expression<Func<object>>[1]
	{
		() => WeakUnwrap<object>(null)
	});

	public static T Unwrap<T>(T item) where T : class
	{
		item.GuardParam("item").NotNull();
		if (item is IProxy<T> proxy)
		{
			return proxy.Value;
		}
		return item;
	}

	public static T UnwrapTo<T>(object item) where T : class
	{
		item.GuardParam("item").NotNull();
		ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments = GenericMemberUtility.GetAssignedTypeArguments(typeof(IProxy<>), item.GetType());
		object variableValue;
		if (assignedTypeArguments.Count > 0)
		{
			Type type = assignedTypeArguments[assignedTypeArguments.Count - 1].Assignments[0];
			Func<object, object> func = _weakUnwrapMaker.Make(type);
			variableValue = func(item);
		}
		else
		{
			variableValue = item;
		}
		return variableValue.GuardValue("result").Is<T>().Value;
	}

	public static bool TryUnwrapTo<T>(object item, out T result) where T : class
	{
		if (object.ReferenceEquals(item, null))
		{
			result = null;
			return false;
		}
		ReadOnlyCollection<TypeArgumentAssignments> assignedTypeArguments = GenericMemberUtility.GetAssignedTypeArguments(typeof(IProxy<>), item.GetType());
		object obj;
		if (assignedTypeArguments.Count > 0)
		{
			Type type = assignedTypeArguments[assignedTypeArguments.Count - 1].Assignments[0];
			Func<object, object> func = _weakUnwrapMaker.Make(type);
			obj = func(item);
		}
		else
		{
			obj = item;
		}
		result = obj as T;
		return result != null;
	}

	public static void Update<T>(T proxy, T value) where T : class
	{
		IProxy<T> value2 = proxy.GuardParam("proxy").NotNull().Is<IProxy<T>>()
			.Value;
		value2.Update(value);
	}

	public static IDataMapperProxy<TData> Create<TData>(IDataMapper<TData> value)
	{
		return new DataMapperProxy<TData>(value);
	}

	private static object WeakUnwrap<T>(IProxy<T> proxy) where T : class
	{
		return proxy.Value;
	}
}
