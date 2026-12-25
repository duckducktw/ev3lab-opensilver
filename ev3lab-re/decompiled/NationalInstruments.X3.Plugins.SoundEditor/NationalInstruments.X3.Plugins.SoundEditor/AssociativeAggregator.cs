using System;

namespace NationalInstruments.X3.Plugins.SoundEditor;

public class AssociativeAggregator<AggregateType>
{
	private interface AggregateNode
	{
		AggregateType AggregatePart(AggregationTemplate<AggregateType> template, int s, int e, int nodeStart, int nodeCapacity);

		AggregateType AggregateAll();

		Tuple<AggregateNode, AggregateNode> EnsureCapacity(AggregationTemplate<AggregateType> template, int end, int nodeStart, int nodeCapacity);
	}

	private class CompleteBranch : AggregateNode
	{
		private AggregateNode[] _nodes;

		private AggregateType _m;

		public CompleteBranch(AggregationTemplate<AggregateType> template, AggregateNode[] subnodes)
		{
			_nodes = subnodes;
			_m = _nodes[0].AggregateAll();
			for (int i = 1; i < 16; i++)
			{
				_m = template.Compose(_m, _nodes[i].AggregateAll());
			}
		}

		public AggregateType AggregatePart(AggregationTemplate<AggregateType> template, int s, int e, int nodeStart, int nodeCapacity)
		{
			return AssociativeAggregator<AggregateType>.AggregatePartNodeImpl(_nodes, template, s, e, nodeStart, nodeCapacity);
		}

		public AggregateType AggregateAll()
		{
			return _m;
		}

		public Tuple<AggregateNode, AggregateNode> EnsureCapacity(AggregationTemplate<AggregateType> template, int end, int nodeStart, int nodeCapacity)
		{
			throw new NotImplementedException();
		}
	}

	private class CompleteLeaf : AggregateNode
	{
		private AggregateType _m;

		public CompleteLeaf(AggregateType mm)
		{
			_m = mm;
		}

		public AggregateType AggregatePart(AggregationTemplate<AggregateType> template, int s, int e, int nodeStart, int nodeCapacity)
		{
			if (nodeCapacity != 16)
			{
				throw new Exception("node capacity wrong");
			}
			return template.Aggregate(Math.Max(nodeStart, s), Math.Min(nodeStart + nodeCapacity - 1, e));
		}

		public AggregateType AggregateAll()
		{
			return _m;
		}

		public Tuple<AggregateNode, AggregateNode> EnsureCapacity(AggregationTemplate<AggregateType> template, int end, int nodeStart, int nodeCapacity)
		{
			throw new NotImplementedException();
		}
	}

	private class IncompleteBranch : AggregateNode
	{
		private AggregateNode[] _nodes;

		private int _currentlyFilling;

		public IncompleteBranch(AggregateNode first)
		{
			_nodes = new AggregateNode[16];
			_currentlyFilling = 0;
			_nodes[_currentlyFilling] = first;
		}

		public IncompleteBranch(AggregateNode first, AggregateNode second)
		{
			_nodes = new AggregateNode[16];
			_currentlyFilling = 1;
			_nodes[0] = first;
			_nodes[_currentlyFilling] = second;
		}

		public AggregateType AggregatePart(AggregationTemplate<AggregateType> template, int s, int e, int nodeStart, int nodeCapacity)
		{
			return AssociativeAggregator<AggregateType>.AggregatePartNodeImpl(_nodes, template, s, e, nodeStart, nodeCapacity);
		}

		public AggregateType AggregateAll()
		{
			throw new NotImplementedException();
		}

		public Tuple<AggregateNode, AggregateNode> EnsureCapacity(AggregationTemplate<AggregateType> template, int end, int nodeStart, int nodeCapacity)
		{
			int num = nodeCapacity / 16;
			int num2 = Math.Min((end - nodeStart) / num, 15);
			if (_currentlyFilling > num2)
			{
				return null;
			}
			do
			{
				if (_currentlyFilling > num2)
				{
					throw new Exception("should not happen");
				}
				Tuple<AggregateNode, AggregateNode> tuple = _nodes[_currentlyFilling].EnsureCapacity(template, end, _currentlyFilling * num + nodeStart, num);
				if (tuple == null)
				{
					if (_currentlyFilling < num2)
					{
						throw new Exception("should not happen");
					}
					return null;
				}
				_nodes[_currentlyFilling] = tuple.Item1;
				_currentlyFilling++;
				if (_currentlyFilling == 16)
				{
					return new Tuple<AggregateNode, AggregateNode>(new CompleteBranch(template, _nodes), new IncompleteBranch(tuple.Item2));
				}
				_nodes[_currentlyFilling] = tuple.Item2;
			}
			while (_currentlyFilling * num - 1 != end - nodeStart);
			return null;
		}
	}

	private class IncompleteLeaf : AggregateNode
	{
		public static IncompleteLeaf only = new IncompleteLeaf();

		private IncompleteLeaf()
		{
		}

		public AggregateType AggregatePart(AggregationTemplate<AggregateType> template, int s, int e, int nodeStart, int nodeCapacity)
		{
			if (nodeCapacity != 16)
			{
				throw new Exception("node capacity is wrong");
			}
			return template.Aggregate(Math.Max(s, nodeStart), Math.Min(e, nodeStart + nodeCapacity - 1));
		}

		public AggregateType AggregateAll()
		{
			throw new NotImplementedException();
		}

		public Tuple<AggregateNode, AggregateNode> EnsureCapacity(AggregationTemplate<AggregateType> template, int end, int nodeStart, int nodeCapacity)
		{
			if (nodeCapacity != 16)
			{
				throw new Exception("node capacity is wrong");
			}
			int num = nodeStart + nodeCapacity - 1;
			if (end >= num)
			{
				return new Tuple<AggregateNode, AggregateNode>(new CompleteLeaf(AggregatePart(template, nodeStart, num, nodeStart, nodeCapacity)), this);
			}
			return null;
		}
	}

	private AggregationTemplate<AggregateType> _template;

	private AggregateNode _topNode;

	private int _topNodeSize;

	public AssociativeAggregator(AggregationTemplate<AggregateType> aggregationTemplate)
	{
		_template = aggregationTemplate;
		_topNode = IncompleteLeaf.only;
		_topNodeSize = 16;
	}

	public AggregateType ComputeAggregation(int start, int end)
	{
		if (start > end)
		{
			throw new ArgumentException("Start should be less than or equal to end.");
		}
		if (start < 0)
		{
			throw new ArgumentException("Start should be greater than or equal to 0.");
		}
		while (true)
		{
			Tuple<AggregateNode, AggregateNode> tuple = _topNode.EnsureCapacity(_template, end, 0, _topNodeSize);
			if (tuple == null)
			{
				break;
			}
			_topNode = new IncompleteBranch(tuple.Item1, tuple.Item2);
			_topNodeSize *= 16;
		}
		return _topNode.AggregatePart(_template, start, end, 0, _topNodeSize);
	}

	private static AggregateType AggregatePartNodeImpl(AggregateNode[] nodes, AggregationTemplate<AggregateType> template, int s, int e, int nodeStart, int nodeCapacity)
	{
		s = Math.Max(nodeStart, s);
		e = Math.Min(nodeStart + nodeCapacity - 1, e);
		int num = nodeCapacity / 16;
		int num2 = (s - nodeStart) / num;
		int num3 = (e - nodeStart) / num;
		bool flag = (s - nodeStart) % num == 0;
		bool flag2 = (e + 1 - nodeStart) % num == 0;
		if (num2 == num3)
		{
			if (flag && flag2)
			{
				return nodes[num2].AggregateAll();
			}
			return nodes[num2].AggregatePart(template, s, e, num2 * num + nodeStart, num);
		}
		AggregateType agg = ((!flag) ? nodes[num2].AggregatePart(template, s, e, num2 * num + nodeStart, num) : nodes[num2].AggregateAll());
		for (int i = num2 + 1; i < num3; i++)
		{
			agg = template.Compose(agg, nodes[i].AggregateAll());
		}
		if (flag2)
		{
			return template.Compose(agg, nodes[num3].AggregateAll());
		}
		return template.Compose(agg, nodes[num3].AggregatePart(template, s, e, num3 * num + nodeStart, num));
	}
}
