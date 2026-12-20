using System.Collections.Generic;
using NationalInstruments.Controls.Data.Internal;

namespace NationalInstruments.Controls.Internal;

internal abstract class AdjusterStep : PipelineStep
{
	private readonly ExpandablePortCollection _ports;

	public ExpandablePortCollection Ports => _ports;

	protected AdjusterStep()
		: base(PipelineStepKind.Neutral)
	{
		_ports = new ExpandablePortCollection(CreatePorts);
	}

	public override IEnumerable<PipelineTargetPort> GetTargetPorts()
	{
		return Ports.GetTargetPorts();
	}

	public override IEnumerable<PipelineSourcePort> GetSourcePorts()
	{
		return Ports.GetSourcePorts();
	}

	private Pair<PipelineTargetPort, PipelineSourcePort> CreatePorts(int index)
	{
		PipelineTargetPort item = new FixedTargetPort(typeof(object), this, index);
		PipelineSourcePort item2 = new FixedSourcePort(typeof(object), this, index, new PipelineTargetPort[0]);
		return Pair.Create(item, item2);
	}
}
