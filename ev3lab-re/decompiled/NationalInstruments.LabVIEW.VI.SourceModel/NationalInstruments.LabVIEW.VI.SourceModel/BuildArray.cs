using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class BuildArray : Node, IViewVerticalGrowNode, IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode
{
	private const string AppendedArrayTerminalIdentifier = "outArray";

	private const string AppendedArrayTerminalDesc = "appended array";

	private const string ElementTerminalDescription = "element";

	private int _verticalChunkCount;

	private bool _concatenateInputs;

	public bool ConcatenateInputs
	{
		get
		{
			return _concatenateInputs;
		}
		set
		{
			bool concatenateInputs = _concatenateInputs;
			_concatenateInputs = value;
			TransactionRecruiter.EnlistPropertyItem(this, "ConcatenateInputs", concatenateInputs, _concatenateInputs, (bool c, TransactionItemCallbackReason _) =>
			{
				_concatenateInputs = c;
			}, TransactionHints.Semantic);
		}
	}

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

	public BuildArray()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "outArray", "appended array", PrimitiveGeometries.Output1TerminalGeometry));
		_concatenateInputs = false;
		Width = 28.0;
		this.SetVerticalChunkCount(2, GrowNodeResizeDirection.Bottom);
		this.RecalculateNodeHeight();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetAppendedArrayTerminal()
	{
		return Terminals[0];
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Num", Justification = "TODO")]
	public Terminal GetElementTerminal(int elementNum)
	{
		elementNum.Verify(elementNum >= 0 && elementNum < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "elementNum");
		return Terminals[FixedTerminalCount + elementNum];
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
			virtualInstrumentVisitor.VisitBuildArray(this);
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
		newTerminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.Double, "element", new TerminalGeometry(0.0, 0.0, 14.0, 14.0, 0.0, 0.5)));
	}
}
