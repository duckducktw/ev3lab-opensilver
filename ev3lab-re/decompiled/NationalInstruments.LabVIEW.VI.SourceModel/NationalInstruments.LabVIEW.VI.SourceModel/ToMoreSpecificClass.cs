using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ToMoreSpecificClass : Node
{
	private const string ReferenceInTerminalName = "ref";

	private const string ReferenceInTerminalDesc = "reference";

	private const string TargetClassInTerminalName = "classIn";

	private const string TargetClassInTerminalDesc = "target class";

	private const string ErrorInTerminalName = "errIn";

	private const string ErrorInTerminalDesc = "error in (no error)";

	private const string SpecificClassReferenceOutTerminalName = "classOut";

	private const string SpecificClassReferenceOutTerminalDesc = "specific class reference";

	private const string ErrorOutTerminalName = "errOut";

	private const string ErrorOutTerminalDesc = "error out";

	public ToMoreSpecificClass()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "ref", "reference", PrimitiveGeometries.Input1TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "classIn", "target class", PrimitiveGeometries.Input3TerminalGeometry));
		Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.FromType(typeof(Error)), "errIn", "error in (no error)", PrimitiveGeometries.Input2TerminalGeometry));
		Terminals.Insert(3, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "classOut", "specific class reference", PrimitiveGeometries.Output1TerminalGeometry));
		Terminals.Insert(4, new NodeTerminal(Direction.Output, BuiltinDataType.FromType(typeof(Error)), "errOut", "error out", PrimitiveGeometries.Output2TerminalGeometry));
		Width = 28.0;
		Height = 42.0;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetReferenceInTerminal()
	{
		return Terminals[0];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetTargetClassInTerminal()
	{
		return Terminals[1];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetErrorInTerminal()
	{
		return Terminals[2];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetSpecificClassReferenceOutTerminal()
	{
		return Terminals[3];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetErrorOutTerminal()
	{
		return Terminals[4];
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitToMoreSpecificClass(this);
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
