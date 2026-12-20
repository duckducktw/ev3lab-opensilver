using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ArrayIndex : Node, IViewVerticalGrowNode, IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode, IRankAdaptiveNode
{
	private const string InputArrayTerminalIdentifier = "array";

	private const string InputArrayTerminalDesc = "n-dimension array";

	private const string IndexTerminalDesc = "index";

	private const string ElementTerminalDesc = "element";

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

	public double VerticalChunkHeight => 14.0 * (double)Rank;

	public int FixedTerminalCount => 1;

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

	public ArrayIndex()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", "n-dimension array", new Rect(0.0, 0.0, 14.0, 14.0), new Point(0.0, 0.5)));
		_rank = 1;
		Width = 28.0;
		this.SetVerticalChunkCount(1, GrowNodeResizeDirection.Bottom);
		this.RecalculateNodeHeight();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public static string GetInputArrayTerminalIdentifier()
	{
		return "array";
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetInputArrayTerminal()
	{
		return Terminals[0];
	}

	public static string GetIndexTerminalIdentifier(int chunk, int dimension)
	{
		return VerticalGrowNodeExtensions.CreateTerminalIDString(chunk, dimension);
	}

	public Terminal GetIndexTerminal(int chunk, int dimension)
	{
		chunk.Verify(chunk >= 0 && chunk < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		dimension.Verify(dimension >= 0 && dimension < Rank, ExceptionGenerator.ArgumentOutOfRange, "dimension");
		int num = Rank + 1;
		return Terminals[FixedTerminalCount + chunk * num + dimension];
	}

	public string GetElementTerminalIdentifier(int chunk)
	{
		chunk.Verify(chunk >= 0 && chunk < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		return VerticalGrowNodeExtensions.CreateTerminalIDString(chunk, Rank);
	}

	public NodeTerminal GetElementTerminal(int chunk)
	{
		chunk.Verify(chunk >= 0 && chunk < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		int num = Rank + 1;
		int rank = Rank;
		return NodeTerminals[FixedTerminalCount + chunk * num + rank];
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitArrayIndex(this);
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

	[SuppressMessage("Microsoft.Usage", "CA2233:OperationsShouldNotOverflow", MessageId = "oldRank+1", Justification = "Rank should never overflow")]
	private bool AdaptTerminalsToRank(int oldRank, int newRank)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		int num = oldRank + 1;
		int num2 = newRank + 1;
		int verticalChunkCount = VerticalChunkCount;
		int num3 = newRank - oldRank;
		bool flag = true;
		int num4 = oldRank;
		if (num3 < 0)
		{
			flag = false;
			num4 = oldRank + num3;
		}
		for (int num5 = verticalChunkCount - 1; num5 >= 0; num5--)
		{
			if (flag)
			{
				for (int i = 0; i < num3; i++)
				{
					int index = FixedTerminalCount + num * num5 + num4 + i;
					NodeTerminal item = new NodeTerminal(Direction.Input, BuiltinDataType.Int32, GetIndexTerminalIdentifier(num5, oldRank + i), "index", new Rect(0.0, 0.0, 14.0, 14.0), new Point(0.0, 0.5));
					Terminals.Insert(index, item);
				}
			}
			else
			{
				int index2 = FixedTerminalCount + num * num5 + num4;
				for (int j = 0; j < Math.Abs(num3); j++)
				{
					Terminals.RemoveAt(index2);
				}
			}
		}
		for (int k = 0; k < verticalChunkCount; k++)
		{
			int num6 = FixedTerminalCount + num2 * k;
			double num7 = (double)(FixedTerminalCount + newRank * k) * 14.0;
			for (int l = 0; l < newRank; l++)
			{
				NodeTerminals[num6].Top = num7;
				num6++;
				num7 += 14.0;
			}
			NodeTerminal elementTerminal = GetElementTerminal(k);
			elementTerminal.Identifier = VerticalGrowNodeExtensions.CreateTerminalIDString(k, newRank);
			double top = (double)(FixedTerminalCount + newRank * k) * 14.0;
			elementTerminal.Top = top;
		}
		this.RecalculateNodeHeight();
		return true;
	}

	public void CreateOneChunkOfTerminalsVertical(ref List<WireableTerminal> newTerminals)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		int rank = Rank;
		for (int i = 0; i < rank; i++)
		{
			newTerminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "index", new TerminalGeometry(0.0, (double)i * 14.0, 14.0, 14.0, 0.0, 0.5)));
		}
		newTerminals.Add(new NodeTerminal(Direction.Output, BuiltinDataType.Double, "element", new TerminalGeometry(PrimitiveGeometries.Output1TerminalGeometry.Bounds, PrimitiveGeometries.Output1TerminalGeometry.RelativeHotspot)));
	}
}
