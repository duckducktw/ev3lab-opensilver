using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class InsertIntoArray : Node, IViewVerticalGrowNode, IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode, IRankAdaptiveNode
{
	private const string InputArrayTerminalIdentifier = "inArray";

	private const string OutputArrayTerminalIdentifier = "outArray";

	private const string IndexTerminalIdFormat = "index{0}";

	private const string InputArrayTerminalDesc = "n-dim array";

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

	public double TopMargin => 14.0 * (double)(Rank + 1);

	public double VerticalChunkHeight => 14.0;

	public int FixedTerminalCount => 2 + Rank;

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

	public InsertIntoArray()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "inArray", "n-dim array", PrimitiveGeometries.Input1TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "outArray", "output array", PrimitiveGeometries.Output1TerminalGeometry));
		Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, GetIndexTerminalIdentifier(0), "index", PrimitiveGeometries.Input2TerminalGeometry));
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

	public Terminal GetIndexTerminal(int dimension)
	{
		dimension.Verify(dimension >= 0 && dimension < Rank, ExceptionGenerator.ArgumentOutOfRange, "dimension");
		return Terminals[dimension + 2];
	}

	public Terminal GetElementTerminal(int chunk)
	{
		chunk.Verify(chunk >= 0 && chunk < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "chunk");
		return Terminals[FixedTerminalCount + chunk];
	}

	public static string GetIndexTerminalIdentifier(int dimension)
	{
		return string.Format(CultureInfo.InvariantCulture, "index{0}", new object[1] { dimension });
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
			virtualInstrumentVisitor.VisitInsertIntoArray(this);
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

	[SuppressMessage("Microsoft.Usage", "CA2233:OperationsShouldNotOverflow", MessageId = "newRank+1", Justification = "newRank should never get big enough to overflow")]
	private bool AdaptTerminalsToRank(int oldRank, int newRank)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		int num = newRank - oldRank;
		bool flag = true;
		int num2 = oldRank + 2;
		if (num < 0)
		{
			flag = false;
			num2 += num;
		}
		if (flag)
		{
			for (int i = 0; i < num; i++)
			{
				int index = num2 + i;
				NodeTerminal item = new NodeTerminal(Direction.Input, BuiltinDataType.Int32, GetIndexTerminalIdentifier(oldRank + i), "index", new Rect(0.0, 0.0, 14.0, 14.0), new Point(0.0, 0.5));
				Terminals.Insert(index, item);
			}
		}
		else
		{
			for (int j = 0; j < Math.Abs(num); j++)
			{
				Terminals.RemoveAt(num2);
			}
		}
		for (int k = num2; k < NodeTerminals.Count; k++)
		{
			NodeTerminals[k].Top = (double)(k - 1) * 14.0;
		}
		this.RecalculateNodeHeight();
		return true;
	}

	public void CreateOneChunkOfTerminalsVertical(ref List<WireableTerminal> newTerminals)
	{
		newTerminals.Add(new NodeTerminal(Direction.Input, BuiltinDataType.Double, "new element/subarray", new TerminalGeometry(0.0, 0.0, 14.0, 14.0, 0.0, 0.5)));
	}
}
