using System;
using System.Collections.Generic;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Data;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Internal;

internal class BeginPipelineStep : PipelineStep
{
	private readonly PipelineSourcePort _sourcePort;

	public PipelineSourcePort SourcePort => _sourcePort;

	public BeginPipelineStep(Type dataType)
		: base(PipelineStepKind.Source)
	{
		_sourcePort = new FixedSourcePort(dataType, this, 0, new PipelineTargetPort[0]);
	}

	public void ReceiveValue(object value)
	{
		IBuffer buffer = BufferExtensions.GetBuffer(value);
		PublishDataArgs publishArgs = new PublishDataArgs(Pair.CreateDictionary(_sourcePort, buffer));
		PublishData(publishArgs);
	}

	public override IEnumerable<PipelineTargetPort> GetTargetPorts()
	{
		yield break;
	}

	public override IEnumerable<PipelineSourcePort> GetSourcePorts()
	{
		yield return SourcePort;
	}

	internal override void ReceiveData(ReceiveDataArgs receiveArgs)
	{
		throw ExceptionBuilderBase.NotSupported();
	}
}
