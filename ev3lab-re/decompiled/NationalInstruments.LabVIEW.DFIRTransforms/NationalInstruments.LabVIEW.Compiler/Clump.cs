using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.Compiler;

public class Clump
{
	public const int InvalidClumpId = -1;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
	internal int _ClumpId;

	private NodeGroup _nodeGroup;

	private int _shortCount;

	internal BitVector ParallelBits { get; set; }

	public ClumpEnd ClumpEnd { get; set; }

	public int ClumpId
	{
		get
		{
			return _ClumpId;
		}
		set
		{
			value.Verify(value >= 0, ExceptionGenerator.Argument, "value");
			_ClumpId = value;
			foreach (Node node in _nodeGroup.Nodes)
			{
				node.ClumpId = _ClumpId;
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Clump> ClumpsOfDiagram { get; private set; }

	public ClumpStart ClumpStart { get; set; }

	internal BitVector DependUponBits { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Clump> DownstreamClumps { get; private set; }

	public Glob Glob { get; internal set; }

	public bool HasParallelism { get; set; }

	public bool IsDiagramClump { get; set; }

	public bool IsLastDiagramShare { get; internal set; }

	public int MaxShareableDepth
	{
		get
		{
			int num = 0;
			if (UpstreamClumps.Count == 1)
			{
				if (!IsDiagramClump)
				{
					foreach (Clump downstreamClump in DownstreamClumps)
					{
						int maxShareableDepth = downstreamClump.MaxShareableDepth;
						if (maxShareableDepth > num)
						{
							num = maxShareableDepth;
						}
					}
				}
				num++;
			}
			return num;
		}
	}

	public ReadOnlyCollection<Node> Nodes => _nodeGroup.Nodes;

	public Clump Owner { get; set; }

	public HashSet<Terminal> PerimeterTerminals => _nodeGroup.PerimeterTerminals;

	public bool SharesWithDiagram { get; internal set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Clump> UpstreamClumps { get; private set; }

	public Clump()
		: this(-1)
	{
	}

	public Clump(int clumpId)
	{
		_nodeGroup = new NodeGroup();
		Owner = null;
		IsDiagramClump = false;
		HasParallelism = false;
		ClumpStart = null;
		ClumpEnd = null;
		_shortCount = 0;
		ParallelBits = new BitVector();
		DependUponBits = new BitVector();
		ClumpsOfDiagram = new List<Clump>();
		DownstreamClumps = new List<Clump>();
		UpstreamClumps = new List<Clump>();
		_ClumpId = clumpId;
	}

	public void AddNode(Node node)
	{
		AddNode(node, append: true);
	}

	public void AddNode(Node node, bool append)
	{
		_nodeGroup.AddNode(node, append);
	}

	public void AddNodeAfter(Node node, Node nodeToInsertAfter)
	{
		_nodeGroup.AddNodeAfter(node, nodeToInsertAfter);
	}

	public void Clear()
	{
		_nodeGroup.Clear();
	}

	internal void DiagramSetDownstreamBits(Clumper clumper, BitVector ownerBits, ref BitVector allDiagramBits)
	{
		BitVector bitVector = new BitVector(ownerBits);
		bitVector.SetOneBit(_ClumpId);
		DependUponBits.Copy(bitVector);
		BitVector allDiagramBits2 = new BitVector();
		IEnumerator<Node> enumerator = Nodes.GetEnumerator();
		while (enumerator.MoveNext())
		{
			Node current = enumerator.Current;
			if (current is ClumpEnd)
			{
				break;
			}
			if (!(current is Structure structure))
			{
				continue;
			}
			foreach (Diagram diagram in structure.Diagrams)
			{
				Clump attribute = diagram.GetAttribute(clumper.ClumpAttribute);
				attribute.DiagramSetDownstreamBits(clumper, bitVector, ref allDiagramBits2);
				bitVector |= allDiagramBits2;
			}
		}
		if (DownstreamClumps.Count > 0)
		{
			foreach (Clump item in ClumpsOfDiagram)
			{
				int count = item.UpstreamClumps.Count;
				item._shortCount = count;
				if (!item.IsDiagramClump)
				{
					item.DependUponBits.MakeEmpty();
				}
			}
			foreach (Clump downstreamClump in DownstreamClumps)
			{
				downstreamClump.SetDownstreamBits(clumper, bitVector);
			}
			bitVector |= DependUponBits;
			while (enumerator.MoveNext())
			{
				Node current5 = enumerator.Current;
				if (!(current5 is Structure structure2))
				{
					continue;
				}
				foreach (Diagram diagram2 in structure2.Diagrams)
				{
					Clump attribute2 = diagram2.GetAttribute(clumper.ClumpAttribute);
					attribute2.DiagramSetDownstreamBits(clumper, bitVector, ref allDiagramBits2);
					bitVector |= allDiagramBits2;
				}
			}
			DependUponBits |= bitVector;
		}
		else
		{
			DependUponBits |= bitVector;
		}
		allDiagramBits |= DependUponBits;
	}

	internal void DiagramSetUpstreamBits(Clumper clumper, BitVector ownerBits, ref BitVector allDiagramBits)
	{
		BitVector bitVector = new BitVector(ownerBits);
		bitVector.SetOneBit(_ClumpId);
		ParallelBits.Copy(bitVector);
		BitVector allDiagramBits2 = new BitVector();
		IEnumerator<Node> enumerator = _nodeGroup.Nodes.Reverse().GetEnumerator();
		while (enumerator.MoveNext())
		{
			Node current = enumerator.Current;
			if (current is ClumpStart)
			{
				break;
			}
			if (!(current is Structure structure))
			{
				continue;
			}
			foreach (Diagram item in structure.Diagrams.Reverse())
			{
				Clump attribute = item.GetAttribute(clumper.ClumpAttribute);
				attribute.DiagramSetUpstreamBits(clumper, bitVector, ref allDiagramBits2);
				bitVector |= allDiagramBits2;
			}
		}
		if (UpstreamClumps.Count > 0)
		{
			foreach (Clump item2 in ClumpsOfDiagram)
			{
				int count = item2.DownstreamClumps.Count;
				item2._shortCount = count;
				if (!item2.IsDiagramClump)
				{
					item2.ParallelBits.MakeEmpty();
				}
			}
			foreach (Clump item3 in Enumerable.Reverse(UpstreamClumps))
			{
				item3.SetUpstreamBits(clumper, bitVector);
			}
			bitVector |= ParallelBits;
			while (enumerator.MoveNext())
			{
				Node current5 = enumerator.Current;
				if (!(current5 is Structure structure2))
				{
					continue;
				}
				foreach (Diagram item4 in structure2.Diagrams.Reverse())
				{
					Clump attribute2 = item4.GetAttribute(clumper.ClumpAttribute);
					attribute2.DiagramSetUpstreamBits(clumper, bitVector, ref allDiagramBits2);
					bitVector |= allDiagramBits2;
				}
			}
			ParallelBits |= bitVector;
		}
		else
		{
			ParallelBits |= bitVector;
		}
		allDiagramBits |= ParallelBits;
		ParallelBits |= DependUponBits;
	}

	public void RemoveNode(Node node)
	{
		_nodeGroup.RemoveNode(node);
	}

	internal void SetDownstreamBits(Clumper clumper, BitVector upstreamBits)
	{
		BitVector bitVector = new BitVector(upstreamBits);
		bitVector.SetOneBit(_ClumpId);
		DependUponBits |= bitVector;
		_shortCount--;
		if (IsDiagramClump || _shortCount != 0)
		{
			return;
		}
		bitVector |= DependUponBits;
		BitVector allDiagramBits = new BitVector();
		foreach (Node node in _nodeGroup.Nodes)
		{
			if (!(node is Structure structure))
			{
				continue;
			}
			foreach (Diagram diagram in structure.Diagrams)
			{
				Clump attribute = diagram.GetAttribute(clumper.ClumpAttribute);
				attribute.DiagramSetDownstreamBits(clumper, bitVector, ref allDiagramBits);
				bitVector |= allDiagramBits;
			}
		}
		DependUponBits |= bitVector;
		foreach (Clump downstreamClump in DownstreamClumps)
		{
			downstreamClump.SetDownstreamBits(clumper, bitVector);
		}
	}

	internal void SetUpstreamBits(Clumper clumper, BitVector upstreamBits)
	{
		BitVector bitVector = new BitVector(upstreamBits);
		bitVector.SetOneBit(_ClumpId);
		ParallelBits |= bitVector;
		_shortCount--;
		if (IsDiagramClump || _shortCount != 0)
		{
			return;
		}
		bitVector |= ParallelBits;
		BitVector allDiagramBits = new BitVector();
		foreach (Node item in _nodeGroup.Nodes.Reverse())
		{
			if (!(item is Structure structure))
			{
				continue;
			}
			foreach (Diagram item2 in structure.Diagrams.Reverse())
			{
				Clump attribute = item2.GetAttribute(clumper.ClumpAttribute);
				attribute.DiagramSetUpstreamBits(clumper, bitVector, ref allDiagramBits);
				bitVector |= allDiagramBits;
			}
		}
		ParallelBits |= bitVector;
		foreach (Clump item3 in Enumerable.Reverse(UpstreamClumps))
		{
			item3.SetUpstreamBits(clumper, bitVector);
		}
		ParallelBits |= DependUponBits;
	}
}
