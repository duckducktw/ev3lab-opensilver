using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal abstract class PreCullStep : PipelineStep
{
	private sealed class OutOfRangePreCullStep<TData, TMapper, TOperations> : PreCullStep where TMapper : IRangeDataMapper<TData> where TOperations : struct, IOpComparison<TData>
	{
		private enum DataLocation
		{
			Mixed,
			AllAboveRange,
			AllBelowRange
		}

		private static readonly TOperations _ops = default;

		private readonly TMapper _dataMapper;

		public OutOfRangePreCullStep(int dimensions, TMapper dataMapper, int[] coordinateBufferIndices)
			: base(dimensions, coordinateBufferIndices)
		{
			_dataMapper = dataMapper;
		}

		internal override void ReceiveData(ReceiveDataArgs receiveArgs)
		{
			IDictionary<PipelineTargetPort, IBuffer> data = receiveArgs.Data;
			Range<TData> range = _dataMapper.Range;
			TraitQueryOptions traitQueryOptions = new TraitQueryOptions();
			traitQueryOptions.TraitType = typeof(ExtremeSamplesTrait);
			traitQueryOptions.Scope = TraitScope.BufferScope;
			traitQueryOptions.ScopeComparison = ScopeComparison.Equals;
			TraitQueryOptions query = traitQueryOptions;
			int num = 0;
			DataLocation dataLocation = DataLocation.Mixed;
			FixedTargetPort[] bufferPorts = _bufferPorts;
			foreach (PipelineTargetPort key in bufferPorts)
			{
				Buffer<TData> buffer = data[key].AssertType<Buffer<TData>>(new string[0]);
				num = buffer.Size;
				ExtremeSamplesTrait extremeSamplesTrait = buffer.Traits.GetTraits(query).FirstOrDefault().AssertTypeOrNull<ExtremeSamplesTrait>(new string[0]);
				bool flag;
				bool flag2;
				if (extremeSamplesTrait == null)
				{
					flag = false;
					flag2 = false;
				}
				else
				{
					int index = extremeSamplesTrait.MinimumIndices.FirstOrDefault();
					int index2 = extremeSamplesTrait.MaximumIndices.FirstOrDefault();
					TData left = buffer[index];
					TData left2 = buffer[index2];
					flag = _ops.Compare(left, range.Maximum) > 0;
					flag2 = _ops.Compare(left2, range.Minimum) < 0;
				}
				if (flag && (dataLocation == DataLocation.Mixed || dataLocation == DataLocation.AllAboveRange))
				{
					dataLocation = DataLocation.AllAboveRange;
					continue;
				}
				if (flag2 && (dataLocation == DataLocation.Mixed || dataLocation == DataLocation.AllBelowRange))
				{
					dataLocation = DataLocation.AllBelowRange;
					continue;
				}
				dataLocation = DataLocation.Mixed;
				break;
			}
			int lastVisibleIndex = ((dataLocation == DataLocation.Mixed) ? num : (-1));
			PublishData(data, 0, lastVisibleIndex, num);
		}
	}

	private sealed class BinarySearchPreCullStep<TData, TMapper, TOperations> : PreCullStep where TMapper : IRangeDataMapper<TData> where TOperations : struct, IOpComparison<TData>
	{
		private static readonly TOperations _ops = default;

		private readonly TMapper _dataMapper;

		public BinarySearchPreCullStep(int dimensions, TMapper dataMapper, int monotonicBufferIndex)
			: base(dimensions, monotonicBufferIndex)
		{
			_dataMapper = dataMapper;
		}

		internal override void ReceiveData(ReceiveDataArgs receiveArgs)
		{
			PipelineTargetPort key = _bufferPorts[0];
			Buffer<TData> buffer = receiveArgs.Data[key].AssertType<Buffer<TData>>(new string[0]);
			Range<TData> range = _dataMapper.Range;
			int num = buffer.BinarySearch(range.Minimum, _ops, out var index);
			int num2 = buffer.BinarySearch(range.Maximum, _ops, out var index2);
			if (index > index2)
			{
				int num3 = index;
				index = index2;
				index2 = num3;
				num3 = num;
				num = num2;
				index2 = num3;
			}
			PublishData(receiveArgs.Data, index, index2 + num2 - 1, buffer.Size);
		}
	}

	private sealed class LinearSearchPreCullStep<TData> : PreCullStep
	{
		private readonly IDataMapper<TData> _dataMapper;

		public LinearSearchPreCullStep(int dimensions, IDataMapper<TData> dataMapper, int monotonicBufferIndex)
			: base(dimensions, monotonicBufferIndex)
		{
			_dataMapper = dataMapper;
		}

		internal override void ReceiveData(ReceiveDataArgs receiveArgs)
		{
			PipelineTargetPort key = _bufferPorts[0];
			Buffer<TData> buffer = receiveArgs.Data[key].AssertType<Buffer<TData>>(new string[0]);
			int i;
			for (i = 0; i < buffer.Size && !_dataMapper.Contains(buffer[i]); i++)
			{
			}
			int num = buffer.Size - 1;
			while (num > i && !_dataMapper.Contains(buffer[num]))
			{
				num--;
			}
			PublishData(receiveArgs.Data, i, num, buffer.Size);
		}
	}

	private static IGenericMaker<Func<int, IDataMapper, int[], PreCullStep>> _outOfRangePreCullStepMaker;

	private static IGenericMaker<Func<int, IDataMapper, int, PreCullStep>> _monotonicPreCullStepMaker;

	private readonly ReadOnlyCollection<PipelineTargetPort> _targetPorts;

	private readonly ReadOnlyCollection<PipelineSourcePort> _sourcePorts;

	private readonly FixedTargetPort[] _bufferPorts;

	public ReadOnlyCollection<PipelineTargetPort> TargetPorts => _targetPorts;

	public ReadOnlyCollection<PipelineSourcePort> SourcePorts => _sourcePorts;

	public IEnumerable<int> BufferIndices => _bufferPorts.Select((FixedTargetPort p) => p.Index);

	protected PreCullStep(int dimensions, params int[] bufferIndices)
		: base(PipelineStepKind.Neutral)
	{
		PipelineTargetPort[] array = new PipelineTargetPort[dimensions];
		PipelineSourcePort[] array2 = new PipelineSourcePort[dimensions];
		for (int i = 0; i < dimensions; i++)
		{
			array[i] = new FixedTargetPort(typeof(object), this, i);
			array2[i] = new FixedSourcePort(typeof(object), this, i, array[i]);
		}
		_targetPorts = array.ToReadOnlyCollection();
		_sourcePorts = array2.ToReadOnlyCollection();
		_bufferPorts = new FixedTargetPort[bufferIndices.Length];
		for (int j = 0; j < bufferIndices.Length; j++)
		{
			int num = bufferIndices[j];
			_bufferPorts[j] = array[num].AssertType<FixedTargetPort>(new string[0]);
		}
	}

	public override IEnumerable<PipelineTargetPort> GetTargetPorts()
	{
		return TargetPorts;
	}

	public override IEnumerable<PipelineSourcePort> GetSourcePorts()
	{
		return SourcePorts;
	}

	public static void Connect(PreCullStep source, PreCullStep target)
	{
		for (int i = 0; i < source.SourcePorts.Count; i++)
		{
			PipelineSourcePort source2 = source.SourcePorts[i];
			PipelineTargetPort pipelineTargetPort = target.TargetPorts[i];
			pipelineTargetPort.Connect(source2);
		}
	}

	public static PreCullStep CreateOutOfRangePreCullStep(int dimensions, IDataMapper dataMapper, IEnumerable<int> coordinateBufferIndices)
	{
		if (_outOfRangePreCullStepMaker == null)
		{
			_outOfRangePreCullStepMaker = GenericMemberUtility.CreateTypeMaker<int, IDataMapper, int[], PreCullStep>(new Type[1] { typeof(OutOfRangePreCullStep<, , >) });
		}
		dataMapper = Proxy.Unwrap(dataMapper);
		return _outOfRangePreCullStepMaker.Make(dataMapper.DataType, dataMapper.GetType())?.Invoke(dimensions, dataMapper, coordinateBufferIndices.ToArray());
	}

	public static PreCullStep CreateMonotonicPreCullStep(int dimensions, IDataMapper dataMapper, int monotonicBufferIndex)
	{
		if (_monotonicPreCullStepMaker == null)
		{
			_monotonicPreCullStepMaker = GenericMemberUtility.CreateTypeMaker<int, IDataMapper, int, PreCullStep>(new Type[2]
			{
				typeof(BinarySearchPreCullStep<, , >),
				typeof(LinearSearchPreCullStep<>)
			});
		}
		dataMapper = Proxy.Unwrap(dataMapper);
		Func<int, IDataMapper, int, PreCullStep> func = _monotonicPreCullStepMaker.Make(dataMapper.DataType, dataMapper.GetType());
		return func(dimensions, dataMapper, monotonicBufferIndex);
	}

	protected void PublishData(IDictionary<PipelineTargetPort, IBuffer> data, int firstVisibleIndex, int lastVisibleIndex, int size)
	{
		int num;
		int length;
		if (firstVisibleIndex > lastVisibleIndex)
		{
			num = 0;
			length = 0;
		}
		else
		{
			num = Math.Max(0, firstVisibleIndex - 1);
			length = Math.Min(size, lastVisibleIndex + 1) - num;
		}
		int count = SourcePorts.Count;
		Dictionary<PipelineSourcePort, IBuffer> dictionary = new Dictionary<PipelineSourcePort, IBuffer>(count);
		for (int i = 0; i < count; i++)
		{
			PipelineTargetPort key = TargetPorts[i];
			PipelineSourcePort key2 = SourcePorts[i];
			IBuffer buffer = data[key];
			IBuffer value = buffer.Slice(num, length);
			dictionary.Add(key2, value);
		}
		PublishData(new PublishDataArgs(dictionary));
	}
}
