using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ReshapeArray : Node, IViewVerticalGrowNode, IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode
{
	private const string InputArrayTerminalIdentifier = "inArray";

	private const string OutputArrayTerminalIdentifier = "outArray";

	private const string InputArrayTerminalDesc = "n-dim array";

	private const string OutputArrayTerminalDesc = "m-dim array";

	private const string DimensionSizeTerminalDesc = "dimension size";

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

	public ReshapeArray()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "inArray", "n-dim array", PrimitiveGeometries.Input1TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "outArray", "m-dim array", PrimitiveGeometries.Output1TerminalGeometry));
		Width = 28.0;
		this.SetVerticalChunkCount(1, GrowNodeResizeDirection.Bottom);
		this.RecalculateNodeHeight();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetInputArrayTerminal()
	{
		return Terminals[0];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetOutputArrayTerminal()
	{
		return Terminals[1];
	}

	public Terminal GetDimensionSizeTerminal(int dimension)
	{
		dimension.Verify(dimension >= 0 && dimension < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "dimension");
		return Terminals[FixedTerminalCount + dimension];
	}

	public static string GetDimensionSizeTerminalName(int chunk)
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
			virtualInstrumentVisitor.VisitReshapeArray(this);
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
		newTerminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "dimension size", new TerminalGeometry(0.0, 0.0, 14.0, 14.0, 0.0, 0.5)));
	}
}
