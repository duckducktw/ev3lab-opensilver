using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Controls.Rendering;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Internal;

internal sealed class SynchronizerStep : PipelineStep
{
	private readonly ExpandablePortCollection _ports;

	private Dictionary<PipelineSourcePort, IBuffer> _data = new Dictionary<PipelineSourcePort, IBuffer>();

	public ExpandablePortCollection Ports => _ports;

	public SynchronizerStep()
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

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Controls.Rendering.RelativeDataCollection", Justification = "TODO")]
	internal override void ReceiveData(ReceiveDataArgs receiveArgs)
	{
		foreach (KeyValuePair<PipelineTargetPort, IBuffer> datum in receiveArgs.Data)
		{
			FixedTargetPort fixedTargetPort = datum.Key as FixedTargetPort;
			int index = fixedTargetPort.Index;
			PipelineSourcePort item = Ports[index].Item2;
			_data[item] = datum.Value;
		}
		if (_data.Count == Ports.CurrentCount)
		{
			PublishDataArgs publishArgs = new PublishDataArgs(_data);
			receiveArgs.Data.Values.Cast<Buffer<double>>();
			IEnumerable<Buffer<double>> data = _data.Values.Select((IBuffer val) => ((Buffer<double>)val).GetReadable());
			new RelativeDataCollection(data);
			_data.Clear();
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
