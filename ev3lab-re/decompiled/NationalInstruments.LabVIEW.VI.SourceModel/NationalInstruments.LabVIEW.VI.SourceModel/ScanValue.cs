using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ScanValue : Node
{
	public ScanValue()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "value", PrimitiveGeometries.Output2TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.String, "output string", PrimitiveGeometries.Output1TerminalGeometry));
		Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "default (0 dbl)", PrimitiveGeometries.Input3TerminalGeometry));
		Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.String, "format string", PrimitiveGeometries.Input2TerminalGeometry));
		Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", PrimitiveGeometries.Input1TerminalGeometry));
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
			virtualInstrumentVisitor.VisitScanValue(this);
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

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetOutputValueTerminal()
	{
		return Terminals[0];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetOutputStringTerminal()
	{
		return Terminals[1];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetDefaultInputTerminal()
	{
		return Terminals[2];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetFormatStringTerminal()
	{
		return Terminals[3];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetInputStringTerminal()
	{
		return Terminals[4];
	}
}
