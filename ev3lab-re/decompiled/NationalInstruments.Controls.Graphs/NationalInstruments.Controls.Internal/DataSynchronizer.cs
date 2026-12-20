using System.Collections.Generic;
using NationalInstruments.Controls.Data.Internal;
using NationalInstruments.Data;

namespace NationalInstruments.Controls.Internal;

internal sealed class DataSynchronizer
{
	private readonly ExpandablePortCollection _ports;

	private Dictionary<PipelineSourcePort, IBuffer> _synchronizedData;

	public DataSynchronizer(ExpandablePortCollection ports)
	{
		_ports = ports;
	}

	public IDictionary<PipelineSourcePort, IBuffer> Receive(IDictionary<PipelineTargetPort, IBuffer> data)
	{
		if (_synchronizedData == null)
		{
			_synchronizedData = new Dictionary<PipelineSourcePort, IBuffer>();
		}
		foreach (KeyValuePair<PipelineTargetPort, IBuffer> datum in data)
		{
			FixedTargetPort fixedTargetPort = datum.Key.AssertType<FixedTargetPort>(new string[0]);
			PipelineSourcePort item = _ports[fixedTargetPort.Index].Item2;
			IBuffer value = datum.Value;
			if (_synchronizedData.TryGetValue(item, out var value2))
			{
				value2.Dispose();
			}
			_synchronizedData[item] = value;
		}
		IDictionary<PipelineSourcePort, IBuffer> result;
		if (_synchronizedData.Count >= _ports.CurrentCount)
		{
			result = _synchronizedData;
			_synchronizedData = null;
		}
		else
		{
			result = null;
		}
		return result;
	}
}
