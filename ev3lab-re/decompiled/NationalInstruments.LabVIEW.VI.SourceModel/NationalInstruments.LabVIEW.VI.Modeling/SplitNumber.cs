using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Modeling;

public class SplitNumber : Node
{
	public Terminal XTerminal => Terminals[0];

	public Terminal HighOfXTerminal => Terminals[1];

	public Terminal LowOfXTerminal => Terminals[2];

	public SplitNumber()
	{
		Width = 28.0;
		Height = 28.0;
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.UInt32, "x", PrimitiveGeometries.Output1TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.UInt16, "high(x)", PrimitiveGeometries.Input2TerminalGeometry));
		Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.UInt16, "low(x)", PrimitiveGeometries.Input1TerminalGeometry));
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitSplitNumber(this);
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
