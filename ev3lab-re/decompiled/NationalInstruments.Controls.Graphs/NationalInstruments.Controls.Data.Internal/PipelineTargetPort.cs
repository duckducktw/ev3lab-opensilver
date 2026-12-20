using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data.Internal;

internal abstract class PipelineTargetPort(Type dataType, PipelineStep step) : PipelinePort(dataType, step)
{
	private readonly List<PipelineSourcePort> _sources = new List<PipelineSourcePort>();

	public IEnumerable<PipelineSourcePort> Sources => _sources.WrapEnumerable();

	public sealed override bool IsConnected => _sources.Count > 0;

	public void Connect(PipelineSourcePort source)
	{
		source.GuardParam("source").NotNull().IsValid();
		this.GuardValue("target").IsValid().Satisfies(Sources.All((PipelineSourcePort s) => s.Step != source.Step), "Port is already connected to step.", new object[0]);
		Pipeline.GuardConnectionIsCycleFree(this, source);
		_sources.Add(source);
		source.AddConnection(this);
	}

	public void Disconnect()
	{
		this.GuardValue("target").IsValid().Satisfies(IsConnected, "Port is not connected.", new object[0]);
		for (int num = _sources.Count - 1; num >= 0; num--)
		{
			PipelineSourcePort pipelineSourcePort = _sources[num];
			pipelineSourcePort.RemoveConnection(this);
			_sources.RemoveAt(num);
		}
	}
}
