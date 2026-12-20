using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal sealed class InputStep : PipelineStep
{
	private readonly ReadOnlyCollection<PipelineSourcePort> _sourcePorts;

	public ReadOnlyCollection<PipelineSourcePort> SourcePorts => _sourcePorts;

	public InputStep(int dimensions)
		: base(PipelineStepKind.Source)
	{
		PipelineSourcePort[] array = new PipelineSourcePort[dimensions];
		for (int i = 0; i < dimensions; i++)
		{
			array[i] = new FixedSourcePort(typeof(object), this, i, new PipelineTargetPort[0]);
		}
		_sourcePorts = array.ToReadOnlyCollection();
	}

	public void ReceiveData(IList<IBuffer> data)
	{
		IEnumerable<KeyValuePair<PipelineSourcePort, IBuffer>> data2 = SourcePorts.Select((PipelineSourcePort port, int index) => Pair.CreateDictionary(port, data[index]));
		PublishDataArgs publishArgs = new PublishDataArgs(data2);
		PublishData(publishArgs);
	}

	public override IEnumerable<PipelineTargetPort> GetTargetPorts()
	{
		yield break;
	}

	public override IEnumerable<PipelineSourcePort> GetSourcePorts()
	{
		return SourcePorts;
	}

	internal override void ReceiveData(ReceiveDataArgs receiveArgs)
	{
		throw new NotImplementedException();
	}
}
