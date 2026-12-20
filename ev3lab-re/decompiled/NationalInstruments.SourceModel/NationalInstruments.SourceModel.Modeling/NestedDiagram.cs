using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "TODO")]
[DebuggerDisplay("NestedDiagram, Id = {Identifier}, Bounds = {Bounds}")]
public class NestedDiagram : Diagram, IDiagramDescendant, IWireShapingElement
{
	public bool IsAutoGrowing { get; set; }

	public Structure Structure
	{
		get
		{
			if (Parent != null)
			{
				return (Structure)Parent;
			}
			return null;
		}
	}

	public IEnumerable<BorderNodeTerminal> AliasedTerminals => Terminals.Where((Terminal t) => t.IsAliased).OfType<BorderNodeTerminal>();

	public int Index
	{
		get
		{
			if (Structure != null)
			{
				return Structure.NestedDiagrams.IndexOf(this);
			}
			return -1;
		}
	}

	public bool IsFirstNestedDiagram
	{
		get
		{
			if (Structure != null)
			{
				return Structure.IsFirstNestedDiagram(this);
			}
			return false;
		}
	}

	public bool IsLastNestedDiagram
	{
		get
		{
			if (Structure != null)
			{
				return Structure.IsLastNestedDiagram(this);
			}
			return false;
		}
	}

	public NestedDiagram PreviousNestedDiagram
	{
		get
		{
			if (Structure != null)
			{
				return Structure.GetPreviousNestedDiagram(this, wrap: false);
			}
			return null;
		}
	}

	public NestedDiagram NextNestedDiagram
	{
		get
		{
			if (Structure != null)
			{
				return Structure.GetNextNestedDiagram(this, wrap: false);
			}
			return null;
		}
	}

	public virtual bool ShouldDiagramWidthResizeMoveElement => true;

	public string IdentifierFormat => "D{0}";

	public WireShapingWirePart EffectedWirePart => WireShapingWirePart.Terminal;

	private IEnumerable<WireableTerminal> TerminalsThatMayNotMoveWhenIResize
	{
		get
		{
			if (Parent is Structure)
			{
				IEnumerable<WireableTerminal> second = Children.Where((Element t) => t is IStructureBuiltIn && t is Node).SelectMany((Element t) => ((Node)t).WireableTerminals);
				return WireableTerminals.Concat(second);
			}
			return Enumerable.Empty<WireableTerminal>();
		}
	}

	public IEnumerable<WireJoint> EffectedJoints => TerminalsThatMayNotMoveWhenIResize.SelectMany((WireableTerminal t) => t.EffectedJoints);

	public NestedDiagram()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Width = 100.0;
		Height = 54.0;
		MinimumSize = new Size(54.0, 54.0);
	}

	public override void EnsureView(ValidationContext context)
	{
		EnsureView();
	}

	public override void EnsureView()
	{
		base.EnsureView();
	}

	internal void AutoGrowOnTransactionEnd()
	{
		if (!IsAutoGrowing && TransactionManager != null)
		{
			IsAutoGrowing = true;
			TransactionManager.OutermostTransactionEnding += TransactionManager_TransactionEnded;
		}
	}

	private void TransactionManager_TransactionEnded(object sender, TransactionEventArgs e)
	{
		if (TransactionManager != null)
		{
			AutoGrowIfNecessary();
			IsAutoGrowing = false;
			if (!IsAnyChildAutoGrowing(this))
			{
				TransactionManager.OutermostTransactionEnding -= TransactionManager_TransactionEnded;
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private bool IsAnyChildAutoGrowing(NestedDiagram nd)
	{
		foreach (Element child in nd.Children)
		{
			if (!(child is Structure))
			{
				continue;
			}
			foreach (NestedDiagram nestedDiagram in (child as Structure).NestedDiagrams)
			{
				if (nestedDiagram.IsAutoGrowing)
				{
					return true;
				}
				if (IsAnyChildAutoGrowing(nestedDiagram))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void AutoGrowIfNecessary()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		bool flag = false;
		if (Structure == null || !Structure.AutoGrow)
		{
			return;
		}
		double num = 0.0;
		double num2 = 0.0;
		double num3 = Width;
		double num4 = Height;
		foreach (IViewElement item in Children.OfType<IViewElement>())
		{
			if (!(item is Wire))
			{
				if (item.Left < num)
				{
					flag = true;
					num = item.Left;
				}
				Rect bounds = item.Bounds;
				if (bounds.Right > num3)
				{
					flag = true;
					Rect bounds2 = item.Bounds;
					num3 = bounds2.Right;
				}
				if (item.Top < num2)
				{
					flag = true;
					num2 = item.Top;
				}
				Rect bounds3 = item.Bounds;
				if (bounds3.Bottom > num4)
				{
					flag = true;
					Rect bounds4 = item.Bounds;
					num4 = bounds4.Bottom;
				}
			}
		}
		if (flag)
		{
			double num5 = 0.0 - num;
			double num6 = 0.0 - num2;
			double num7 = num3 - Width;
			double num8 = num4 - Height;
			double num9 = 14.0;
			if (num5 > 0.0)
			{
				num5 += num9;
				Structure.Left -= num5;
				Structure.Width += num5;
				Width += num5;
			}
			if (num6 > 0.0)
			{
				num6 += num9;
				Structure.Top -= num6;
				Structure.Height += num6;
				Height += num6;
			}
			if (num7 > 0.0)
			{
				num7 += num9;
				Structure.Width += num7;
				Width += num7;
			}
			if (num8 > 0.0)
			{
				num8 += num9;
				Structure.Height += num8;
				Height += num8;
			}
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Parent == null || Parent is Structure || Parent is MergeScript, "invalid parent");
		if (Parent != null)
		{
			foreach (Terminal terminal in Terminals)
			{
				context.Assert(terminal.Parent != null && terminal.Parent is BorderNode, "terminal must be border node terminal on a border node");
				context.Assert(((BorderNodeTerminal)terminal).Role == BorderNodeTerminalRole.Inner || ((BorderNodeTerminal)terminal).Role == BorderNodeTerminalRole.Sibling, "border node terminal role must be inner or sibling");
			}
		}
		return base.CheckModel(context);
	}

	public override bool Validate(ValidationContext context)
	{
		CheckView(context);
		return base.Validate(context);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "IsNodeInBounds", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "InBounds", Justification = "TODO")]
	public bool IsNodeInBounds(Node node)
	{
		if (!Children.Contains(node))
		{
			throw new InvalidOperationException("Can only check IsNodeInBounds for a child of a nested diagram.");
		}
		double num = Width - node.Width;
		double num2 = Height - node.Height;
		if (node.Left < 0.0 || node.Left > num || node.Top < 0.0 || node.Top > num2)
		{
			return false;
		}
		return true;
	}

	public sealed override Connectable GetConnectable(string identifier)
	{
		Connectable connectable = null;
		if (TryGetConnectable(identifier, out connectable))
		{
			return connectable;
		}
		throw new ArgumentException("No connectable", "identifier");
	}

	public sealed override Wireable GetWireable(string identifier)
	{
		Wireable wireable = null;
		if (TryGetWireable(identifier, out wireable))
		{
			return wireable;
		}
		throw new ArgumentException("No wireable", "identifier");
	}

	public sealed override bool TryGetConnectable(string identifier, out Connectable connectable)
	{
		if (base.TryGetConnectable(identifier, out connectable))
		{
			return true;
		}
		if (Parent is Structure)
		{
			connectable = Structure.BorderNodes.FirstOrDefault((BorderNode b) => b.Identifier == identifier);
			if (connectable != null)
			{
				return true;
			}
		}
		return false;
	}

	public sealed override bool TryGetWireable(string identifier, out Wireable wireable)
	{
		if (base.TryGetWireable(identifier, out wireable))
		{
			return true;
		}
		if (Parent is Structure)
		{
			wireable = Structure.BorderNodes.FirstOrDefault((BorderNode b) => b.Identifier == identifier);
			if (wireable != null)
			{
				return true;
			}
		}
		return false;
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
		foreach (BorderNodeTerminal item in AliasedTerminals.ToList())
		{
			item.Delete();
		}
	}

	protected internal override void OnParentChanged(Element oldParent)
	{
		base.OnParentChanged(oldParent);
		Diagram ancestorDiagram = Connectable.GetAncestorDiagram(oldParent);
		if (ancestorDiagram == AncestorDiagram)
		{
			return;
		}
		if (ancestorDiagram != null)
		{
			if (oldParent is Structure structure)
			{
				foreach (BorderNode borderNode in structure.BorderNodes)
				{
					RemoveDiagramDescendant(borderNode);
				}
			}
			ancestorDiagram.RemoveDiagramDescendant(this);
		}
		if (AncestorDiagram != null)
		{
			AncestorDiagram.AddDiagramDescendant(this);
			if (Parent is Structure)
			{
				foreach (BorderNode borderNode2 in Structure.BorderNodes)
				{
					AddDiagramDescendant(borderNode2);
				}
			}
		}
		foreach (Terminal terminal in Terminals)
		{
			terminal.Identifier = Identifier;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	protected internal override void OnChildInserted(Element child)
	{
		base.OnChildInserted(child);
		if (child is BorderNodeTerminal)
		{
			((BorderNodeTerminal)child).Identifier = Identifier;
		}
	}

	protected override bool OnIdentifierChanging(string newIdentifier)
	{
		if (AncestorDiagram != null && AncestorDiagram.HasDiagramDescendantIdentitifer(newIdentifier))
		{
			return false;
		}
		return base.OnIdentifierChanging(newIdentifier);
	}

	protected override void OnIdentifierChanged(string oldIdentifier)
	{
		base.OnIdentifierChanged(oldIdentifier);
		foreach (Terminal terminal in Terminals)
		{
			if (!terminal.Identifier.Equals(Identifier))
			{
				terminal.Identifier = Identifier;
			}
		}
	}

	protected override void OnParse(ContentState oldState)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		base.OnParse(oldState);
		double width = Width;
		Size minimumSize = MinimumSize;
		if (width < minimumSize.Width)
		{
			Size minimumSize2 = MinimumSize;
			Width = minimumSize2.Width;
		}
		double height = Height;
		Size minimumSize3 = MinimumSize;
		if (height < minimumSize3.Height)
		{
			Size minimumSize4 = MinimumSize;
			Height = minimumSize4.Height;
		}
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitNestedDiagram(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public RectOrthogonalDistance GetNearestOrthogonalDistance(DiagramPoint p)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		DiagramPoint diagramPoint = p.TransformTo(this);
		Rect bounds = Bounds;
		double width = bounds.Width;
		Rect bounds2 = Bounds;
		Rect rect = new Rect(0.0, 0.0, width, bounds2.Height);
		return rect.GetNearestOrthogonalDistance(diagramPoint.Point);
	}

	public Point GetJointOffset(WireJoint wireJoint)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		WireableTerminal wireableTerminal = TerminalsThatMayNotMoveWhenIResize.Where((WireableTerminal t) => t.Connected && t.ConnectedWireTerminal.Joint == wireJoint).FirstOrDefault();
		if (wireableTerminal != null)
		{
			Point val = wireableTerminal.TransformActualHotspot(wireJoint.Wire.Diagram);
			return new Point(val.X - wireJoint.X, val.Y - wireJoint.Y);
		}
		return new Point(0.0, 0.0);
	}
}
