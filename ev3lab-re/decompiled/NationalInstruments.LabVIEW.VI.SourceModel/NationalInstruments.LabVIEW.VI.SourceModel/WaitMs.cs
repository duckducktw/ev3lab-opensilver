using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Ms", Justification = "TODO")]
public class WaitMs : Node
{
	private const string MillisecondsToWaitTerminalName = "msToWait";

	private const string MillisecondsToWaitTerminalDesc = "milliseconds to wait";

	private const string MillisecondTimerValueTerminalName = "msTimerValue";

	private const string MillisecondTimerValueTerminalDesc = "millisecond timer value";

	public WaitMs()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.UInt32, "msToWait", "milliseconds to wait", PrimitiveGeometries.Input1TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.UInt32, "msTimerValue", "millisecond timer value", PrimitiveGeometries.Output1TerminalGeometry));
		Width = 28.0;
		Height = 14.0;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetMillisecondsToWaitTerminal()
	{
		return Terminals[0];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetMillisecondTimerValueTerminal()
	{
		return Terminals[1];
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitWaitMs(this);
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
