using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("Node, Id = {Identifier}, Bounds = {Bounds}")]
public abstract class Node : Wireable, IDiagramChild, IDiagramDescendant, IViewNode, IViewConnectable, IViewElement, IWireShapingElement
{
	private ViewElementHelper<Node> _viewElement;

	private bool _presented;

	private bool _visible;

	private TypeFilteredCollection<NodeTerminal, Element> _nodeTerminals;

	private string _template;

	public IList<NodeTerminal> NodeTerminals
	{
		get
		{
			if (_nodeTerminals == null)
			{
				_nodeTerminals = new TypeFilteredCollection<NodeTerminal, Element>(Children);
			}
			return _nodeTerminals;
		}
	}

	public virtual string IdentifierFormat => "n{0}";

	public Diagram AncestorDiagram => GetFirstAncestorOfType<Diagram>();

	public Diagram Diagram
	{
		get
		{
			if (Parent is Diagram)
			{
				return (Diagram)Parent;
			}
			return GetFirstAncestorOfType<Diagram>();
		}
	}

	public Element LogicalModel => this;

	public double Left
	{
		get
		{
			return _viewElement.Left;
		}
		set
		{
			UpdateBounds((double left) =>
			{
				_viewElement.Left = left;
			}, value);
		}
	}

	public double Top
	{
		get
		{
			return _viewElement.Top;
		}
		set
		{
			UpdateBounds((double top) =>
			{
				_viewElement.Top = top;
			}, value);
		}
	}

	public double Width
	{
		get
		{
			return _viewElement.Width;
		}
		set
		{
			UpdateBounds((double w) =>
			{
				_viewElement.Width = w;
			}, value);
		}
	}

	public double Height
	{
		get
		{
			return _viewElement.Height;
		}
		set
		{
			UpdateBounds((double h) =>
			{
				_viewElement.Height = h;
			}, value);
		}
	}

	public Rect Bounds
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _viewElement.Bounds;
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			UpdateBounds((Rect b) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				_viewElement.Bounds = b;
			}, value);
		}
	}

	public Size MinimumSize
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _viewElement.MinimumSize;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_viewElement.MinimumSize = value;
		}
	}

	public double Angle
	{
		get
		{
			return _viewElement.Angle;
		}
		set
		{
			_viewElement.Angle = value;
		}
	}

	public double Scale
	{
		get
		{
			return _viewElement.Scale;
		}
		set
		{
			_viewElement.Scale = value;
		}
	}

	public virtual bool Selectable => true;

	public virtual bool FavorChildSelection => false;

	public virtual bool Resizable => false;

	public virtual bool Reparentable => true;

	public Transform Transform => _viewElement.Transform;

	public virtual IEnumerable<Terminal> VisibleTerminals => Terminals;

	public string Template
	{
		get
		{
			return _template;
		}
		set
		{
			if (_template != value)
			{
				string template = _template;
				_template = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Template", template, _template, (string val, TransactionItemCallbackReason _) =>
				{
					_template = val;
				}, TransactionHints.Visual);
			}
		}
	}

	public override bool Aggregrate => false;

	public bool Presented
	{
		get
		{
			return _presented;
		}
		set
		{
			bool presented = _presented;
			_presented = value;
			TransactionRecruiter.EnlistPropertyItem(this, "Presented", presented, value, (bool p, TransactionItemCallbackReason _) =>
			{
				_presented = p;
			}, TransactionHints.None);
		}
	}

	public bool Visible
	{
		get
		{
			return _visible;
		}
		set
		{
			bool visible = _visible;
			_visible = value;
			TransactionRecruiter.EnlistPropertyItem(this, "Visible", visible, value, (bool v, TransactionItemCallbackReason _) =>
			{
				_visible = v;
			}, TransactionHints.None);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "ParentIs", Justification = "Go away")]
	protected virtual bool ParentIsAcceptableType
	{
		get
		{
			if (Parent != null && !(Parent is Diagram))
			{
				return Parent is MergeScript;
			}
			return true;
		}
	}

	public WireShapingWirePart EffectedWirePart => WireShapingWirePart.Terminal;

	public IEnumerable<WireJoint> EffectedJoints => from t in WireableTerminals
		where t.Connected
		select t.ConnectedWireTerminal.Joint;

	protected Node()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_viewElement = new ViewElementHelper<Node>(this);
		_viewElement.Width = 14.0;
		_viewElement.Height = 14.0;
		_viewElement.MinimumSize = new Size(14.0, 14.0);
	}

	public virtual bool CheckView(ValidationContext context)
	{
		return _viewElement.CheckView(context);
	}

	public virtual void EnsureView(ValidationContext context)
	{
		_viewElement.EnsureView(context);
		EnsureView();
	}

	public virtual void EnsureView()
	{
	}

	public IEnumerable<IViewElement> HitTest(Rect r)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return _viewElement.HitTest(r);
	}

	public override Terminal CreateTerminal(string identifier)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return new NodeTerminal(Direction.Unknown, BuiltinDataType.Void, identifier, string.Empty, default, default);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitNode(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	public override void OnPropertyChanged(string propertyName)
	{
		base.OnPropertyChanged(propertyName);
		_viewElement.OnPropertyChanged(propertyName);
	}

	private void UpdateBounds<T>(Action<T> updater, T value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = _viewElement.Bounds;
		updater(value);
		if (bounds != _viewElement.Bounds)
		{
			OnBoundsChanged(bounds, _viewElement.Bounds);
		}
	}

	protected virtual void OnBoundsChanged(Rect oldBounds, Rect newBounds)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "HardTerminal", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(ParentIsAcceptableType, "invalid parent");
		foreach (Terminal terminal in Terminals)
		{
			context.Assert(terminal is WireableTerminal, "invalid terminal; must derive from HardTerminal");
		}
		return base.CheckModel(context);
	}

	public override bool Validate(ValidationContext context)
	{
		CheckView(context);
		return base.Validate(context);
	}

	protected override bool OnIdentifierChanging(string newIdentifier)
	{
		if (AncestorDiagram != null && AncestorDiagram.HasDiagramDescendantIdentitifer(newIdentifier))
		{
			return false;
		}
		return base.OnIdentifierChanging(newIdentifier);
	}

	protected internal override void OnParentChanged(Element oldParent)
	{
		base.OnParentChanged(oldParent);
		Diagram ancestorDiagram = Connectable.GetAncestorDiagram(oldParent);
		if (ancestorDiagram != AncestorDiagram)
		{
			ancestorDiagram?.RemoveDiagramDescendant(this);
			if (AncestorDiagram != null)
			{
				AncestorDiagram.AddDiagramDescendant(this);
			}
		}
	}

	public override void SwapConnections(Connectable connectable)
	{
		if (!(connectable is Node node))
		{
			throw new ArgumentException("Must be a Node type", "connectable");
		}
		base.SwapConnections(connectable);
		SwapView(node);
	}

	protected virtual void SwapView(Node node)
	{
		double left = Left;
		double top = Top;
		Left = node.Left;
		Top = node.Top;
		node.Left = left;
		node.Top = top;
	}

	public Point GetJointOffset(WireJoint wireJoint)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		WireableTerminal wireableTerminal = WireableTerminals.Where((WireableTerminal t) => t.Connected && t.ConnectedWireTerminal.Joint == wireJoint).FirstOrDefault();
		if (wireableTerminal != null)
		{
			Point val = wireableTerminal.TransformActualHotspot(wireJoint.Wire.Diagram);
			return new Point(val.X - wireJoint.X, val.Y - wireJoint.Y);
		}
		return new Point(0.0, 0.0);
	}
}
