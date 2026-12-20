using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class IsGreaterOrEqual : ComparisonNode
{
	public Terminal InputXTerminal => Terminals[2];

	public Terminal InputYTerminal => Terminals[1];

	public Terminal OutputTerminal => Terminals[0];

	public IsGreaterOrEqual()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "x >= y?", PrimitiveGeometries.ShiftedOutputTerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "y", PrimitiveGeometries.Input2TerminalGeometry));
		Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input1TerminalGeometry));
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
			virtualInstrumentVisitor.VisitIsGreaterOrEqual(this);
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
