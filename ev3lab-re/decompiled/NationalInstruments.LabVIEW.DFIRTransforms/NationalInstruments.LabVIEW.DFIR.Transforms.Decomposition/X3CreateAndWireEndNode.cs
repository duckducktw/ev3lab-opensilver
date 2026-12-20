using System;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;

public class X3CreateAndWireEndNode : IDFIRTransform
{
	private IsTopLevelVI _isTopLevelVI;

	private ReportError _reportError;

	public X3CreateAndWireEndNode(IsTopLevelVI isTopLevelVI, ReportError reportError)
	{
		_isTopLevelVI = isTopLevelVI;
		_reportError = reportError;
	}

	public void Execute(VirtualInstrument dfirVI)
	{
		SparseAttributeToken<bool> orCreateNamedSparseAttributeToken = dfirVI.GetOrCreateNamedSparseAttributeToken<bool>("X3VIContainsAsynchDataLoggingCall");
		if (!dfirVI.GetAttribute(orCreateNamedSparseAttributeToken))
		{
			return;
		}
		if (dfirVI.VI.Name.EndsWith(".ev3p", StringComparison.Ordinal) && _isTopLevelVI(dfirVI.Name))
		{
			SparseAttributeToken<bool> orCreateNamedSparseAttributeToken2 = dfirVI.GetOrCreateNamedSparseAttributeToken<bool>("X3UnwiredSequenceOut");
			Diagram diagram = dfirVI.Diagrams[0];
			_ = diagram.Nodes;
			FlatSequenceFrame flatSequenceFrame = FlatSequenceFrame.Create(diagram);
			ConfigurableGlobal configurableGlobal = ConfigurableGlobal.Create(flatSequenceFrame.Diagram, "X3DatalogGlobalStopCondition", 1);
			Terminal terminal = configurableGlobal.Terminals[0];
			terminal.Direction = Direction.Input;
			terminal.DataType = BuiltinDataType.Boolean;
			Constant constant = Constant.Create(flatSequenceFrame.Diagram, true);
			Wire.Create(flatSequenceFrame.Diagram, constant.OutputTerminal, terminal);
			{
				foreach (Node node in diagram.Nodes)
				{
					if (node.GetAttribute(orCreateNamedSparseAttributeToken2))
					{
						Node.CreateOrderConnection(node, flatSequenceFrame);
					}
				}
				return;
			}
		}
		_reportError("X3UnlimitedDatalogInMyBlock");
	}
}
