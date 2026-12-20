using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq.Expressions;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Data.Primitives;
using NationalInstruments.Restricted;

namespace NationalInstruments.Data;

public class SequenceBufferPool : BufferPool
{
	private sealed class ConstantDataStore<TData> : RawDataStore<TData>
	{
		private readonly int _size;

		private readonly TData _value;

		public override TData this[int index]
		{
			get
			{
				index.GuardParam("index").IndexInRange(_size);
				return _value;
			}
			set
			{
				throw ExceptionBuilderBase.NotSupported();
			}
		}

		public override int Size => _size;

		public override BufferPool BufferPool => Instance;

		public ConstantDataStore(int size, TData value)
		{
			_size = size;
			_value = value;
		}

		public override void AddReference()
		{
		}

		public override void RemoveReference()
		{
		}

		public override RawDataStore<TData> Copy()
		{
			return this;
		}

		public override int IndexOf(TData item)
		{
			if (!EqualityComparer<TData>.Default.Equals(item, _value))
			{
				return -1;
			}
			return 0;
		}

		protected override RawDataStore<TData> SliceCore(int startIndex, int length)
		{
			return new ConstantDataStore<TData>(length, _value);
		}

		public override RawDataStore<TResult> Transform<TResult>(Func<TData, TResult> transformer)
		{
			TResult value = transformer(_value);
			return new ConstantDataStore<TResult>(_size, value);
		}

		public override RawDataStore<TResult> TryTransform<TResult>(TryTransform<TData, TResult> transformer, TResult fallbackResult, IList<int> invalidSamples)
		{
			TResult result;
			if (invalidSamples.Count >= _size)
			{
				result = fallbackResult;
			}
			else if (!transformer(_value, out result))
			{
				result = default;
				for (int i = 0; i < _size; i++)
				{
					if (invalidSamples.Count >= i || invalidSamples[i] != i)
					{
						invalidSamples.Insert(i, i);
					}
				}
			}
			return new ConstantDataStore<TResult>(_size, result);
		}

		public override RawDataStore<TData> TryTransformInPlace(Func<TData, TData> transformer)
		{
			return Transform(transformer);
		}

		public override RawDataStore<TData> TryTransformInPlace(Func<TData, int, TData> transformer)
		{
			return Transform(transformer);
		}
	}

	private sealed class IntervalDataStore<TData, TIncrement, TOperations> : RawDataStore<TData> where TOperations : struct, IOpAddition<TData, TIncrement>, IOpAddition<TIncrement, TIncrement>, IOpScalarMultiplication<TIncrement>
	{
		private static readonly TOperations Ops = default;

		private readonly int _size;

		private readonly TData _value;

		private readonly TIncrement _increment;

		private readonly int _stride;

		private readonly int _indexOffset;

		public override TData this[int index]
		{
			get
			{
				index.GuardParam("index").IndexInRange(_size);
				int num = (index + _indexOffset) / _stride;
				TIncrement offset = Ops.Multiply(_increment, num);
				return Ops.Add(_value, offset);
			}
			set
			{
				throw ExceptionBuilderBase.NotSupported();
			}
		}

		public override int Size => _size;

		public override BufferPool BufferPool => Instance;

		public IntervalDataStore(int size, TData value, TIncrement increment, int stride)
			: this(size, value, increment, stride, 0)
		{
		}

		private IntervalDataStore(int size, TData value, TIncrement increment, int stride, int indexOffset)
		{
			_size = size;
			_value = value;
			_increment = increment;
			_stride = stride;
			_indexOffset = indexOffset;
		}

		public override void AddReference()
		{
		}

		public override void RemoveReference()
		{
		}

		public override RawDataStore<TData> Copy()
		{
			return this;
		}

		protected override RawDataStore<TData> SliceCore(int startIndex, int length)
		{
			return new IntervalDataStore<TData, TIncrement, TOperations>(length, _value, _increment, _stride, _indexOffset + startIndex);
		}

		public override RawDataStore<TResult> Transform<TResult>(Func<TData, TResult> transformer)
		{
			RawDataStore<TResult> rawDataStore = BufferPool.Default.GetRawDataStore<TResult>(_size);
			int num = -_indexOffset;
			TIncrement val = _increment;
			for (int i = num; i < _size; i += _stride)
			{
				if (i + _stride > 0)
				{
					TData arg = ((i == num) ? _value : Ops.Add(_value, val));
					TResult value = transformer(arg);
					int num2 = Math.Max(0, i);
					int num3 = Math.Min(_size, i + _stride);
					for (int j = num2; j < num3; j++)
					{
						rawDataStore[j] = value;
					}
				}
				if (i != num)
				{
					val = Ops.Add(val, _increment);
				}
			}
			return rawDataStore;
		}

		public override RawDataStore<TResult> Transform<TResult>(Func<TData, int, TResult> transformer)
		{
			RawDataStore<TResult> rawDataStore = BufferPool.Default.GetRawDataStore<TResult>(_size);
			int num = -_indexOffset;
			TIncrement val = _increment;
			for (int i = num; i < _size; i += _stride)
			{
				if (i + _stride > 0)
				{
					TData arg = ((i == num) ? _value : Ops.Add(_value, val));
					int num2 = Math.Max(0, i);
					int num3 = Math.Min(_size, i + _stride);
					for (int j = num2; j < num3; j++)
					{
						rawDataStore[j] = transformer(arg, j);
					}
				}
				if (i != num)
				{
					val = Ops.Add(val, _increment);
				}
			}
			return rawDataStore;
		}

		public override RawDataStore<TResult> TryTransform<TResult>(TryTransform<TData, TResult> transformer, TResult fallbackResult, IList<int> invalidSamples)
		{
			RawDataStore<TResult> rawDataStore = BufferPool.Default.GetRawDataStore<TResult>(_size);
			int index = -1;
			List<int> list = new List<int>(_stride);
			int nextIndexValue = invalidSamples.GetNextIndexValue(ref index);
			int num = -_indexOffset;
			TIncrement val = _increment;
			for (int i = num; i < _size; i += _stride)
			{
				int num2 = Math.Min(_size, i + _stride);
				while (nextIndexValue >= 0 && nextIndexValue < num2)
				{
					list.Add(nextIndexValue);
					rawDataStore[nextIndexValue] = fallbackResult;
					nextIndexValue = invalidSamples.GetNextIndexValue(ref index);
				}
				if (num2 > 0 && list.Count != _stride)
				{
					TData value = ((i == num) ? _value : Ops.Add(_value, val));
					bool flag = transformer(value, out var result);
					int num3 = Math.Max(0, i);
					for (int j = num3; j < num2; j++)
					{
						if (flag && !list.Contains(j))
						{
							rawDataStore[j] = result;
						}
						else if (!flag)
						{
							rawDataStore[j] = fallbackResult;
							while (index > 0 && invalidSamples[index - 1] > j)
							{
								index--;
							}
							if (index == invalidSamples.Count || invalidSamples[index] != j)
							{
								invalidSamples.Insert(index, j);
							}
							index++;
						}
					}
				}
				list.Clear();
				if (i != num)
				{
					val = Ops.Add(val, _increment);
				}
			}
			return rawDataStore;
		}

		public override RawDataStore<TData> TryTransformInPlace(Func<TData, TData> transformer)
		{
			return Transform(transformer);
		}

		public override RawDataStore<TData> TryTransformInPlace(Func<TData, int, TData> transformer)
		{
			return Transform(transformer);
		}
	}

	private static readonly SequenceBufferPool Instance = new SequenceBufferPool();

	private static readonly IGenericMaker<Func<int, Unit, object, object, int, IBuffer>> _createIntervalBufferMaker = GenericMemberUtility.CreateMethodMaker<int, Unit, object, object, int, IBuffer>(new Expression<Func<IBuffer>>[1]
	{
		() => CreateIntervalBuffer<double, double, DoubleDescriptor>(0, null, 0.0, 0.0, 0)
	});

	public static Buffer<TData> CreateConstantBuffer<TData>(int size, Unit unit, TData value)
	{
		ConstantDataStore<TData> dataStore = new ConstantDataStore<TData>(size, value);
		Buffer<TData> buffer = Instance.CreateBuffer(dataStore, unit);
		buffer.Traits.Add(MonotonicityTrait.StreamIncreasing);
		return buffer;
	}

	public static Buffer<int> CreateIntervalBuffer(int size, Unit unit, int value, int increment)
	{
		return TryCreateIntervalBuffer(size, unit, value, increment);
	}

	public static Buffer<int> CreateIntervalBuffer(int size, Unit unit, int value, int increment, int stride)
	{
		return TryCreateIntervalBuffer(size, unit, value, increment, stride);
	}

	public static Buffer<double> CreateIntervalBuffer(int size, Unit unit, double value, double increment)
	{
		return TryCreateIntervalBuffer(size, unit, value, increment);
	}

	public static Buffer<double> CreateIntervalBuffer(int size, Unit unit, double value, double increment, int stride)
	{
		return TryCreateIntervalBuffer(size, unit, value, increment, stride);
	}

	public static Buffer<DateTime> CreateIntervalBuffer(int size, Unit unit, DateTime value, TimeSpan increment)
	{
		return TryCreateIntervalBuffer(size, unit, value, increment);
	}

	public static Buffer<DateTime> CreateIntervalBuffer(int size, Unit unit, DateTime value, TimeSpan increment, int stride)
	{
		return TryCreateIntervalBuffer(size, unit, value, increment, stride);
	}

	public static Buffer<TData> TryCreateIntervalBuffer<TData, TIncrement>(int size, Unit unit, TData value, TIncrement increment)
	{
		return TryCreateIntervalBuffer(size, unit, value, increment, 1);
	}

	public static Buffer<TData> TryCreateIntervalBuffer<TData, TIncrement>(int size, Unit unit, TData value, TIncrement increment, int stride)
	{
		Func<int, Unit, object, object, int, IBuffer> func = _createIntervalBufferMaker.Make(typeof(TData), typeof(TIncrement));
		if (func == null)
		{
			return null;
		}
		IBuffer value2 = func(size, unit, value, increment, stride);
		return value2.AssertType<Buffer<TData>>(new string[0]);
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static Buffer<TData> CreateIntervalBuffer<TData, TIncrement, TOperations>(int size, Unit unit, TData value, TIncrement increment, int stride) where TOperations : struct, IOpAddition<TData, TIncrement>, IOpAddition<TIncrement, TIncrement>, IOpScalarMultiplication<TIncrement>
	{
		size.GuardParam("size").NonNegative();
		stride.GuardParam("stride").IsInRange(stride > 0, "Value must be greater than zero.", new object[0]);
		if (size == 0)
		{
			return BufferPool.GetEmptyBuffer<TData>();
		}
		Trait trait = ((!((object)default(TOperations) is IOpSigned<TIncrement> opSigned) || opSigned.Sign(increment) >= 0) ? MonotonicityTrait.StreamIncreasing : MonotonicityTrait.StreamDecreasing);
		Trait trait2 = new NamedValueTrait("Interval", increment);
		IntervalDataStore<TData, TIncrement, TOperations> dataStore = new IntervalDataStore<TData, TIncrement, TOperations>(size, value, increment, stride);
		Buffer<TData> buffer = Instance.CreateBuffer(dataStore, unit);
		buffer.Traits.Add(trait);
		buffer.Traits.Add(trait2);
		if (stride > 1)
		{
			buffer.Traits.Add(new NamedValueTrait("Stride", stride));
		}
		return buffer;
	}

	private SequenceBufferPool()
	{
	}
}
