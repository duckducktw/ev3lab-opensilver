using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class FormatIntoString : Node, IViewVerticalGrowNode, IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode
{
	private const string InitialStringTerminalIdentifier = "initString";

	private const string FormatStringTerminalIdentifier = "formatString";

	private const string ErrorInTerminalIdentifier = "errIn";

	private const string ResultingStringTerminalIdentifier = "outString";

	private const string ErrorOutTerminalIdentifier = "errOut";

	private const string InitialStringTerminalDesc = "initial string";

	private const string FormatStringTerminalDesc = "format string";

	private const string ErrorInTerminalDesc = "error in (no error)";

	private const string ResultingStringTerminalDesc = "resulting string";

	private const string InputTerminalDesc = "input";

	private const string ErrorOutTerminalDesc = "error out";

	private int _verticalChunkCount;

	public override bool Resizable => true;

	public double BottomMargin => 0.0;

	public double TopMargin => 42.0;

	public double VerticalChunkHeight => 14.0;

	public int FixedTerminalCount => 5;

	public int MinVerticalChunkCount => 1;

	public int TerminalsPerVerticalChunk => 1;

	public int VerticalChunkCount
	{
		get
		{
			return _verticalChunkCount;
		}
		set
		{
			int verticalChunkCount = _verticalChunkCount;
			_verticalChunkCount = value;
			TransactionRecruiter.EnlistPropertyItem(this, "VerticalChunkCount", verticalChunkCount, _verticalChunkCount, (int c, TransactionItemCallbackReason _) =>
			{
				_verticalChunkCount = c;
			}, TransactionHints.Semantic);
		}
	}

	public FormatIntoString()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.String, "initString", "initial string", PrimitiveGeometries.Input1TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "formatString", "format string", PrimitiveGeometries.Input3TerminalGeometry));
		Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.FromType(typeof(Error)), "errIn", "error in (no error)", PrimitiveGeometries.Input2TerminalGeometry));
		Terminals.Insert(3, new NodeTerminal(Direction.Output, BuiltinDataType.String, "outString", "resulting string", PrimitiveGeometries.Output1TerminalGeometry));
		Terminals.Insert(4, new NodeTerminal(Direction.Output, BuiltinDataType.FromType(typeof(Error)), "errOut", "error out", PrimitiveGeometries.Output2TerminalGeometry));
		Width = 28.0;
		this.SetVerticalChunkCount(1, GrowNodeResizeDirection.Bottom);
		this.RecalculateNodeHeight();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetInitialStringTerminal()
	{
		return Terminals[0];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetFormatStringTerminal()
	{
		return Terminals[1];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetErrorInTerminal()
	{
		return Terminals[2];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetResultingStringTerminal()
	{
		return Terminals[3];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetErrorOutTerminal()
	{
		return Terminals[4];
	}

	public Terminal GetInputTerminal(int chunkNumber)
	{
		chunkNumber.Verify(chunkNumber >= 0 && chunkNumber < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "chunkNumber");
		return Terminals[FixedTerminalCount + chunkNumber];
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public string GetInputTerminalName(int chunkNumber)
	{
		return VerticalGrowNodeExtensions.CreateTerminalIDString(chunkNumber, 0);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitFormatIntoString(this);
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

	public void CreateOneChunkOfTerminalsVertical(ref List<WireableTerminal> newTerminals)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		newTerminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.Double, "input", new TerminalGeometry(PrimitiveGeometries.Input1TerminalGeometry.Bounds, PrimitiveGeometries.Input1TerminalGeometry.RelativeHotspot)));
	}
}
