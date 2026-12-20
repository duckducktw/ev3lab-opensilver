using System;

namespace NationalInstruments.Controls.Data.Internal;

internal class FixedTargetPort : PipelineTargetPort
{
	private readonly int _index;

	public int Index => _index;

	public FixedTargetPort(Type dataType, PipelineStep step, int index)
		: base(dataType, step)
	{
		_index = index;
	}
}
