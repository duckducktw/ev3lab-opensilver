using System.Collections.Generic;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Data.Internal;

internal class ReceiveDataArgs : DataArgs<PipelineTargetPort>
{
	public ReceiveDataArgs(IEnumerable<KeyValuePair<PipelineTargetPort, IBuffer>> data)
		: base(data)
	{
	}

	public ReceiveDataArgs(params KeyValuePair<PipelineTargetPort, IBuffer>[] data)
		: base(data)
	{
	}
}
