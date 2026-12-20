using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Linq.Expressions;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Data;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class DecomposeStep : PipelineStep
{
	private sealed class DecomposeInfo
	{
		public int Size { get; set; }

		public int PortIndex { get; set; }

		public int HelperIndex { get; set; }

		public Dictionary<PipelineSourcePort, IBuffer> PublishData { get; private set; }

		public DecomposeInfo()
		{
			PublishData = new Dictionary<PipelineSourcePort, IBuffer>();
		}
	}

	private sealed class ProcessDataSourcePort : FixedSourcePort
	{
		private static readonly IGenericMaker<Func<ProcessDataSourcePort, int, IBuffer>> _getFallbackDataMaker = GenericMemberUtility.CreateMethodMaker<ProcessDataSourcePort, int, IBuffer>(new Expression<Func<IBuffer>>[1]
		{
			() => GetFallbackData<double>(null, 0)
		});

		public DataDimensionSource Source { get; private set; }

		public DataDimensionArgs Args { get; private set; }

		public ProcessDataSourcePort(Type dataType, DecomposeStep step, int index, DataDimensionSource source, DataDimensionArgs args)
			: base(dataType, step, index, step.TargetPort)
		{
			Source = source;
			Args = args;
		}

		public IBuffer GetFallbackData(int size)
		{
			Func<ProcessDataSourcePort, int, IBuffer> func = _getFallbackDataMaker.Make(DataType);
			return func(this, size);
		}

		private static IBuffer GetFallbackData<TData>(ProcessDataSourcePort self, int size)
		{
			return self.Source.GetFallbackData<TData>(size, self.Args);
		}
	}

	private const string Level = "Level";

	private readonly List<PipelineSourcePort> _sourcePorts;

	private IList<IBuffer> _initialBuffers;

	private object _observer;

	public int IndexDataCount { get; private set; }

	public Trait DecomposeOption { get; private set; }

	public PipelineTargetPort TargetPort { get; private set; }

	public ReadOnlyCollection<PipelineSourcePort> SourcePorts { get; private set; }

	public ReadOnlyCollection<IDescriptorHelper> DecomposeHelpers { get; private set; }

	public DecomposeStep(object value, Trait decomposeOption)
		: base(PipelineStepKind.Neutral)
	{
		value.GuardParam("value").NotNull();
		DecomposeOption = decomposeOption;
		_sourcePorts = new List<PipelineSourcePort>();
		SourcePorts = _sourcePorts.ToReadOnlyCollection();
		TargetPort = new FixedTargetPort(value.GetType(), this, 0);
		List<IDescriptorHelper> list = new List<IDescriptorHelper>();
		IBuffer buffer = BufferExtensions.GetBuffer(value);
		_initialBuffers = RetrieveBuffers(buffer, list, InitializePortsAndDecomposeHelpers);
		DecomposeHelpers = list.ToArray().ToReadOnlyCollection();
	}

	public int AddSourcePort(Type dataType, DataDimensionSource source, DataDimensionArgs args)
	{
		dataType.GuardParam("dataType").NotNull();
		source.GuardParam("source").NotNull();
		args.GuardParam("args").NotNull();
		return AddSourcePortCore(dataType, source, args);
	}

	public IList<IBuffer> GetInitialBuffers()
	{
		return _initialBuffers.GetReadableBuffers();
	}

	public int GetBufferIndex(int portIndex)
	{
		int num = portIndex;
		for (int i = 0; i <= num && i < DecomposeHelpers.Count; i++)
		{
			IDescriptorHelper descriptorHelper = DecomposeHelpers[i];
			if (descriptorHelper != null)
			{
				num++;
			}
		}
		return num;
	}

	internal override void ReceiveData(ReceiveDataArgs receiveArgs)
	{
		IBuffer buffer = receiveArgs.Data.Values.Single();
		if (!_initialBuffers.Any((IBuffer b) => b.IsDisposed) && _initialBuffers.Count > 0)
		{
			IBuffer buffer2 = _initialBuffers[0];
			if (buffer.SequenceEqual(buffer2))
			{
				buffer.Dispose();
				buffer = buffer2;
			}
			else
			{
				DisposeInitialBuffers();
			}
		}
		DecomposeInfo decomposeInfo = new DecomposeInfo();
		VisitBuffers(buffer, decomposeInfo, DecomposeReceivedData);
		DisposeInitialBuffers();
		PublishData(decomposeInfo);
	}

	public override IEnumerable<PipelineTargetPort> GetTargetPorts()
	{
		yield return TargetPort;
	}

	public override IEnumerable<PipelineSourcePort> GetSourcePorts()
	{
		return _sourcePorts;
	}

	protected override void DisposeManagedResources()
	{
		base.DisposeManagedResources();
		DisposeInitialBuffers();
		DecomposeHelpers[0]?.UnregisterValueChangedHandler(OnObservedValueChanged, _observer);
	}

	private void DisposeInitialBuffers()
	{
		if (_initialBuffers.Count > 0)
		{
			_initialBuffers.DisposeAll();
			_initialBuffers = Default<IBuffer>.EmptyArray;
		}
	}

	private int AddSourcePortCore(Type dataType, DataDimensionSource source, DataDimensionArgs args)
	{
		ProcessDataSourcePort processDataSourcePort = new ProcessDataSourcePort(dataType, this, _sourcePorts.Count, source, args);
		_sourcePorts.Add(processDataSourcePort);
		return processDataSourcePort.Index;
	}

	private void PublishData(DecomposeInfo info)
	{
		while (info.PortIndex < _sourcePorts.Count)
		{
			ProcessDataSourcePort processDataSourcePort = _sourcePorts[info.PortIndex].AssertType<ProcessDataSourcePort>(new string[0]);
			info.PortIndex++;
			IBuffer fallbackData = processDataSourcePort.GetFallbackData(info.Size);
			info.PublishData.Add(processDataSourcePort, fallbackData);
		}
		PublishDataArgs publishArgs = new PublishDataArgs(info.PublishData);
		PublishData(publishArgs);
	}

	private void OnObservedValueChanged(object sender, ObservedValueChangedEventArgs e)
	{
		DecomposeInfo decomposeInfo = new DecomposeInfo();
		decomposeInfo.HelperIndex = 1;
		DecomposeInfo decomposeInfo2 = decomposeInfo;
		foreach (IBuffer buffer in e.Buffers)
		{
			VisitBuffers(buffer, decomposeInfo2, DecomposeReceivedData);
		}
		PublishData(decomposeInfo2);
	}

	private IList<IBuffer> InitializePortsAndDecomposeHelpers(IBuffer buffer, List<IDescriptorHelper> decomposeHelpers)
	{
		Type dataType = buffer.DataType;
		IDescriptorHelper helper = DescriptorHelper.GetHelper(dataType);
		decomposeHelpers.Add(helper);
		IList<IBuffer> result;
		if (helper != null)
		{
			NamedValueTrait level = new NamedValueTrait("Level", decomposeHelpers.Count);
			helper.Tag = level;
			IList<IBuffer> list = helper.DecomposeValues(buffer, DecomposeOption);
			list.ForEach((IBuffer b) =>
			{
				b.Traits.Add(level);
			});
			result = list.ToArray();
		}
		else
		{
			result = null;
			AddSourcePortCore(dataType, null, null);
			if (buffer.Traits.GetTraits<IndexBufferTrait>().Any())
			{
				IndexDataCount++;
			}
		}
		return result;
	}

	private IList<IBuffer> DecomposeReceivedData(IBuffer buffer, DecomposeInfo info)
	{
		IDescriptorHelper descriptorHelper = DecomposeHelpers[info.HelperIndex];
		info.HelperIndex++;
		if (info.HelperIndex == 1)
		{
			descriptorHelper.RegisterValueChangedHandler(buffer, DecomposeOption, OnObservedValueChanged, ref _observer);
		}
		if (descriptorHelper == null)
		{
			info.Size = buffer.Size;
			PipelineSourcePort key = _sourcePorts[info.PortIndex];
			info.PortIndex++;
			info.PublishData.Add(key, buffer.GetReadable());
			return null;
		}
		if (_initialBuffers.Count > 0)
		{
			NamedValueTrait level = descriptorHelper.Tag.AssertType<NamedValueTrait>(new string[0]);
			return _initialBuffers.Where((IBuffer b) => b.Traits.Contains(level)).ToArray();
		}
		return descriptorHelper.DecomposeValues(buffer, DecomposeOption);
	}

	private static List<IBuffer> RetrieveBuffers<TState>(IBuffer initialBuffer, TState state, Func<IBuffer, TState, IList<IBuffer>> decompose)
	{
		List<IBuffer> list = new List<IBuffer>();
		list.Add(initialBuffer);
		List<IBuffer> list2 = list;
		for (int i = 0; i < list2.Count; i++)
		{
			IBuffer arg = list2[i];
			IList<IBuffer> collection = decompose(arg, state) ?? ((IList<IBuffer>)Default<IBuffer>.EmptyArray);
			list2.InsertRange(i + 1, collection);
		}
		return list2;
	}

	private static void VisitBuffers<TState>(IBuffer initialBuffer, TState state, Func<IBuffer, TState, IList<IBuffer>> decompose)
	{
		List<IBuffer> collection = RetrieveBuffers(initialBuffer, state, decompose);
		collection.DisposeAll();
	}
}
