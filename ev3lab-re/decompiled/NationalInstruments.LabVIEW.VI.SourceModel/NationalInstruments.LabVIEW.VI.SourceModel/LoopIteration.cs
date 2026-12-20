using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class LoopIteration : LoopBuiltIn
{
	private static readonly TerminalGeometry _sharedTerminalGeometry = new TerminalGeometry(0.0, 0.0, 14.0, 14.0, 1.0, 0.5);

	public LoopIteration()
	{
		Width = 14.0;
		Height = 14.0;
		Terminals.Add(new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "Output", "index", _sharedTerminalGeometry));
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitLoopIteration(this);
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.After)
			{
				base.AcceptVisitor(visitor);
			}
		}
		else
		{
			base.AcceptVisitor(visitor);
		}
	}

	public static void MoveToDefaultLocation(Loop loop)
	{
		if (loop.Iteration != null)
		{
			Diagram nestedDiagram = loop.NestedDiagram;
			loop.Iteration.Top = nestedDiagram.Height - loop.Iteration.Height - 7.0;
			loop.Iteration.Left = 7.0;
		}
	}
}
