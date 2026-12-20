using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.LabVIEW.DFIR;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Clumper", Justification = "TODO")]
public class Clumper
{
	public const string ClumpAttributeName = "Clumper:Clump";

	public const string DiagramClumpsAttributeName = "Clumper:DiagramClumps";

	private bool _bitsValid;

	private Dictionary<Clump, BitVector> _clumpCreationBits;

	private List<Clump> _diagramClumps;

	public AttributeToken<Clump> ClumpAttribute { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Clump> DiagramClumps => _diagramClumps;

	public AttributeToken<bool> NodeShouldStartClumpAttribute { get; private set; }

	internal int NumberOfClumps { get; set; }

	internal int NumberOfUniqueClumps { get; set; }

	public Clump RootClump { get; protected set; }

	public Clumper()
	{
		NumberOfClumps = 0;
		NumberOfUniqueClumps = 0;
		_bitsValid = false;
		ClumpAttribute = null;
		RootClump = null;
		_diagramClumps = new List<Clump>();
	}

	private static void SortClumpsOfDiagram(List<Clump> clumpsOfOneDiagram)
	{
		int count = clumpsOfOneDiagram.Count;
		int num = count * count;
		int num2 = 0;
		int num3 = 0;
		bool flag = false;
		List<int> list = new List<int>(count);
		while (num3 < count)
		{
			bool flag2 = true;
			Clump clump = clumpsOfOneDiagram[num3];
			if (!clump.IsDiagramClump)
			{
				foreach (Clump upstreamClump in clump.UpstreamClumps)
				{
					bool flag3 = false;
					foreach (int item in list)
					{
						if (!flag3)
						{
							flag3 = item == upstreamClump.ClumpId;
							continue;
						}
						break;
					}
					if (!flag3)
					{
						flag2 = false;
						break;
					}
				}
			}
			if (flag2)
			{
				list.Add(clump.ClumpId);
				num3++;
			}
			else
			{
				clumpsOfOneDiagram.RemoveAt(num3);
				clumpsOfOneDiagram.Add(clump);
				flag = true;
			}
			num2++;
			if (num2 > num)
			{
				break;
			}
		}
	}

	private void AddDiagramClumpToVI(Clump diagramClump, List<Clump> clumpsOfThisDiagram)
	{
		_diagramClumps.Add(diagramClump);
		if (clumpsOfThisDiagram.Count > 1)
		{
			diagramClump.HasParallelism = true;
			for (Clump owner = diagramClump.Owner; owner != null; owner = owner.Owner)
			{
				owner.HasParallelism = true;
			}
		}
		foreach (Clump item in clumpsOfThisDiagram)
		{
			NumberOfClumps++;
			if (item.Owner == null)
			{
				NumberOfUniqueClumps++;
			}
			item.Verify(item.Nodes.Count != 0, ExceptionGenerator.InvalidOperation, "clumpOfDiagram");
			_clumpCreationBits[item].MakeEmpty();
		}
	}

	public bool AreClumpsParallel(Clump clump1, Clump clump2)
	{
		if (_bitsValid)
		{
			return !clump2.ParallelBits[clump1.ClumpId];
		}
		return true;
	}

	private BitVector CalculateNodeDependencyBits(Node node, Clump diagramClump)
	{
		BitVector result = new BitVector();
		bool flag = false;
		foreach (Terminal item in from t in node.Terminals
			where Terminal.IsInput(t) && t.IsConnected
			select t.ConnectedTerminal)
		{
			flag = true;
			Node parentNode = item.ParentNode;
			Clump clump = null;
			if (parentNode is BorderNode borderNode)
			{
				Node associatedStructureOrDiagram = borderNode.GetAssociatedStructureOrDiagram(item);
				clump = associatedStructureOrDiagram.GetAttribute(ClumpAttribute);
			}
			else
			{
				clump = parentNode.GetAttribute(ClumpAttribute);
			}
			result |= _clumpCreationBits[clump];
		}
		foreach (Node orderUpstreamNode in node.OrderUpstreamNodes)
		{
			flag = true;
			Clump attribute = orderUpstreamNode.GetAttribute(ClumpAttribute);
			result |= _clumpCreationBits[attribute];
		}
		if (!flag)
		{
			result |= _clumpCreationBits[diagramClump];
		}
		return result;
	}

	private bool CheckParallelClumps()
	{
		return _bitsValid;
	}

	public void Clear()
	{
		if (RootClump != null)
		{
			RootClump = null;
			NumberOfUniqueClumps--;
			NumberOfClumps--;
		}
		foreach (Clump diagramClump in DiagramClumps)
		{
			List<Clump> clumpsOfDiagram = diagramClump.ClumpsOfDiagram;
			foreach (Clump item in clumpsOfDiagram)
			{
				if (diagramClump != item)
				{
					if (item.Owner == null)
					{
						NumberOfUniqueClumps--;
					}
					NumberOfClumps--;
				}
			}
			clumpsOfDiagram.Clear();
			if (diagramClump.Owner == null)
			{
				NumberOfUniqueClumps--;
			}
			NumberOfClumps--;
		}
		NumberOfClumps.Verify(NumberOfClumps == 0, ExceptionGenerator.InvalidOperation, "_numberClumps");
		_diagramClumps.Clear();
		ClumpAttribute = null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ClearVI(VirtualInstrument vi)
	{
		Queue<Node> queue = new Queue<Node>();
		queue.Enqueue(vi.BlockDiagram);
		while (queue.Count > 0)
		{
			Node node = queue.Dequeue();
			node.ClumpId = 0;
			if (node is Diagram diagram)
			{
				foreach (Node node2 in diagram.Nodes)
				{
					queue.Enqueue(node2);
				}
			}
			if (!(node is Structure structure))
			{
				continue;
			}
			foreach (Diagram diagram2 in structure.Diagrams)
			{
				queue.Enqueue(diagram2);
			}
		}
	}

	private void Clump(Diagram diagram)
	{
		int num = 0;
		int num2 = 0;
		Clump clump = new Clump(num);
		num++;
		_clumpCreationBits[clump] = new BitVector(num2);
		num2++;
		List<Clump> clumpsOfDiagram = clump.ClumpsOfDiagram;
		clumpsOfDiagram.Add(clump);
		diagram.SetAttribute(ClumpAttribute, clump);
		clump.AddNode(diagram);
		clump.IsDiagramClump = true;
		clump.Owner = diagram.ParentStructure.GetAttribute(ClumpAttribute);
		foreach (Node node in diagram.Nodes)
		{
			BitVector nodeDependencyBits = CalculateNodeDependencyBits(node, clump);
			Clump clump2 = null;
			if (!node.GetAttribute(NodeShouldStartClumpAttribute))
			{
				clump2 = clumpsOfDiagram.FirstOrDefault((Clump c) => _clumpCreationBits[c] == nodeDependencyBits);
			}
			if (clump2 == null)
			{
				clump2 = new Clump(num);
				num++;
				_clumpCreationBits[clump2] = new BitVector(nodeDependencyBits);
				if (node.GetAttribute(NodeShouldStartClumpAttribute))
				{
					_clumpCreationBits[clump2].SetOneBit(num2);
					num2++;
				}
				clumpsOfDiagram.Add(clump2);
			}
			clump2.AddNode(node);
			node.SetAttribute(ClumpAttribute, clump2);
			UpdateClumpConnectionsForNode(clump2, node, clump);
		}
		SortClumpsOfDiagram(clumpsOfDiagram);
		RemoveRedundantUpstreamLinks(clumpsOfDiagram);
		MergeUnneededClumps(clumpsOfDiagram);
		AddDiagramClumpToVI(clump, clumpsOfDiagram);
		foreach (Node node2 in diagram.Nodes)
		{
			if (!(node2 is Structure structure))
			{
				continue;
			}
			foreach (Diagram diagram2 in structure.Diagrams)
			{
				Clump(diagram2);
			}
		}
	}

	public void Clump(VirtualInstrument vi, ISetNodeClumpStart setNodeClumpStart)
	{
		vi.VerifyArgumentIsNotNull("vi");
		setNodeClumpStart.VerifyArgumentIsNotNull("setNodeClumpStart");
		ClearVI(vi);
		_diagramClumps.Clear();
		ClumpAttribute = vi.CreateAttributeToken<Clump>("Clumper:Clump");
		_clumpCreationBits = new Dictionary<Clump, BitVector>();
		NodeShouldStartClumpAttribute = setNodeClumpStart.SetNodeClumpStartAttributes(vi);
		NodeShouldStartClumpAttribute.VerifyValueIsNotNull("NodeShouldStartClumpAttribute");
		Clump clump = new Clump(NumberOfClumps);
		NumberOfClumps++;
		NumberOfUniqueClumps++;
		vi.SetAttribute(ClumpAttribute, clump);
		clump.AddNode(vi);
		RootClump = clump;
		ExecutionOrderSortingVisitor executionOrderSortingVisitor = new ExecutionOrderSortingVisitor(vi);
		executionOrderSortingVisitor.SortVI();
		Clump(vi.BlockDiagram);
		foreach (Clump diagramClump in DiagramClumps)
		{
			if (diagramClump.ClumpsOfDiagram.Count <= 1)
			{
				continue;
			}
			Diagram diagram = diagramClump.Nodes[0] as Diagram;
			List<Clump> clumpsOfDiagram = diagramClump.ClumpsOfDiagram;
			diagramClump.Verify(diagramClump == clumpsOfDiagram[0], ExceptionGenerator.InvalidOperation, "diagramClump");
			CreateAndConnectClumpEnd(diagramClump, diagram);
			CreateClumpStart(diagramClump, diagram, append: true);
			MergeTailClump(diagramClump, diagram, clumpsOfDiagram);
			foreach (Clump item in clumpsOfDiagram)
			{
				if (item == diagramClump)
				{
					continue;
				}
				ClumpStart clumpStart = CreateClumpStart(item, diagram, append: false);
				ConnectClumpStart(clumpStart, item);
				foreach (Clump upstreamClump in item.UpstreamClumps)
				{
					Node.CreateOrderConnection(upstreamClump.ClumpEnd, clumpStart);
				}
				if (item.DownstreamClumps.Count == 0)
				{
					item.DownstreamClumps.Add(diagramClump);
					diagramClump.UpstreamClumps.Add(item);
				}
				CreateAndConnectClumpEnd(item, diagram);
			}
			ClumpStart clumpStart2 = diagramClump.ClumpStart;
			foreach (Clump upstreamClump2 in diagramClump.UpstreamClumps)
			{
				Node.CreateOrderConnection(upstreamClump2.ClumpEnd, clumpStart2);
			}
		}
		SetClumpIds();
		SetClumpParallelBits();
	}

	private void CreateAndConnectClumpEnd(Clump clump, Diagram diagram)
	{
		ClumpEnd clumpEnd = ClumpEnd.Create(diagram);
		foreach (Node item in clump.Nodes.Where((Node n) => n != diagram))
		{
			if (!IsNodeConnectedToOtherNodeDownstreamInClump(item, clump))
			{
				Node.CreateOrderConnection(item, clumpEnd);
			}
		}
		clump.AddNode(clumpEnd);
		clump.ClumpEnd = clumpEnd;
		clumpEnd.SetAttribute(ClumpAttribute, clump);
	}

	private ClumpStart CreateClumpStart(Clump clump, Diagram diagram, bool append)
	{
		ClumpStart clumpStart = ClumpStart.Create(diagram);
		clump.AddNode(clumpStart, append);
		clump.ClumpStart = clumpStart;
		clumpStart.SetAttribute(ClumpAttribute, clump);
		return clumpStart;
	}

	private void ConnectClumpStart(ClumpStart clumpStart, Clump clump)
	{
		foreach (Node item in clump.Nodes.Where((Node n) => n != clumpStart && !(n is Diagram)))
		{
			if (!IsNodeConnectedToOtherNodeUpstreamInClump(item, clump))
			{
				Node.CreateOrderConnection(clumpStart, item);
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private Clump FindMergeableTailClump(List<Clump> clumpsOfOneDiagram)
	{
		Clump result = null;
		int num = 0;
		foreach (Clump item in clumpsOfOneDiagram.Where((Clump c) => c.DownstreamClumps.Count == 0))
		{
			result = item;
			num++;
		}
		if (num != 1)
		{
			result = null;
		}
		return result;
	}

	public BitVector GetParallelBits(Clump clump)
	{
		_bitsValid.Verify(_bitsValid, ExceptionGenerator.InvalidOperation, "_bitsValid");
		return clump.ParallelBits.Invert(NumberOfClumps);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public void InsertSwitchESysNodes()
	{
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public void InsertYieldIfNeededNodes()
	{
	}

	public bool IsClumpParallel(Clump clump, BitVector clumpVector)
	{
		return !(GetParallelBits(clump) & clumpVector).IsEmpty;
	}

	private bool IsNodeConnectedToOtherNodeDownstreamInClump(Node node, Clump clump)
	{
		foreach (Terminal item in from t in node.Terminals
			where Terminal.IsOutput(t) && t.IsConnected
			select t.ConnectedTerminal)
		{
			Node parentNode = item.ParentNode;
			Clump clump2 = null;
			if (parentNode is BorderNode borderNode)
			{
				Node associatedStructureOrDiagram = borderNode.GetAssociatedStructureOrDiagram(item);
				clump2 = ((!(associatedStructureOrDiagram is Diagram)) ? associatedStructureOrDiagram.GetAttribute(ClumpAttribute) : null);
			}
			else
			{
				clump2 = parentNode.GetAttribute(ClumpAttribute);
			}
			if (clump2 == clump)
			{
				return true;
			}
		}
		foreach (Node orderDownstreamNode in node.OrderDownstreamNodes)
		{
			Clump attribute = orderDownstreamNode.GetAttribute(ClumpAttribute);
			if (attribute == clump)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsNodeConnectedToOtherNodeUpstreamInClump(Node node, Clump clump)
	{
		foreach (Terminal item in from t in node.Terminals
			where Terminal.IsInput(t) && t.IsConnected
			select t.ConnectedTerminal)
		{
			Node parentNode = item.ParentNode;
			Clump clump2 = null;
			clump2 = ((!(parentNode is BorderNode borderNode)) ? parentNode.GetAttribute(ClumpAttribute) : borderNode.GetAssociatedStructureOrDiagram(item).GetAttribute(ClumpAttribute));
			if (clump2 == clump)
			{
				return true;
			}
		}
		foreach (Node orderUpstreamNode in node.OrderUpstreamNodes)
		{
			Clump attribute = orderUpstreamNode.GetAttribute(ClumpAttribute);
			if (attribute == clump)
			{
				return true;
			}
		}
		return false;
	}

	private void MergeClumpNodes(Clump upstreamClump, Clump downstreamClump)
	{
		if (upstreamClump != downstreamClump)
		{
			int count = downstreamClump.Nodes.Count;
			for (int i = 0; i < count; i++)
			{
				Node node = downstreamClump.Nodes[0];
				downstreamClump.RemoveNode(node);
				node.SetAttribute(ClumpAttribute, upstreamClump);
				upstreamClump.AddNode(node);
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "diagram", Justification = "TODO")]
	private void MergeTailClump(Clump diagramClump, Diagram diagram, List<Clump> clumpsOfOneDiagram)
	{
		Clump clump = FindMergeableTailClump(clumpsOfOneDiagram);
		if (clump == null)
		{
			return;
		}
		clump.Verify(clump != diagramClump, ExceptionGenerator.InvalidOperation, "mergeableTailClump");
		ConnectClumpStart(diagramClump.ClumpStart, clump);
		MergeClumpNodes(diagramClump, clump);
		diagramClump.Verify(diagramClump.UpstreamClumps.Count == 0, ExceptionGenerator.InvalidOperation, "diagramClump");
		int count = clump.UpstreamClumps.Count;
		for (int i = 0; i < count; i++)
		{
			Clump clump2 = clump.UpstreamClumps[0];
			int num = clump2.DownstreamClumps.IndexOf(clump);
			num.Verify(num >= 0, ExceptionGenerator.InvalidOperation, "upDownPos");
			clump2.DownstreamClumps[num] = diagramClump;
			clump.UpstreamClumps.RemoveAt(0);
			if (clump2 != diagramClump)
			{
				diagramClump.UpstreamClumps.Add(clump2);
			}
		}
		clumpsOfOneDiagram.Remove(clump);
		for (int j = DiagramClumps.IndexOf(diagramClump); j < DiagramClumps.Count; j++)
		{
			Clump clump3 = DiagramClumps[j];
			if (clump3.Owner == clump)
			{
				clump3.Owner = diagramClump;
			}
		}
		clump = null;
		NumberOfClumps--;
		NumberOfUniqueClumps--;
	}

	private void MergeTwoClumps(Clump upstreamClump, Clump downstreamClump, List<Clump> clumpsOfThisDiagram)
	{
		upstreamClump.Verify(upstreamClump.DownstreamClumps.Count == 1, ExceptionGenerator.Argument, "upstreamClump");
		downstreamClump.Verify(downstreamClump.UpstreamClumps.Count == 1, ExceptionGenerator.Argument, "downstreamClump");
		MergeClumpNodes(upstreamClump, downstreamClump);
		upstreamClump.DownstreamClumps.RemoveAt(0);
		downstreamClump.UpstreamClumps.RemoveAt(0);
		int count = downstreamClump.DownstreamClumps.Count;
		for (int i = 0; i < count; i++)
		{
			Clump clump = downstreamClump.DownstreamClumps[0];
			upstreamClump.DownstreamClumps.Add(clump);
			int index = clump.UpstreamClumps.IndexOf(downstreamClump);
			clump.UpstreamClumps[index] = upstreamClump;
			downstreamClump.DownstreamClumps.RemoveAt(0);
		}
		clumpsOfThisDiagram.Remove(downstreamClump);
	}

	private void MergeUnneededClumps(List<Clump> clumpsOfThisDiagram)
	{
		bool flag = false;
		do
		{
			flag = false;
			foreach (Clump item in clumpsOfThisDiagram)
			{
				if (item.DownstreamClumps.Count == 1)
				{
					Clump clump = item.DownstreamClumps[0];
					if (clump.UpstreamClumps.Count == 1)
					{
						MergeTwoClumps(item, clump, clumpsOfThisDiagram);
						flag = true;
						break;
					}
				}
			}
		}
		while (flag);
	}

	private void RemoveRedundantUpstreamLinks(List<Clump> clumpsOfThisDiagram)
	{
		foreach (Clump item in clumpsOfThisDiagram)
		{
			RemoveRedundantUpstreamLinksSingle(clumpsOfThisDiagram, item);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void RemoveRedundantUpstreamLinksSingle(List<Clump> clumpsOfThisDiagram, Clump currentClump)
	{
		List<Clump> list = new List<Clump>(clumpsOfThisDiagram.Count);
		List<Clump> list2 = new List<Clump>();
		if (currentClump.UpstreamClumps.Count <= 1)
		{
			return;
		}
		foreach (Clump upstreamClump in currentClump.UpstreamClumps)
		{
			int num = clumpsOfThisDiagram.IndexOf(upstreamClump);
			num.Verify(num >= 0, ExceptionGenerator.InvalidOperation, "diagramVecUpstreamClumpReverseIter");
			int num2 = clumpsOfThisDiagram.IndexOf(currentClump) - 1;
			if (num == num2)
			{
				continue;
			}
			list.Clear();
			foreach (Clump upstreamClump2 in currentClump.UpstreamClumps)
			{
				if (upstreamClump2 != upstreamClump)
				{
					list.Add(upstreamClump2);
				}
			}
			for (int num3 = num2; num3 != num; num3--)
			{
				Clump clump = clumpsOfThisDiagram[num3];
				if (list.Contains(clump))
				{
					foreach (Clump upstreamClump3 in clump.UpstreamClumps)
					{
						list.Add(upstreamClump3);
					}
				}
			}
			if (list.Contains(upstreamClump))
			{
				list2.Add(upstreamClump);
			}
		}
		foreach (Clump item in list2)
		{
			item.Verify(item.DownstreamClumps.Contains(currentClump), ExceptionGenerator.InvalidOperation, "oneStepUpstreamClmp");
			item.DownstreamClumps.Remove(currentClump);
			currentClump.UpstreamClumps.Remove(item);
		}
	}

	internal void SetClumpIds()
	{
		NumberOfUniqueClumps = 0;
		NumberOfClumps = 0;
		if (RootClump != null)
		{
			RootClump.ClumpId = NumberOfClumps;
			RootClump.ParallelBits.MakeEmpty();
			RootClump.DependUponBits.MakeEmpty();
			NumberOfUniqueClumps++;
			NumberOfClumps++;
		}
		foreach (Clump diagramClump in DiagramClumps)
		{
			foreach (Clump item in diagramClump.ClumpsOfDiagram)
			{
				item._ClumpId = -1;
			}
			foreach (Clump item2 in diagramClump.ClumpsOfDiagram)
			{
				if (item2.ClumpId != -1)
				{
					continue;
				}
				item2.ClumpId = NumberOfClumps;
				item2.ParallelBits.MakeEmpty();
				item2.DependUponBits.MakeEmpty();
				NumberOfClumps++;
				if (item2.Owner == null)
				{
					NumberOfUniqueClumps++;
				}
				if (item2.DownstreamClumps.Count <= 0)
				{
					continue;
				}
				Clump clump = item2.DownstreamClumps[item2.DownstreamClumps.Count - 1];
				int num = clump.ClumpId;
				while (num == -1 && (clump.Owner == item2 || clump.Owner == null))
				{
					clump.ClumpId = NumberOfClumps;
					clump.ParallelBits.MakeEmpty();
					clump.DependUponBits.MakeEmpty();
					NumberOfClumps++;
					if (clump.Owner == null)
					{
						NumberOfUniqueClumps++;
					}
					if (clump.DownstreamClumps.Count > 0)
					{
						clump = clump.DownstreamClumps[clump.DownstreamClumps.Count - 1];
						num = clump.ClumpId;
					}
					else
					{
						num = 0;
					}
				}
			}
		}
		_bitsValid = false;
	}

	public void SetClumpParallelBits()
	{
		Clump clump = DiagramClumps[0];
		BitVector bitVector = new BitVector(RootClump.ClumpId);
		BitVector allDiagramBits = new BitVector();
		RootClump.DependUponBits.Copy(bitVector);
		clump.DiagramSetDownstreamBits(this, bitVector, ref allDiagramBits);
		RootClump.DependUponBits |= allDiagramBits;
		allDiagramBits.MakeEmpty();
		bitVector.SetOnlyOneBit(RootClump.ClumpId);
		RootClump.ParallelBits.Copy(bitVector);
		clump.DiagramSetUpstreamBits(this, bitVector, ref allDiagramBits);
		RootClump.ParallelBits |= allDiagramBits;
		RootClump.ParallelBits |= RootClump.DependUponBits;
		_bitsValid = true;
		if (!CheckParallelClumps())
		{
			_bitsValid = false;
		}
	}

	public void SetClumpsToExecutionOrder()
	{
		foreach (Clump diagramClump in DiagramClumps)
		{
			Diagram diagram = diagramClump.Nodes[0] as Diagram;
			diagram.VerifyValueIsNotNull("diagram");
			int clumpId = diagram.ClumpId;
			List<Node> list = new List<Node>();
			List<Node> list2 = new List<Node>();
			list.Add(diagram);
			List<Clump> clumpsOfDiagram = diagramClump.ClumpsOfDiagram;
			ExecutionOrderSortingVisitor executionOrderSortingVisitor = new ExecutionOrderSortingVisitor(diagram.VI);
			executionOrderSortingVisitor.RunQueueNodeSelector = new ClumpedNodeSelector();
			executionOrderSortingVisitor.SortDiagram(diagram);
			int num = clumpId;
			foreach (Node node in diagram.Nodes)
			{
				if ((object)node.GetType() == typeof(ClumpStart))
				{
					if (num != clumpId)
					{
						bool flag = false;
						foreach (Clump item in clumpsOfDiagram)
						{
							if (item.ClumpId != num)
							{
								continue;
							}
							int count = list2.Count;
							if (count == item.Nodes.Count)
							{
								item.Clear();
								for (int i = 0; i < count; i++)
								{
									item.AddNode(list2[i]);
								}
							}
							list2.Clear();
							num = node.ClumpId;
							if (num == clumpId)
							{
								list.Add(node);
							}
							else
							{
								list2.Add(node);
							}
							flag = true;
							break;
						}
						flag.Verify(flag, ExceptionGenerator.InvalidOperation, "found");
					}
					else
					{
						num = node.ClumpId;
						list2.Add(node);
					}
				}
				else if (num != clumpId)
				{
					list2.Add(node);
				}
				else
				{
					list.Add(node);
				}
			}
			int count2 = list.Count;
			if (count2 == diagramClump.Nodes.Count)
			{
				diagramClump.Clear();
				for (int j = 0; j < count2; j++)
				{
					diagramClump.AddNode(list[j]);
				}
			}
		}
	}

	private void UpdateClumpConnectionsForNode(Clump currentClump, Node node, Clump diagramClump)
	{
		bool flag = false;
		foreach (Terminal item in from t in node.Terminals
			where Terminal.IsInput(t) && t.IsConnected
			select t.ConnectedTerminal)
		{
			flag = true;
			Node parentNode = item.ParentNode;
			Clump clump = null;
			if (parentNode is BorderNode borderNode)
			{
				Node associatedStructureOrDiagram = borderNode.GetAssociatedStructureOrDiagram(item);
				clump = associatedStructureOrDiagram.GetAttribute(ClumpAttribute);
			}
			else
			{
				clump = parentNode.GetAttribute(ClumpAttribute);
			}
			if (currentClump != clump)
			{
				if (!currentClump.UpstreamClumps.Contains(clump))
				{
					currentClump.UpstreamClumps.Add(clump);
				}
				if (!clump.DownstreamClumps.Contains(currentClump))
				{
					clump.DownstreamClumps.Add(currentClump);
				}
			}
		}
		foreach (Node orderUpstreamNode in node.OrderUpstreamNodes)
		{
			flag = true;
			Clump attribute = orderUpstreamNode.GetAttribute(ClumpAttribute);
			if (currentClump != attribute)
			{
				if (!currentClump.UpstreamClumps.Contains(attribute))
				{
					currentClump.UpstreamClumps.Add(attribute);
				}
				if (!attribute.DownstreamClumps.Contains(currentClump))
				{
					attribute.DownstreamClumps.Add(currentClump);
				}
			}
		}
		if (!flag && currentClump != diagramClump)
		{
			if (!currentClump.UpstreamClumps.Contains(diagramClump))
			{
				currentClump.UpstreamClumps.Add(diagramClump);
			}
			if (!diagramClump.DownstreamClumps.Contains(currentClump))
			{
				diagramClump.DownstreamClumps.Add(currentClump);
			}
		}
	}
}
