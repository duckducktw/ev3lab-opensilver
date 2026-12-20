using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class DeleteFromArray : Node, IRankAdaptiveNode
{
	private const string InputArrayTerminalIdentifier = "inArray";

	private const string LengthTerminalIdentifier = "length";

	private const string OutputArrayTerminalIdentifier = "outArray";

	private const string DeletedPortionTerminalIdentifier = "deleted";

	private const string InputArrayTerminalDesc = "n-dim array";

	private const string LengthTerminalDesc = "length (1)";

	private const string OutputArrayTerminalDesc = "array w/ subset deleted";

	private const string DeletedPortionTerminalDesc = "deleted portion";

	private const string IndexTerminalIdentifierFormat = "index{0}";

	private const string IndexTerminalDescFormat = "index {0}";

	private const int FixedTerminalCount = 4;

	private int _rank;

	public int Rank
	{
		get
		{
			return _rank;
		}
		set
		{
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			if (_rank == value)
			{
				return;
			}
			int rank = _rank;
			int num = value - rank;
			bool flag = true;
			int num2 = rank;
			if (num < 0)
			{
				flag = false;
				num2 = rank + num;
			}
			if (flag)
			{
				for (int i = 0; i < num; i++)
				{
					int index = 4 + num2 + i;
					string identifier = string.Format(CultureInfo.InvariantCulture, "index{0}", new object[1] { rank + i });
					string name = string.Format(CultureInfo.InvariantCulture, "index {0}", new object[1] { rank + i });
					NodeTerminal item = new NodeTerminal(Direction.Input, BuiltinDataType.Int32, identifier, name, new Rect(0.0, 0.0, 14.0, 14.0), new Point(0.0, 0.5));
					Terminals.Insert(index, item);
				}
			}
			else
			{
				int index2 = 4 + num2;
				for (int j = 0; j < Math.Abs(num); j++)
				{
					Terminals.RemoveAt(index2);
				}
			}
			for (int k = 4; k < NodeTerminals.Count; k++)
			{
				NodeTerminals[k].Top = 14.0 * (double)(k - 2);
			}
			_rank = value;
			TransactionRecruiter.EnlistPropertyItem(this, "Rank", rank, value, (int r, TransactionItemCallbackReason _) =>
			{
				_rank = r;
			}, TransactionHints.Semantic);
			Height = 28.0 + 14.0 * (double)Rank;
		}
	}

	public DeleteFromArray()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.DoubleArray1D, "inArray", "n-dim array", PrimitiveGeometries.Input1TerminalGeometry));
		Terminals.Insert(1, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, "length", "length (1)", PrimitiveGeometries.Input2TerminalGeometry));
		Terminals.Insert(2, new NodeTerminal(Direction.Output, BuiltinDataType.DoubleArray1D, "outArray", "array w/ subset deleted", PrimitiveGeometries.Output1TerminalGeometry));
		Terminals.Insert(3, new NodeTerminal(Direction.Output, BuiltinDataType.Double, "deleted", "deleted portion", PrimitiveGeometries.Output2TerminalGeometry));
		string identifier = string.Format(CultureInfo.InvariantCulture, "index{0}", new object[1] { 0 });
		string name = string.Format(CultureInfo.InvariantCulture, "index {0}", new object[1] { 0 });
		Terminals.Insert(4, new NodeTerminal(Direction.Input, BuiltinDataType.Int32, identifier, name, PrimitiveGeometries.Input3TerminalGeometry));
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
	public Terminal GetLengthTerminal()
	{
		return Terminals[1];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetOutputArrayTerminal()
	{
		return Terminals[2];
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetDeletedPortionTerminal()
	{
		return Terminals[3];
	}

	public Terminal GetIndexTerminal(int index)
	{
		index.Verify(index >= 0 && index < Rank, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals[4 + index];
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor is IVirtualInstrumentVisitor virtualInstrumentVisitor)
		{
			if (virtualInstrumentVisitor.BaseCalling == ElementVisitorBaseCalling.Before)
			{
				base.AcceptVisitor(visitor);
			}
			virtualInstrumentVisitor.VisitDeleteFromArray(this);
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
