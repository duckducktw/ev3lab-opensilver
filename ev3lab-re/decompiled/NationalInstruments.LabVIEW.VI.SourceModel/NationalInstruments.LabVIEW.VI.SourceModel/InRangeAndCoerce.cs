using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class InRangeAndCoerce : ComparisonNode
{
	public Terminal OutputInRangeTerminal => Terminals[0];

	public Terminal OutputCoercedTerminal => Terminals[1];

	public Terminal InputLowerLimitTerminal => Terminals[2];

	public Terminal InputXTerminal => Terminals[3];

	public Terminal InputUpperLimitTerminal => Terminals[4];

	public InRangeAndCoerce()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Boolean, "In Range?", PrimitiveGeometries.Output2TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "coerced(x)", PrimitiveGeometries.Output1TerminalGeometry));
		Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "lower limit", PrimitiveGeometries.Input3TerminalGeometry));
		Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "x", PrimitiveGeometries.Input2TerminalGeometry));
		Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "upper limit", PrimitiveGeometries.Input1TerminalGeometry));
		Width = 28.0;
		Height = 42.0;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitInRangeAndCoerce(this);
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
