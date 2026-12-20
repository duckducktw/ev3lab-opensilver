using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal static class DescriptorHelper
{
	private sealed class MultiDimensionalImpl<TData, TOperations> : IDescriptorHelper where TOperations : struct, IDataTypeDescriptor<TData>, IOpMultiDimensional<TData>
	{
		private static readonly TOperations _ops = default;

		public Type DataType => typeof(TData);

		public bool IsMultiSample => false;

		public bool IsObservable => false;

		public object Tag { get; set; }

		public ReadOnlyCollection<Type> GetDimensionDataTypes(object value, Trait decomposeOption)
		{
			TData value2 = value.AssertType<TData>(new string[0]);
			return _ops.GetDimensionDataTypes(value2, decomposeOption);
		}

		public IList<IBuffer> DecomposeValues(IBuffer values, Trait decomposeOption)
		{
			Buffer<TData> values2 = values.AssertType<Buffer<TData>>(new string[0]);
			return _ops.DecomposeValues(values2, decomposeOption);
		}

		public IList<IBuffer> Decompose(object value, Trait decomposeOption)
		{
			TData val = value.AssertType<TData>(new string[0]);
			Buffer<TData> values = new TData[1] { val }.ToBuffer();
			return DecomposeValues(values, decomposeOption);
		}

		public void RegisterValueChangedHandler(object value, Trait decomposeOption, EventHandler<ObservedValueChangedEventArgs> handler, ref object observer)
		{
		}

		public void RegisterValueChangedHandler(IBuffer values, Trait decomposeOption, EventHandler<ObservedValueChangedEventArgs> handler, ref object observer)
		{
		}

		public void UnregisterValueChangedHandler(EventHandler<ObservedValueChangedEventArgs> handler, object observer)
		{
		}
	}

	private sealed class MultiSampleImpl<TData, TOperations> : IDescriptorHelper where TOperations : struct, IDataTypeDescriptor<TData>, IOpMultiSample<TData>
	{
		private static readonly TOperations _ops = default;

		private static readonly IOpObservable<TData> _opObservable = _ops as IOpObservable<TData>;

		public Type DataType => typeof(TData);

		public bool IsMultiSample => true;

		public bool IsObservable => _opObservable != null;

		public object Tag { get; set; }

		public ReadOnlyCollection<Type> GetDimensionDataTypes(object value, Trait decomposeOption)
		{
			TData value2 = value.AssertType<TData>(new string[0]);
			return _ops.GetDimensionDataTypes(value2, decomposeOption);
		}

		public IList<IBuffer> DecomposeValues(IBuffer values, Trait decomposeOption)
		{
			Buffer<TData> buffer = values.AssertType<Buffer<TData>>(new string[0]);
			LazyMap<int, List<IBuffer>> lazyMap = new LazyMap<int, List<IBuffer>>((int _) => new List<IBuffer>());
			int num = Math.Max(1, buffer.Size);
			for (int num2 = 0; num2 < num; num2++)
			{
				TData value = ((num2 < buffer.Size) ? buffer[num2] : _ops.GetDefaultValue());
				IList<IBuffer> list = _ops.Decompose(value, decomposeOption);
				for (int num3 = 0; num3 < list.Count; num3++)
				{
					lazyMap[num3].Add(list[num3]);
				}
			}
			IBuffer[] array = new IBuffer[lazyMap.CurrentCount];
			for (int num4 = 0; num4 < array.Length; num4++)
			{
				List<IBuffer> buffers = lazyMap[num4];
				array[num4] = buffers.JoinBuffers();
			}
			return array;
		}

		public IList<IBuffer> Decompose(object value, Trait decomposeOption)
		{
			TData value2 = value.AssertType<TData>(new string[0]);
			return _ops.Decompose(value2, decomposeOption);
		}

		public void RegisterValueChangedHandler(object value, Trait decomposeOption, EventHandler<ObservedValueChangedEventArgs> handler, ref object observer)
		{
			TData val = value.AssertType<TData>(new string[0]);
			IValueObserver<TData> valueObserver = observer as IValueObserver<TData>;
			if (valueObserver != null)
			{
				valueObserver.ObservedValue = val;
			}
			else
			{
				UnregisterValueChangedHandler(handler, observer);
				if (IsObservable)
				{
					valueObserver = _opObservable.GetValueObserver(val, decomposeOption);
					valueObserver.ObservedValueChanged += handler;
				}
			}
			observer = valueObserver;
		}

		public void RegisterValueChangedHandler(IBuffer values, Trait decomposeOption, EventHandler<ObservedValueChangedEventArgs> handler, ref object observer)
		{
			Buffer<TData> source = values.AssertType<Buffer<TData>>(new string[0]);
			RegisterValueChangedHandler(source.Single(), decomposeOption, handler, ref observer);
		}

		public void UnregisterValueChangedHandler(EventHandler<ObservedValueChangedEventArgs> handler, object observer)
		{
			if (observer is IValueObserver<TData> valueObserver)
			{
				valueObserver.ObservedValueChanged -= handler;
				valueObserver.ObservedValue = default;
			}
		}
	}

	private static readonly IGenericMaker<Func<IDescriptorHelper>> _descriptorHelperMaker = GenericMemberUtility.CreateTypeMaker<IDescriptorHelper>(new Type[2]
	{
		typeof(MultiDimensionalImpl<, >),
		typeof(MultiSampleImpl<, >)
	});

	public static IDescriptorHelper GetHelper(Type dataType)
	{
		return _descriptorHelperMaker.Make(dataType)?.Invoke();
	}
}
