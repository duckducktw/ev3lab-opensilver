using System;
using System.Collections.Generic;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;

public class X3RemoveCommentedCode : IDFIRTransform
{
	private SparseAttributeToken<bool> _unwiredSequenceAttribute;

	public void Execute(VirtualInstrument dfirVI)
	{
		if (dfirVI.Name.EndsWith(".ev3p", StringComparison.Ordinal))
		{
			_unwiredSequenceAttribute = dfirVI.GetOrCreateNamedSparseAttributeToken<bool>("X3UnwiredSequenceIn");
			CheckForCommentedCode(dfirVI);
		}
	}

	private void CheckForCommentedCode(Structure structure)
	{
		foreach (Diagram diagram in structure.Diagrams)
		{
			List<Node> list = new List<Node>();
			foreach (Node node in diagram.Nodes)
			{
				if (node.GetAttribute(_unwiredSequenceAttribute))
				{
					list.Add(node);
				}
				else if (node is Structure structure2)
				{
					CheckForCommentedCode(structure2);
				}
			}
			foreach (Node item in list)
			{
				CommentOutNode(item);
			}
		}
	}

	private static void CommentOutNode(Node node)
	{
		Diagram parentDiagram = node.ParentDiagram;
		foreach (Terminal terminal in node.Terminals)
		{
			if (terminal.IsConnected && terminal.Direction == Direction.Output)
			{
				Terminal connectedTerminal = terminal.ConnectedTerminal;
				terminal.Disconnect();
				connectedTerminal.ConnectTo(Constant.Create(parentDiagram, terminal.DataType.CreateDefaultValue()).OutputTerminal);
			}
		}
		node.UnwireAndDestroy();
	}
}
