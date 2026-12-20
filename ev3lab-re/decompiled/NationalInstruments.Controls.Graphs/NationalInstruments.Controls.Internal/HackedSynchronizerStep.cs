using System.Collections.Generic;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Internal;

internal sealed class HackedSynchronizerStep : PipelineStep
{
	private readonly ExpandablePortCollection _ports;

	private readonly DataSynchronizer _synchronizer;

	public ExpandablePortCollection Ports => _ports;

	public HackedSynchronizerStep()
		: base(PipelineStepKind.Neutral)
	{
		_ports = new ExpandablePortCollection(CreatePorts);
		_synchronizer = new DataSynchronizer(_ports);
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
		IDictionary<PipelineSourcePort, IBuffer> dictionary = _synchronizer.Receive(receiveArgs.Data);
		if (dictionary != null)
		{
			PublishDataArgs publishArgs = new PublishDataArgs(dictionary);
			PublishData(publishArgs);
		}
	}

	private Pair<PipelineTargetPort, PipelineSourcePort> CreatePorts(int index)
	{
		PipelineTargetPort pipelineTargetPort = new FixedTargetPort(typeof(object), this, index);
		PipelineSourcePort item = new FixedSourcePort(typeof(object), this, index, pipelineTargetPort);
		return Pair.Create(pipelineTargetPort, item);
	}
}
