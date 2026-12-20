using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class DecimateArray : Node, IViewVerticalGrowNode, IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode
{
	private const string ArrayTerminalIdentifier = "array";

	private const string ArrayTerminalDesc = "array";

	private const string ElementsTerminalDesc = "decimated array";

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

	public DecimateArray()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", "array", PrimitiveGeometries.Input1TerminalGeometry));
		Width = 28.0;
		this.SetVerticalChunkCount(2, GrowNodeResizeDirection.Bottom);
		this.RecalculateNodeHeight();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetArrayTerminal()
	{
		return Terminals[0];
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "TODO")]
	public Terminal GetElementsTerminal(int elementsNum)
	{
		elementsNum.Verify(elementsNum >= 0 && elementsNum < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "elementsNum");
		return Terminals[FixedTerminalCount + elementsNum];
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
			virtualInstrumentVisitor.VisitDecimateArray(this);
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
		newTerminals.Add(new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "decimated array", new TerminalGeometry(14.0, 0.0, 14.0, 14.0, 1.0, 0.5)));
	}
}
