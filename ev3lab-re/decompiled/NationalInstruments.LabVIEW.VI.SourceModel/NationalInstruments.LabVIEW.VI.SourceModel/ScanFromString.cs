using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ScanFromString : Node, IViewVerticalGrowNode, IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode
{
	private const string InputStringTerminalIdentifier = "inputString";

	private const string FormatStringTerminalIdentifier = "formatString";

	private const string InitialScanLocationTerminalIdentifier = "startLoc";

	private const string ErrorInTerminalIdentifier = "errIn";

	private const string RemainingStringTerminalIdentifier = "outString";

	private const string OffsetPastScanTerminalIdentifier = "offsetPastScan";

	private const string ErrorOutTerminalIdentifier = "errOut";

	private const string InputStringTerminalDesc = "input string";

	private const string FormatStringTerminalDesc = "format string";

	private const string InitialScanLocationTerminalDesc = "initial scan location";

	private const string ErrorInTerminalDesc = "error in (no error)";

	private const string RemainingStringTerminalDesc = "remaining string";

	private const string OffsetPastScanTerminalDesc = "offset past scan";

	private const string ErrorOutTerminalDesc = "error out";

	private const string DefaultTerminalDesc = "default (0 dbl)";

	private const string OutputTerminalDesc = "output";

	private int _verticalChunkCount;

	public override bool Resizable => true;

	public double BottomMargin => 0.0;

	public double TopMargin => 56.0;

	public double VerticalChunkHeight => 14.0;

	public int FixedTerminalCount => 7;

	public int MinVerticalChunkCount => 1;

	public int TerminalsPerVerticalChunk => 2;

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

	public ScanFromString()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.String, "inputString", "input string", PrimitiveGeometries.Input1TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.String, "formatString", "format string", PrimitiveGeometries.Input4TerminalGeometry));
		Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "startLoc", "initial scan location", PrimitiveGeometries.Input3TerminalGeometry));
		Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.FromType(typeof(Error)), "errIn", "error in (no error)", PrimitiveGeometries.Input2TerminalGeometry));
		Terminals.Insert(4, new NodeTerminal(Direction.Output, BuiltinDataType.String, "outString", "remaining string", PrimitiveGeometries.Output1TerminalGeometry));
		Terminals.Insert(5, new NodeTerminal(Direction.Output, BuiltinDataType.Int32, "offsetPastScan", "offset past scan", PrimitiveGeometries.Output3TerminalGeometry));
		Terminals.Insert(6, new NodeTerminal(Direction.Output, BuiltinDataType.FromType(typeof(Error)), "errOut", "error out", PrimitiveGeometries.Output2TerminalGeometry));
		Width = 28.0;
		this.SetVerticalChunkCount(1, GrowNodeResizeDirection.Bottom);
		this.RecalculateNodeHeight();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetInputStringTerminal()
	{
		return Terminals[0];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetFormatStringTerminal()
	{
		return Terminals[1];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetInitialScanLocationTerminal()
	{
		return Terminals[2];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetErrorInTerminal()
	{
		return Terminals[3];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetRemainingStringTerminal()
	{
		return Terminals[4];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetOffsetPastScanTerminal()
	{
		return Terminals[5];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetErrorOutTerminal()
	{
		return Terminals[6];
	}

	public Terminal GetDefaultTerminal(int chunkNumber)
	{
		chunkNumber.Verify(chunkNumber >= 0 && chunkNumber < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "chunkNumber");
		return Terminals[FixedTerminalCount + chunkNumber * TerminalsPerVerticalChunk];
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public string GetDefaultTerminalIdentifier(int chunkNumber)
	{
		return VerticalGrowNodeExtensions.CreateTerminalIDString(chunkNumber, 0);
	}

	public Terminal GetOutputTerminal(int chunkNumber)
	{
		chunkNumber.Verify(chunkNumber >= 0 && chunkNumber < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "chunkNumber");
		return Terminals[FixedTerminalCount + chunkNumber * TerminalsPerVerticalChunk + 1];
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public string GetOutputTerminalIdentifier(int chunkNumber)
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
			virtualInstrumentVisitor.VisitScanFromString(this);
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
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		newTerminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.Double, "default (0 dbl)", new TerminalGeometry(PrimitiveGeometries.Input1TerminalGeometry.Bounds, PrimitiveGeometries.Input1TerminalGeometry.RelativeHotspot)));
		newTerminals.Add(new NodeTerminal(Direction.Output, BuiltinDataType.Double, "output", new TerminalGeometry(PrimitiveGeometries.Output1TerminalGeometry.Bounds, PrimitiveGeometries.Output1TerminalGeometry.RelativeHotspot)));
	}
}
