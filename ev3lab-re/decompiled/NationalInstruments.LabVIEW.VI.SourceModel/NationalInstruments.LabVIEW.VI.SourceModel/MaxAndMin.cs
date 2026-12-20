using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class MaxAndMin : ComparisonNode
{
	public Terminal InputXTerminal => Terminals[3];

	public Terminal InputYTerminal => Terminals[2];

	public Terminal OutputMaxTerminal => Terminals[1];

	public Terminal OutputMinTerminal => Terminals[0];

	public MaxAndMin()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "min(x,y)", PrimitiveGeometries.Output2TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "max(x,y)", PrimitiveGeometries.Output1TerminalGeometry));
		Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", PrimitiveGeometries.Input2TerminalGeometry));
		Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
		Width = 28.0;
		Height = 28.0;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitMaxAndMin(this);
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
}
