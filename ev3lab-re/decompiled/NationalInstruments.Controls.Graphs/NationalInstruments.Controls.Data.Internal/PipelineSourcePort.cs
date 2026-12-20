using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data.Internal;

internal abstract class PipelineSourcePort(Type dataType, PipelineStep step) : PipelinePort(dataType, step)
{
	private readonly List<PipelineTargetPort> _connections = new List<PipelineTargetPort>();

	private List<PipelineTargetPort> _logicalDependencies;

	public IEnumerable<PipelineTargetPort> Connections => _connections.WrapEnumerable();

	public sealed override bool IsConnected => Connections.Any();

	internal IEnumerable<PipelineTargetPort> LogicalDependencies => _logicalDependencies ?? (_logicalDependencies = new List<PipelineTargetPort>(GetLogicalDependencies()));

	public abstract IEnumerable<PipelineTargetPort> GetLogicalDependencies();

	internal void AddConnection(PipelineTargetPort target)
	{
		_connections.Add(target);
	}

	internal void RemoveConnection(PipelineTargetPort target)
	{
		_connections.Remove(target);
	}
}
