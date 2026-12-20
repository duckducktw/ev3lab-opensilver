using System;
using System.Collections.Generic;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;

public class X3MapMailboxNameToIndex : IDFIRTransform
{
	public const string X3UserMailboxNameToken = "X3UserMailboxName";

	private SparseAttributeToken<object> _mailboxConstantToken;

	private HandleMailboxName _handleMailboxName;

	public X3MapMailboxNameToIndex(HandleMailboxName handleMailboxName)
	{
		_handleMailboxName = handleMailboxName;
	}

	public void Execute(VirtualInstrument dfirVI)
	{
		_mailboxConstantToken = dfirVI.GetOrCreateNamedSparseAttributeToken<object>("X3UserMailboxName");
		CheckForMailboxConstants(dfirVI);
	}

	private void CheckForMailboxConstants(Structure structure)
	{
		foreach (Diagram diagram in structure.Diagrams)
		{
			List<Constant> list = new List<Constant>();
			foreach (Node node in diagram.Nodes)
			{
				if (node.HasAttribute(_mailboxConstantToken))
				{
					Constant item = node as Constant;
					list.Add(item);
				}
				else if (node is Structure structure2)
				{
					CheckForMailboxConstants(structure2);
				}
			}
			foreach (Constant item2 in list)
			{
				Terminal connectedTerminal = item2.OutputTerminal.ConnectedTerminal;
				int num = _handleMailboxName(item2.GetAttribute(_mailboxConstantToken) as Tuple<string, IDataType>);
				item2.Destroy();
				Constant constant = Constant.Create(diagram, num, connectedTerminal.DataType);
				constant.OutputTerminal.ConnectTo(connectedTerminal);
			}
		}
	}
}
