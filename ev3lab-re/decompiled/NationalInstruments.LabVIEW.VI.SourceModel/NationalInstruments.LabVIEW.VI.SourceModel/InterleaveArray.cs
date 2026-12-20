using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class InterleaveArray : Node, IViewVerticalGrowNode, IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode
{
	public const string OutputArrayTerminalIdentifier = "outArray";

	private const string InputArrayTerminalDesc = "array";

	private const string OutputArrayTerminalDesc = "interleaved array";

	private int _verticalChunkCount;

	public override bool Resizable => true;

	public double BottomMargin => 0.0;

	public double TopMargin => 0.0;

	public double VerticalChunkHeight => 14.0;

	public int FixedTerminalCount => 1;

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

	public InterleaveArray()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "outArray", "interleaved array", PrimitiveGeometries.Output1TerminalGeometry));
		Width = 28.0;
		this.SetVerticalChunkCount(2, GrowNodeResizeDirection.Bottom);
		this.RecalculateNodeHeight();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetOutputArrayTerminal()
	{
		return Terminals[0];
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "TODO")]
	public Terminal GetInputArrayTerminal(int arrayNum)
	{
		arrayNum.Verify(arrayNum >= 0 && arrayNum < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "arrayNum");
		return Terminals[FixedTerminalCount + arrayNum];
	}

	public static string GetInputArrayTerminalName(int chunk)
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
			virtualInstrumentVisitor.VisitInterleaveArray(this);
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
		newTerminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", new TerminalGeometry(0.0, 0.0, 14.0, 14.0, 0.0, 0.5)));
	}
}
