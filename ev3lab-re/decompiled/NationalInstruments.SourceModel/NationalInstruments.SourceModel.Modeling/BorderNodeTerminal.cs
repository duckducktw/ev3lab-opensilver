using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("BorderNodeTerminal, Id = {Identifier}, Name = {Name}, Bounds = {Bounds}, Hotspot = {RelativeHotspot}, Role = {Role}, Primary = {Primary}")]
public class BorderNodeTerminal : WireableTerminal
{
	private BorderNodeTerminalRole _role;

	private bool _primary;

	private int _group = -1;

	public BorderNode BorderNode
	{
		get
		{
			if (Parent != null)
			{
				return (BorderNode)Parent;
			}
			return null;
		}
	}

	public BorderNodeTerminalRole Role
	{
		get
		{
			return _role;
		}
		set
		{
			if (_role != value)
			{
				BorderNodeTerminalRole role = _role;
				_role = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Role", role, _role, (BorderNodeTerminalRole r, TransactionItemCallbackReason _) =>
				{
					_role = r;
				}, TransactionHints.Semantic | TransactionHints.Visual);
			}
		}
	}

	public bool Primary
	{
		get
		{
			return _primary;
		}
		set
		{
			if (_primary != value)
			{
				bool primary = _primary;
				_primary = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Primary", primary, _primary, (bool p, TransactionItemCallbackReason _) =>
				{
					_primary = p;
				}, TransactionHints.Semantic | TransactionHints.Visual);
			}
		}
	}

	public int Group
	{
		get
		{
			return _group;
		}
		set
		{
			if (_group != value)
			{
				int oldValue = _group;
				_group = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Group", oldValue, _group, (int g, TransactionItemCallbackReason _) =>
				{
					_group = g;
				}, TransactionHints.Semantic | TransactionHints.Visual);
			}
		}
	}

	public override bool IsAliased
	{
		get
		{
			if (BorderNode != null && BorderNode.Structure != null)
			{
				if (BorderNode.Structure.Terminals.Contains(this))
				{
					return true;
				}
				IEnumerable<NestedDiagram> source = BorderNode.Structure.NestedDiagrams.Where((NestedDiagram d) => d.Terminals.Contains(this));
				return source.Any();
			}
			return false;
		}
	}

	public override Connectable AliasParent
	{
		get
		{
			if (BorderNode != null && BorderNode.Structure != null)
			{
				if (BorderNode.Structure.Terminals.Contains(this))
				{
					return BorderNode.Structure;
				}
				IEnumerable<NestedDiagram> source = BorderNode.Structure.NestedDiagrams.Where((NestedDiagram d) => d.Terminals.Contains(this));
				return source.FirstOrDefault();
			}
			return null;
		}
	}

	public override Diagram Diagram
	{
		get
		{
			if (Parent == null || BorderNode.Parent == null)
			{
				return null;
			}
			Diagram result = null;
			if (IsStructureSide())
			{
				if (BorderNode.Structure.Parent is Diagram)
				{
					result = BorderNode.Structure.Diagram;
				}
			}
			else
			{
				result = FindDiagramInStructure();
			}
			return result;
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
			double height = BorderNode.Height;
			Point actualHotspot2 = ActualHotspot;
			double num = Math.Abs(height - actualHotspot2.Y);
			Point actualHotspot3 = ActualHotspot;
			double x = actualHotspot3.X;
			double width = BorderNode.Width;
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

	public BorderNodeTerminal()
	{
	}

	public BorderNodeTerminal(Direction direction, IDataType dataType, string identifier, string name, Rect bounds, Point hotPoint)
		: base(direction, dataType, identifier, name, bounds, hotPoint)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BorderNodeTerminal(Direction direction, IDataType dataType, string identifier, string name, TerminalGeometry geometry)
		: base(direction, dataType, identifier, name, geometry)
	{
	}

	public override Point TransformActualHotspot(Diagram diagram)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		if (Parent == null)
		{
			throw new InvalidOperationException("cannot request hot spot for a terminal not in a diagram");
		}
		if (diagram == null)
		{
			return BorderNode.TransformPointToOrigin(ActualHotspot);
		}
		return BorderNode.TransformPoint(ActualHotspot, diagram);
	}

	private bool IsStructureSide()
	{
		if (Parent == null)
		{
			return false;
		}
		if (BorderNode.Parent == null)
		{
			return false;
		}
		return BorderNode.Structure.Terminals.Contains(this);
	}

	private Diagram FindDiagramInStructure()
	{
		if (Parent == null)
		{
			return null;
		}
		if (BorderNode.Structure == null)
		{
			return null;
		}
		return BorderNode.Structure.NestedDiagrams.Where((NestedDiagram d) => d.Terminals.Contains(this)).FirstOrDefault();
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "BorderNode", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Parent == null || Parent is BorderNode || Parent is MergeScript, "invalid parent");
		context.Assert(Role != BorderNodeTerminalRole.Unknown, "invalid role");
		if (BorderNode != null)
		{
			context.Assert(((Role == BorderNodeTerminalRole.Outer || Role == BorderNodeTerminalRole.Inner) && BorderNode.Relationship == BorderNodeRelationship.AncestorToDescendant) || (Role == BorderNodeTerminalRole.Sibling && BorderNode.Relationship == BorderNodeRelationship.SiblingToSibling), "invalid role for BorderNode");
		}
		return base.CheckModel(context);
	}

	public override bool Validate(ValidationContext context)
	{
		CheckView(context);
		return base.Validate(context);
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
		if (IsAliased)
		{
			AliasParent.Terminals.RemoveAlias(this);
		}
	}

	public override void OnPropertyChanged(string propertyName)
	{
		if (propertyName.Equals("DataType") && Parent != null && Parent is Tunnel)
		{
			Parent.OnPropertyChanged("DataType");
		}
		base.OnPropertyChanged(propertyName);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitBorderNodeTerminal(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}
}
