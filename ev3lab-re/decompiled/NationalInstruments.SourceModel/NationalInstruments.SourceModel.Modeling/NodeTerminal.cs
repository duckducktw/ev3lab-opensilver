using System;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling;

public class NodeTerminal : WireableTerminal
{
	public Node Node
	{
		get
		{
			if (Parent != null)
			{
				return (Node)Parent;
			}
			return null;
		}
	}

	public override bool IsAliased => false;

	public override Connectable AliasParent => null;

	public override Diagram Diagram
	{
		get
		{
			if (Parent != null && Node.Parent != null)
			{
				return Node.Diagram;
			}
			return null;
		}
	}

	public override TerminalSide Side
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			Point actualHotspot = ActualHotspot;
			double y = actualHotspot.Y;
			double height = Node.Height;
			Point actualHotspot2 = ActualHotspot;
			double num = Math.Abs(height - actualHotspot2.Y);
			Point actualHotspot3 = ActualHotspot;
			double x = actualHotspot3.X;
			double width = Node.Width;
			Point actualHotspot4 = ActualHotspot;
			double val = Math.Abs(width - actualHotspot4.X);
			double num2 = Math.Min(y, Math.Min(num, Math.Min(x, val)));
			if (num2 == y)
			{
				return TerminalSide.Top;
			}
			if (num2 == num)
			{
				return TerminalSide.Bottom;
			}
			if (num2 == x)
			{
				return TerminalSide.Left;
			}
			return TerminalSide.Right;
		}
	}

	public NodeTerminal()
	{
	}

	public NodeTerminal(Direction direction, IDataType dataType, string identifier, string name, Rect bounds, Point hotPoint)
		: base(direction, dataType, identifier, name, bounds, hotPoint)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
	}

	public NodeTerminal(Direction direction, IDataType dataType, string identifier, string name, TerminalGeometry geometry)
		: base(direction, dataType, identifier, name, geometry)
	{
	}

	public NodeTerminal(Direction direction, IDataType dataType, string name, TerminalGeometry geometry)
		: base(direction, dataType, name, name, geometry)
	{
	}

	public override Point TransformActualHotspot(Diagram diagram)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		return Node.TransformPoint(ActualHotspot, diagram);
	}

	public override bool IsEquivalentForUpdateTerminals(Terminal other)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (!base.IsEquivalentForUpdateTerminals(other))
		{
			return false;
		}
		if (other is NodeTerminal nodeTerminal && Bounds == nodeTerminal.Bounds)
		{
			return RelativeHotspot == nodeTerminal.RelativeHotspot;
		}
		return false;
	}

	public override void CopyOtherIntoThisForUpdateTerminals(Terminal other)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		base.CopyOtherIntoThisForUpdateTerminals(other);
		if (other is NodeTerminal nodeTerminal)
		{
			Bounds = nodeTerminal.Bounds;
			RelativeHotspot = nodeTerminal.RelativeHotspot;
		}
	}

	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Parent == null || Parent is Node || Parent is MergeScript, "invalid parent");
		return base.CheckModel(context);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitNodeTerminal(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}
}
