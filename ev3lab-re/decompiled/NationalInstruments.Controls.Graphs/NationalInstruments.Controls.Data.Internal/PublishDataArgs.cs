using System.Collections.Generic;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Data.Internal;

internal class PublishDataArgs : DataArgs<PipelineSourcePort>
{
	public PublishDataArgs(IEnumerable<KeyValuePair<PipelineSourcePort, IBuffer>> data)
		: base(data)
	{
	}

	public PublishDataArgs(params KeyValuePair<PipelineSourcePort, IBuffer>[] data)
		: base(data)
	{
	}
}
