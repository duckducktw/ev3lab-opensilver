using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class Bundle : Node, IViewVerticalGrowNode, IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode
{
	private const string InputClusterTerminalIdentifier = "inCluster";

	private const string OutputClusterTerminalIdentifier = "outCluster";

	private const string InputClusterTerminalDesc = "cluster";

	private const string OutputClusterTerminalDesc = "output cluster";

	private const string ElementTerminalDescription = "element";

	private int _verticalChunkCount;

	public override bool Resizable => true;

	public double BottomMargin => 0.0;

	public double TopMargin => 14.0;

	public double VerticalChunkHeight => 14.0;

	public int FixedTerminalCount => 2;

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

	public Bundle()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "inCluster", "cluster", PrimitiveGeometries.Input1TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "outCluster", "output cluster", PrimitiveGeometries.Output1TerminalGeometry));
		Width = 28.0;
		this.SetVerticalChunkCount(1, GrowNodeResizeDirection.Bottom);
		this.RecalculateNodeHeight();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetInputClusterTerminal()
	{
		return Terminals[0];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetOutputClusterTerminal()
	{
		return Terminals[1];
	}

	public Terminal GetElementTerminal(int chunkNumber)
	{
		chunkNumber.Verify(chunkNumber >= 0 && chunkNumber < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "chunkNumber");
		return Terminals[FixedTerminalCount + chunkNumber];
	}

	public static string GetElementTerminalName(int chunk)
	{
		return VerticalGrowNodeExtensions.CreateTerminalIDString(chunk, 0);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitBundle(this);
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
		newTerminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "element", new TerminalGeometry(0.0, 0.0, 14.0, 14.0, 0.0, 0.5)));
	}
}
