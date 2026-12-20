using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.DFIR;

public sealed class PluginNode : Node
{
	private string[] _terminalNamesInOrder;

	private Dictionary<string, Terminal> _terminalNameMap;

	private PluginNodeTerminalAssociator _associator;

	public override bool CausesRuntimeSideEffects
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override bool CausesVIInvariantSideEffects
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override bool IsYielding
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public IDecomposeImplementation DecomposeImplementation { get; private set; }

	public ITypePropagationImplementation TypePropagationImplementation { get; private set; }

	public override bool ReliesOnRuntimeState
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	public override bool ReliesOnVIInvariantState
	{
		get
		{
			throw new NotSupportedException();
		}
	}

	private PluginNode(Diagram parentDiagram, IDecomposeImplementation decomposeImplementation, ITypePropagationImplementation typePropImplementation, string[] terminalNamesInOrder)
		: base(parentDiagram)
	{
		decomposeImplementation.VerifyArgumentIsNotNull("plugInImplementation");
		terminalNamesInOrder.VerifyArgumentIsNotNull("terminalNamesInOrder");
		DecomposeImplementation = decomposeImplementation;
		TypePropagationImplementation = typePropImplementation;
		_terminalNamesInOrder = terminalNamesInOrder;
		_terminalNameMap = new Dictionary<string, Terminal>();
		int num = terminalNamesInOrder.Length;
		for (int i = 0; i < num; i++)
		{
			Terminal value = CreateTerminal(Direction.Unknown);
			_terminalNameMap[terminalNamesInOrder[i]] = value;
		}
		_associator = new PluginNodeTerminalAssociator(_terminalNamesInOrder);
	}

	private PluginNode(Diagram newParentDiagram, PluginNode nodeToCopy, NodeCopyInfo copyInfo)
		: base(newParentDiagram, nodeToCopy, copyInfo)
	{
		DecomposeImplementation = nodeToCopy.DecomposeImplementation;
		TypePropagationImplementation = nodeToCopy.TypePropagationImplementation;
	}

	protected internal override Node CopyNodeInto(Node newParentNode, NodeCopyInfo copyInfo)
	{
		return new PluginNode((Diagram)newParentNode, this, copyInfo);
	}

	public string GetTerminalNameByIndex(int index)
	{
		return _terminalNamesInOrder[index];
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Associator", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public PluginNodeTerminalAssociator GetTerminalAssociator()
	{
		return _associator;
	}

	public Terminal GetTerminalByName(string name)
	{
		return _terminalNameMap[name];
	}

	public static PluginNode Create(Diagram parentDiagram, IDecomposeImplementation decomposeImplementation, ITypePropagationImplementation typePropImplementation, string[] terminalNamesInOrder)
	{
		return new PluginNode(parentDiagram, decomposeImplementation, typePropImplementation, terminalNamesInOrder);
	}

	public override void AcceptVisitor(INodeVisitor visitor)
	{
		visitor.VisitPluginNode(this);
	}
}
