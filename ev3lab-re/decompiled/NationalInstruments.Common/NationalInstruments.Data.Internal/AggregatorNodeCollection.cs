using System;
using System.Collections;
using System.Collections.Generic;

namespace NationalInstruments.Data.Internal;

internal class AggregatorNodeCollection : IEnumerable<AggregatorNodeBase>, IEnumerable
{
	private AggregatorNodeBase[] _nodes;

	public int Count => _nodes.Length;

	public AggregatorNodeBase this[int index] => _nodes[index];

	public AggregatorNodeCollection(int capacity)
	{
		_nodes = new AggregatorNodeBase[capacity];
	}

	private AggregatorNodeCollection(AggregatorNodeBase[] nodes)
	{
		_nodes = nodes;
	}

	public AggregatorNodeCollection Clone()
	{
		AggregatorNodeBase[] array = new AggregatorNodeBase[Count];
		Array.Copy(_nodes, array, Count);
		return new AggregatorNodeCollection(array);
	}

	public void Set(int index, AggregatorNodeBase node)
	{
		_nodes[index] = node;
	}

	IEnumerator<AggregatorNodeBase> IEnumerable<AggregatorNodeBase>.GetEnumerator()
	{
		for (int i = 0; i < _nodes.Length; i++)
		{
			yield return _nodes[i];
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return ((IEnumerable<AggregatorNodeBase>)this).GetEnumerator();
	}
}
