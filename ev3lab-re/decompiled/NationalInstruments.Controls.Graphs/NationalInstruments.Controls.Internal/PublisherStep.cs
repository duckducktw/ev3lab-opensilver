using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Internal;

internal sealed class PublisherStep : PipelineStep
{
	private readonly ExpandablePortCollection _ports;

	private readonly int _plotIndex;

	private Action<int, RelativeDataCollection> _receiveDataFunc;

	public ExpandablePortCollection Ports => _ports;

	public PublisherStep(int plotIndex, Action<int, RelativeDataCollection> func)
		: base(PipelineStepKind.Target)
	{
		_ports = new ExpandablePortCollection(CreatePorts);
		_plotIndex = plotIndex;
		_receiveDataFunc = func;
	}

	public override IEnumerable<PipelineTargetPort> GetTargetPorts()
	{
		return Ports.GetTargetPorts();
	}

	public override IEnumerable<PipelineSourcePort> GetSourcePorts()
	{
		return Ports.GetSourcePorts();
	}

	internal override void ReceiveData(ReceiveDataArgs receiveArgs)
	{
		IEnumerable<Buffer<double>> data = from kvp in receiveArgs.Data
			orderby kvp.Key.AssertType<FixedTargetPort>(new string[0]).Index
			select kvp.Value.AssertType<Buffer<double>>(new string[0]);
		RelativeDataCollection arg = new RelativeDataCollection(data);
		_receiveDataFunc(_plotIndex, arg);
	}

	private Pair<PipelineTargetPort, PipelineSourcePort> CreatePorts(int index)
	{
		PipelineTargetPort pipelineTargetPort = new FixedTargetPort(typeof(object), this, index);
		PipelineSourcePort item = new FixedSourcePort(typeof(object), this, index, pipelineTargetPort);
		return Pair.Create(pipelineTargetPort, item);
	}
}
