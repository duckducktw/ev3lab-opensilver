using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class Unbundle : Node, IViewVerticalGrowNode, IViewNode, IViewConnectable, IViewElement, IVerticalGrowNode
{
	private const string InputClusterTerminalIdentifier = "cluster";

	private const string InputClusterTerminalDesc = "cluster";

	private const string ElementTerminalDescription = "element";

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

	public Unbundle()
	{
		Terminals.Insert(0, new NodeTerminal(Direction.Input, BuiltinDataType.Double, "cluster", "cluster", PrimitiveGeometries.Input1TerminalGeometry));
		Width = 28.0;
		this.SetVerticalChunkCount(2, GrowNodeResizeDirection.Bottom);
		this.RecalculateNodeHeight();
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Terminal GetInputClusterTerminal()
	{
		return Terminals[0];
	}

	public Terminal GetElementTerminal(int index)
	{
		index.Verify(index >= 0 && index < VerticalChunkCount, ExceptionGenerator.ArgumentOutOfRange, "index");
		return Terminals[FixedTerminalCount + index];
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
			virtualInstrumentVisitor.VisitUnbundle(this);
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
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		newTerminals.Add(new NodeTerminal(Direction.Output, BuiltinDataType.Double, "element", new TerminalGeometry(PrimitiveGeometries.Output1TerminalGeometry.Bounds, PrimitiveGeometries.Output1TerminalGeometry.RelativeHotspot)));
	}
}
