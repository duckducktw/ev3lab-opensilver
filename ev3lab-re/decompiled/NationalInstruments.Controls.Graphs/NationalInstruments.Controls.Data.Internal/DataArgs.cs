using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Data.Internal;

internal class DataArgs<TPort> where TPort : PipelinePort
{
	private readonly ReadOnlyDictionary<TPort, IBuffer> _data;

	public IDictionary<TPort, IBuffer> Data => _data;

	protected DataArgs(params KeyValuePair<TPort, IBuffer>[] data)
		: this(data.AsEnumerable())
	{
	}

	protected DataArgs(IEnumerable<KeyValuePair<TPort, IBuffer>> data)
	{
		_data = new ReadOnlyDictionary<TPort, IBuffer>(data);
	}
}
