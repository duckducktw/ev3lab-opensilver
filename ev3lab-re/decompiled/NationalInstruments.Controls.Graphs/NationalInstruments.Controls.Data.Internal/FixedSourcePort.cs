using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data.Internal;

internal class FixedSourcePort : PipelineSourcePort
{
	private readonly int _index;

	private readonly PipelineTargetPort[] _logicalDependencies;

	public int Index => _index;

	public FixedSourcePort(Type dataType, PipelineStep step, int index, IEnumerable<PipelineTargetPort> logicalDependencies)
		: base(dataType, step)
	{
		logicalDependencies.GuardParam("logicalDependencies").NotNull();
		_index = index;
		_logicalDependencies = logicalDependencies.ToArray();
	}

	public FixedSourcePort(Type dataType, PipelineStep step, int index, params PipelineTargetPort[] logicalDependencies)
		: this(dataType, step, index, logicalDependencies.AsEnumerable())
	{
	}

	public override IEnumerable<PipelineTargetPort> GetLogicalDependencies()
	{
		return _logicalDependencies.WrapEnumerable();
	}
}
