using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ConcatenateStrings : Node, IViewVerticalGrowNode, IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode
{
	private const string ConcatenatedStringTerminalIdentifier = "outString";

	private const string ConcatenatedStringTerminalDesc = "concatenated string";

	private const string InputTerminalDesc = "string";

	private int _verticalChunkCount;

	public override bool Resizable => true;

	public double BottomMargin => 0.0;

	public double TopMargin => 0.0;

	public double VerticalChunkHeight => 14.0;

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

	public int FixedTerminalCount => 1;

	public int MinVerticalChunkCount => 1;

	public int TerminalsPerVerticalChunk => 1;

	public ConcatenateStrings()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.String, "outString", "concatenated string", PrimitiveGeometries.Output1TerminalGeometry));
		Width = 28.0;
		this.SetVerticalChunkCount(2, GrowNodeResizeDirection.Bottom);
		this.RecalculateNodeHeight();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public static string GetConcatenatedStringTerminalIdentifier()
	{
		return "outString";
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetConcatenatedStringTerminal()
	{
		return Terminals[0];
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public string GetStringInputTerminalName(int index)
	{
		return VerticalGrowNodeExtensions.CreateTerminalIDString(index, 0);
	}

	public Terminal GetStringInputTerminal(int index)
	{
		index.Verify(index >= 0 && index < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals[FixedTerminalCount + index];
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitConcatenateStrings(this);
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
		newTerminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.String, "string", new TerminalGeometry(PrimitiveGeometries.Input1TerminalGeometry.Bounds, PrimitiveGeometries.Input1TerminalGeometry.RelativeHotspot)));
	}
}
