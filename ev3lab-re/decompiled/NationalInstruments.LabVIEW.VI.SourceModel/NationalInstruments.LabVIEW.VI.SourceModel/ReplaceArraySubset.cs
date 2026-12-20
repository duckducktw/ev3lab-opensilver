using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ReplaceArraySubset : Node, IViewVerticalGrowNode, IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode, IRankAdaptiveNode
{
	private const string InputArrayTerminalIdentifier = "inArray";

	private const string OutputArrayTerminalIdentifier = "outArray";

	private const string InputArrayTerminalDesc = "n-dimension array";

	private const string OutputArrayTerminalDesc = "output array";

	private const string IndexTerminalDesc = "index";

	private const string ElementTerminalDesc = "new element/subarray";

	private int _verticalChunkCount;

	private int _rank;

	public override bool Resizable => true;

	public int Rank
	{
		get
		{
			return _rank;
		}
		set
		{
			int rank = _rank;
			if (value != rank)
			{
				_rank = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Rank", rank, value, (int r, TransactionItemCallbackReason _) =>
				{
					_rank = r;
				}, TransactionHints.Semantic);
				AdaptTerminalsToRank(rank, value);
			}
		}
	}

	public double BottomMargin => 0.0;

	public double TopMargin => 14.0;

	public double VerticalChunkHeight => (double)(Rank + 1) * 14.0;

	public int FixedTerminalCount => 2;

	public int MinVerticalChunkCount => 1;

	public int TerminalsPerVerticalChunk => Rank + 1;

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

	public ReplaceArraySubset()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "inArray", "n-dimension array", PrimitiveGeometries.Input1TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "outArray", "output array", PrimitiveGeometries.Output1TerminalGeometry));
		_rank = 1;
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

	public Terminal GetIndexTerminal(int chunk, int dimension)
	{
		chunk.Verify(chunk >= 0 && chunk < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		dimension.Verify(dimension >= 0 && dimension < Rank, ExceptionGenerator.ArgumentOutOfRange, "dimension");
		int num = Rank + 1;
		return Terminals[FixedTerminalCount + chunk * num + dimension];
	}

	public Terminal GetElementTerminal(int chunk)
	{
		chunk.Verify(chunk >= 0 && chunk < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		int num = Rank + 1;
		int rank = Rank;
		return Terminals[FixedTerminalCount + chunk * num + rank];
	}

	public static string GetIndexTerminalIdentifier(int chunk, int dimension)
	{
		return VerticalGrowNodeExtensions.CreateTerminalIDString(chunk, dimension);
	}

	public string GetElementTerminalIdentifier(int chunk)
	{
		return VerticalGrowNodeExtensions.CreateTerminalIDString(chunk, Rank);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitReplaceArraySubset(this);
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

	[SuppressMessage("Microsoft.Usage", "CA2233:OperationsShouldNotOverflow", MessageId = "newRank+1", Justification = "Rank should never overflow")]
	[SuppressMessage("Microsoft.Usage", "CA2233:OperationsShouldNotOverflow", MessageId = "oldRank+1", Justification = "Rank should never overflow")]
	private bool AdaptTerminalsToRank(int oldRank, int newRank)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		int num = oldRank + 1;
		int verticalChunkCount = VerticalChunkCount;
		int num2 = newRank - oldRank;
		bool flag = true;
		int num3 = oldRank;
		if (num2 < 0)
		{
			flag = false;
			num3 = oldRank + num2;
		}
		for (int num4 = verticalChunkCount - 1; num4 >= 0; num4--)
		{
			if (flag)
			{
				for (int i = 0; i < num2; i++)
				{
					int index = FixedTerminalCount + num * num4 + num3 + i;
					NodeTerminal item = new NodeTerminal(Direction.Input, BuiltinDataType.Int32, GetIndexTerminalIdentifier(num4, oldRank + i), "index", new Rect(0.0, 0.0, 14.0, 14.0), new Point(0.0, 0.5));
					Terminals.Insert(index, item);
				}
			}
			else
			{
				int index2 = FixedTerminalCount + num * num4 + num3;
				for (int j = 0; j < Math.Abs(num2); j++)
				{
					Terminals.RemoveAt(index2);
				}
			}
		}
		for (int k = FixedTerminalCount; k < NodeTerminals.Count; k++)
		{
			NodeTerminals[k].Top = (double)(k - 1) * 14.0;
		}
		for (int l = 0; l < verticalChunkCount; l++)
		{
			Terminal elementTerminal = GetElementTerminal(l);
			elementTerminal.Identifier = VerticalGrowNodeExtensions.CreateTerminalIDString(l, newRank);
		}
		this.RecalculateNodeHeight();
		return true;
	}

	public void CreateOneChunkOfTerminalsVertical(ref List<WireableTerminal> newTerminals)
	{
		int rank = Rank;
		double num = 14.0;
		for (int i = 0; i < rank; i++)
		{
			newTerminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "index", new TerminalGeometry(0.0, (double)i * num, 14.0, num, 0.0, 0.5)));
		}
		newTerminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.Double, "new element/subarray", new TerminalGeometry(0.0, (double)rank * 14.0, 14.0, num, 0.0, 0.5)));
	}
}
