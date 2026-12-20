using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls.Data.Internal;

internal sealed class ExpandablePortCollection : IEnumerable<Pair<PipelineTargetPort, PipelineSourcePort>>, IEnumerable
{
	private readonly Dictionary<int, Pair<PipelineTargetPort, PipelineSourcePort>> _ports = new Dictionary<int, Pair<PipelineTargetPort, PipelineSourcePort>>();

	private readonly Func<int, Pair<PipelineTargetPort, PipelineSourcePort>> _portCreator;

	public int CurrentCount => _ports.Count;

	public Pair<PipelineTargetPort, PipelineSourcePort> this[int index]
	{
		get
		{
			if (!_ports.ContainsKey(index))
			{
				Pair<PipelineTargetPort, PipelineSourcePort> value = _portCreator(index);
				_ports.Add(index, value);
			}
			return _ports[index];
		}
	}

	public IEnumerable<PipelineTargetPort> GetTargetPorts()
	{
		return _ports.Values.Select((Pair<PipelineTargetPort, PipelineSourcePort> p) => p.Item1).ToArray();
	}

	public IEnumerable<PipelineSourcePort> GetSourcePorts()
	{
		return _ports.Values.Select((Pair<PipelineTargetPort, PipelineSourcePort> p) => p.Item2).ToArray();
	}

	public ExpandablePortCollection(Func<int, Pair<PipelineTargetPort, PipelineSourcePort>> portCreator)
	{
		_portCreator = portCreator;
	}

	public IEnumerator<Pair<PipelineTargetPort, PipelineSourcePort>> GetEnumerator()
	{
		foreach (Pair<PipelineTargetPort, PipelineSourcePort> value in _ports.Values)
		{
			yield return value;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}
}
