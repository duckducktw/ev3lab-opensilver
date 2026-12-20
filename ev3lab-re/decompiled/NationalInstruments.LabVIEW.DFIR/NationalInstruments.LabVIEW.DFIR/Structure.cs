using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Structure", Justification = "TODO")]
public abstract class Structure : Node
{
	private List<BorderNode> _borderNodes;

	private List<Diagram> _diagrams;

	private List<Tunnel> _tunnels;

	public ReadOnlyCollection<BorderNode> BorderNodes => _borderNodes.AsReadOnly();

	public override bool CausesRuntimeSideEffects
	{
		get
		{
			if (!BorderNodes.Any((BorderNode innerBorderNode) => innerBorderNode.CausesRuntimeSideEffects))
			{
				return Diagrams.Any((Diagram innerDiagram) => innerDiagram.CausesRuntimeSideEffects);
			}
			return true;
		}
	}

	public override bool CausesVIInvariantSideEffects
	{
		get
		{
			if (!BorderNodes.Any((BorderNode innerBorderNode) => innerBorderNode.CausesVIInvariantSideEffects))
			{
				return Diagrams.Any((Diagram innerDiagram) => innerDiagram.CausesVIInvariantSideEffects);
			}
			return true;
		}
	}

	public ReadOnlyCollection<Diagram> Diagrams => _diagrams.AsReadOnly();

	public override bool ReliesOnRuntimeState
	{
		get
		{
			if (!BorderNodes.Any((BorderNode innerBorderNode) => innerBorderNode.ReliesOnRuntimeState))
			{
				return Diagrams.Any((Diagram innerDiagram) => innerDiagram.ReliesOnRuntimeState);
			}
			return true;
		}
	}

	public override bool ReliesOnVIInvariantState
	{
		get
		{
			if (!BorderNodes.Any((BorderNode innerBorderNode) => innerBorderNode.ReliesOnVIInvariantState))
			{
				return Diagrams.Any((Diagram innerDiagram) => innerDiagram.ReliesOnVIInvariantState);
			}
			return true;
		}
	}

	public ReadOnlyCollection<Tunnel> Tunnels => _tunnels.AsReadOnly();

	protected Structure(Diagram parentDiagram)
		: base(parentDiagram)
	{
		_borderNodes = new List<BorderNode>();
		_diagrams = new List<Diagram>();
		_tunnels = new List<Tunnel>();
		_diagrams.Add(new Diagram(this, 0));
	}

	protected Structure(Diagram newParentDiagram, Structure nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		_borderNodes = new List<BorderNode>(nodeToCopy.BorderNodes.Count);
		_diagrams = new List<Diagram>(nodeToCopy.Diagrams.Count);
		_tunnels = new List<Tunnel>(nodeToCopy.Tunnels.Count);
	}

	internal void AssociateBorderNodeTerminals(BorderNode copiedBorderNode, BorderNode nodeToCopy)
	{
		Structure parentStructure = nodeToCopy.ParentStructure;
		for (int i = 0; i < parentStructure.Terminals.Count; i++)
		{
			Terminal terminal = parentStructure.Terminals[i];
			if (terminal.ParentNode == nodeToCopy)
			{
				Terminal terminal2 = copiedBorderNode.Terminals[terminal.Index];
				AssociateTerminal(terminal2, i);
			}
		}
		int count = Diagrams.Count;
		for (int j = 0; j < count; j++)
		{
			_diagrams[j].AssociateBorderNodeTerminals(copiedBorderNode, nodeToCopy, nodeToCopy.ParentStructure.Diagrams[j]);
		}
	}

	internal void AssociateBorderNode(BorderNode borderNode)
	{
		borderNode.VerifyArgumentIsNotNull("borderNode");
		_borderNodes.Add(borderNode);
	}

	internal void AssociateTunnel(Tunnel tunnel)
	{
		tunnel.VerifyArgumentIsNotNull("tunnel");
		_tunnels.Add(tunnel);
	}

	internal void CloneDiagrams(Structure structureToCopy, NodeCopyInfo copyInfo)
	{
		for (int i = 0; i < structureToCopy.Diagrams.Count; i++)
		{
			Diagram item = (Diagram)structureToCopy.Diagrams[i].CopyNodeInto(this, copyInfo);
			_diagrams.Insert(i, item);
		}
	}

	internal void CloneBorderNodes(Structure structureToCopy, NodeCopyInfo copyInfo)
	{
		for (int i = 0; i < structureToCopy.BorderNodes.Count; i++)
		{
			BorderNode borderNode = structureToCopy.BorderNodes[i];
			BorderNode copiedBorderNode = (BorderNode)borderNode.CopyNodeInto(this, copyInfo);
			AssociateBorderNodeTerminals(copiedBorderNode, structureToCopy.BorderNodes[i]);
		}
	}

	internal void CopyContents(Structure structureToCopy, NodeCopyInfo copyInfo)
	{
		for (int i = 0; i < structureToCopy._diagrams.Count; i++)
		{
			_diagrams[i].CopyContents(structureToCopy._diagrams[i], copyInfo);
		}
	}

	protected Diagram CreateDiagram()
	{
		Diagram diagram = new Diagram(this, Diagrams.Count);
		_diagrams.Add(diagram);
		foreach (BorderNode borderNode in BorderNodes)
		{
			borderNode.AddDiagram(diagram);
		}
		return diagram;
	}

	public Tunnel CreateTunnel(Direction direction, TunnelIndexingMode indexingMode, IDataType outerType, IDataType innerType)
	{
		return new Tunnel(this, direction, indexingMode, outerType, innerType);
	}

	private void DestroyBorderNodes()
	{
		for (int num = BorderNodes.Count - 1; num >= 0; num--)
		{
			_borderNodes[num].Destroy();
		}
	}

	public override void Destroy()
	{
		DestroyBorderNodes();
		DestroyDiagramsAndInnerNodes();
		base.Destroy();
	}

	private void DestroyDiagramsAndInnerNodes()
	{
		for (int num = _diagrams.Count - 1; num >= 0; num--)
		{
			_diagrams[num].Destroy();
			_diagrams.RemoveAt(num);
		}
	}

	internal void DisassociateBorderNode(BorderNode borderNode)
	{
		borderNode.VerifyArgumentIsNotNull("borderNode");
		_borderNodes.Remove(borderNode);
	}

	internal void DisassociateTunnel(Tunnel tunnel)
	{
		tunnel.VerifyArgumentIsNotNull("tunnel");
		_tunnels.Remove(tunnel);
	}
}
