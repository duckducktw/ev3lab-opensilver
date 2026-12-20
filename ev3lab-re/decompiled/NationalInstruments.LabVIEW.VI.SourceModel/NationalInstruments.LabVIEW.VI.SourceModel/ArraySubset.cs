using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class ArraySubset : Node, IRankAdaptiveNode
{
	private const string InputArrayTerminalIdentifier = "array";

	private const string OutputArrayTerminalIdentifier = "subarray";

	private const string IndexTerminalIdentifierFormat = "index{0}";

	private const string LengthTerminalIdentifierFormat = "length{0}";

	private const string InputArrayTerminalDesc = "array";

	private const string OutputArrayTerminalDesc = "subarray";

	private const string IndexTerminalDesc = "index (0)";

	private const string LengthTerminalDesc = "length (rest)";

	private const int FixedTerminalCount = 2;

	private int _rank;

	public int Rank
	{
		get
		{
			return _rank;
		}
		set
		{
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			if (_rank == value)
			{
				return;
			}
			int rank = _rank;
			int num = value - rank;
			bool flag = true;
			int num2 = 2 * rank;
			if (num < 0)
			{
				flag = false;
				num2 = 2 * (rank + num);
			}
			if (flag)
			{
				for (int i = 0; i < num; i++)
				{
					int num3 = 2 + num2 + 2 * i;
					string identifier = string.Format(CultureInfo.InvariantCulture, "index{0}", new object[1] { rank + i });
					NodeTerminal item = new NodeTerminal(Direction.Input, BuiltinDataType.Int32, identifier, "index (0)", new Rect(0.0, 0.0, 14.0, 14.0), new Point(0.0, 0.5));
					Terminals.Insert(num3, item);
					num3++;
					identifier = string.Format(CultureInfo.InvariantCulture, "length{0}", new object[1] { rank + i });
					item = new NodeTerminal(Direction.Input, BuiltinDataType.Int32, identifier, "length (rest)", new Rect(0.0, 0.0, 14.0, 14.0), new Point(0.0, 0.5));
					Terminals.Insert(num3, item);
				}
			}
			else
			{
				int index = 2 + num2;
				for (int j = 0; j < Math.Abs(num); j++)
				{
					Terminals.RemoveAt(index);
					Terminals.RemoveAt(index);
				}
			}
			for (int k = 2; k < NodeTerminals.Count; k++)
			{
				NodeTerminals[k].Top = 14.0 * (double)(k - 1);
			}
			_rank = value;
			TransactionRecruiter.EnlistPropertyItem(this, "Rank", rank, value, (int r, TransactionItemCallbackReason _) =>
			{
				_rank = r;
			}, TransactionHints.Semantic);
			Height = 14.0 + 28.0 * (double)Rank;
		}
	}

	public ArraySubset()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "array", "array", PrimitiveGeometries.Input1TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "subarray", "subarray", PrimitiveGeometries.Output1TerminalGeometry));
		string identifier = string.Format(CultureInfo.InvariantCulture, "index{0}", new object[1] { 0 });
		Terminals.Insert(2, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, identifier, "index (0)", PrimitiveGeometries.Input2TerminalGeometry));
		identifier = string.Format(CultureInfo.InvariantCulture, "length{0}", new object[1] { 0 });
		Terminals.Insert(3, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, identifier, "length (rest)", PrimitiveGeometries.Input3TerminalGeometry));
		_rank = 1;
		Width = 28.0;
		Height = 42.0;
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
		return Terminals[2 + 2 * dimension];
	}

	public Terminal GetLengthTerminal(int dimension)
	{
		dimension.Verify(dimension >= 0 && dimension < Rank, ExceptionGenerator.ArgumentOutOfRange, "dimension");
		return Terminals[2 + 2 * dimension + 1];
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitArraySubset(this);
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
}
