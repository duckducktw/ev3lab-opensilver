using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("BorderNode, Id = {Identifier}, Relationship = {Relationship}, Multiplicity = {Multiplicity}, Bounds = {Bounds}, Docking = {Docking}")]
public abstract class BorderNode : Wireable, IViewBorderNode, IViewNode, IViewConnectable, IViewElement, IDiagramDescendant, IWireShapingElement
{
	private const string PrimaryOuterTerminalIdentifier = "Outer";

	private const string PrimaryInnerTerminalIdentifierFormat = "Inner{0}";

	private const string PrimarySiblingTerminalIdentifierFormat = "Sibling{0}";

	private ViewElementHelper<BorderNode> _viewElement;

	private BorderNodeRelationship _relationship;

	private BorderNodeMultiplicity _multiplicity;

	private BorderNodeDocking _docking;

	private TypeFilteredCollection<BorderNodeTerminal, Element> _borderNodeTerminals;

	private string _template;

	private static readonly string _primaryOuterTerminalName = string.Empty;

	private static readonly string _primaryInnerTerminalName = string.Empty;

	public override bool Aggregrate => true;

	public IList<BorderNodeTerminal> BorderNodeTerminals
	{
		get
		{
			if (_borderNodeTerminals == null)
			{
				_borderNodeTerminals = new TypeFilteredCollection<BorderNodeTerminal, Element>(Children);
			}
			return _borderNodeTerminals;
		}
	}

	public IEnumerable<Diagram> RelatedDiagrams
	{
		get
		{
			if (Parent == null || !(Parent is Structure))
			{
				yield break;
			}
			if (Structure.Parent is Diagram)
			{
				yield return Structure.Diagram;
			}
			foreach (NestedDiagram nestedDiagram in Structure.NestedDiagrams)
			{
				yield return nestedDiagram;
			}
		}
	}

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

	public BorderNodeRelationship Relationship
	{
		get
		{
			return _relationship;
		}
		set
		{
			if (_relationship != value)
			{
				BorderNodeRelationship relationship = _relationship;
				_relationship = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Relationship", relationship, _relationship, (BorderNodeRelationship r, TransactionItemCallbackReason _) =>
				{
					_relationship = r;
				}, TransactionHints.Semantic | TransactionHints.Visual);
			}
		}
	}

	public BorderNodeMultiplicity Multiplicity
	{
		get
		{
			return _multiplicity;
		}
		set
		{
			if (_multiplicity != value)
			{
				BorderNodeMultiplicity multiplicity = _multiplicity;
				_multiplicity = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Multiplicity", multiplicity, _multiplicity, (BorderNodeMultiplicity m, TransactionItemCallbackReason _) =>
				{
					_multiplicity = m;
				}, TransactionHints.Semantic | TransactionHints.Visual);
			}
		}
	}

	public IEnumerable<BorderNodeTerminal> OuterTerminals => BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Role == BorderNodeTerminalRole.Outer);

	public BorderNodeTerminal PrimaryOuterTerminal => BorderNodeTerminals.FirstOrDefault((BorderNodeTerminal t) => t.Role == BorderNodeTerminalRole.Outer && t.Primary);

	public IEnumerable<BorderNodeTerminal> PrimaryInnerTerminals => BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Role == BorderNodeTerminalRole.Inner && t.Primary);

	public IEnumerable<BorderNodeTerminal> InnerTerminals => BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Role == BorderNodeTerminalRole.Inner);

	public IEnumerable<BorderNodeTerminal> PrimarySiblingTerminals => BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Role == BorderNodeTerminalRole.Sibling && t.Primary);

	public IEnumerable<BorderNodeTerminal> SiblingTerminals => BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Role == BorderNodeTerminalRole.Sibling);

	public virtual bool RemoveOnDisconnected => CanDelete;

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

	public Transform Transform => _viewElement.Transform;

	public virtual bool Selectable => true;

	public virtual bool FavorChildSelection => false;

	public virtual bool Resizable => false;

	public virtual bool Reparentable => false;

	public virtual IEnumerable<Terminal> VisibleTerminals => Terminals;

	public BorderNodeDocking Docking
	{
		get
		{
			return _docking;
		}
		set
		{
			if (_docking != value)
			{
				BorderNodeDocking docking = _docking;
				_docking = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Docking", docking, _docking, (BorderNodeDocking d, TransactionItemCallbackReason _) =>
				{
					_docking = d;
				}, TransactionHints.Visual);
			}
		}
	}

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

	public string IdentifierFormat => "b{0}";

	public Diagram AncestorDiagram => GetFirstAncestorOfType<Diagram>();

	public WireShapingWirePart EffectedWirePart => WireShapingWirePart.Terminal;

	public IEnumerable<WireJoint> EffectedJoints => from t in WireableTerminals
		where t.Connected
		select t.ConnectedWireTerminal.Joint;

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	protected BorderNode()
	{
		_viewElement = new ViewElementHelper<BorderNode>(this);
		Width = 14.0;
		Height = 14.0;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Unalias", Justification = "TODO")]
	public void UnaliasTerminals()
	{
		foreach (Terminal terminal in Terminals)
		{
			if (terminal.IsAliased)
			{
				terminal.AliasParent.Terminals.RemoveAlias(terminal);
			}
		}
	}

	public BorderNodeTerminal GetPrimaryTerminal(Diagram diagram)
	{
		if (Parent == null)
		{
			return null;
		}
		if (Structure.Diagram == diagram)
		{
			return BorderNodeTerminals.FirstOrDefault((BorderNodeTerminal t) => t.Role == BorderNodeTerminalRole.Outer && t.Primary);
		}
		if (IsDiagramInStructure(diagram))
		{
			return BorderNodeTerminals.FirstOrDefault((BorderNodeTerminal t) => (t.Role == BorderNodeTerminalRole.Inner || t.Role == BorderNodeTerminalRole.Sibling) && t.Primary && t.Diagram == diagram);
		}
		throw new ArgumentException("The diagram has no relation to this border node", "diagram");
	}

	public IEnumerable<BorderNodeTerminal> GetOppositePrimaryTerminals(BorderNodeTerminal terminal)
	{
		if (terminal == null)
		{
			throw new ArgumentNullException("terminal");
		}
		if (!terminal.Primary)
		{
			throw new ArgumentException("must be a primary terminal", "terminal");
		}
		return terminal.Role switch
		{
			BorderNodeTerminalRole.Outer => BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Role == BorderNodeTerminalRole.Inner && t.Primary), 
			BorderNodeTerminalRole.Inner => BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Role == BorderNodeTerminalRole.Outer && t.Primary), 
			BorderNodeTerminalRole.Sibling => BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Role == BorderNodeTerminalRole.Sibling && t.Primary && t.Diagram != terminal.Diagram), 
			_ => null, 
		};
	}

	public BorderNodeTerminal MakePrimaryOuterTerminal(Structure structure)
	{
		BorderNodeTerminal borderNodeTerminal = MakeOuterTerminal("{0}", _primaryOuterTerminalName, structure);
		borderNodeTerminal.Primary = true;
		return borderNodeTerminal;
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "The derived type makes sense")]
	public BorderNodeTerminal MakeOuterTerminal(string identifierFormat, string name, Structure structure)
	{
		BorderNodeTerminal borderNodeTerminal = CreateTerminal(string.Empty) as BorderNodeTerminal;
		if (structure != null && !string.IsNullOrEmpty(identifierFormat))
		{
			borderNodeTerminal.Identifier = string.Format(CultureInfo.InvariantCulture, identifierFormat, new object[1] { structure.Identifier });
		}
		borderNodeTerminal.Name = name;
		borderNodeTerminal.Role = BorderNodeTerminalRole.Outer;
		Terminals.Add(borderNodeTerminal);
		structure?.Terminals.AddAlias(borderNodeTerminal);
		return borderNodeTerminal;
	}

	public BorderNodeTerminal MakePrimaryInnerTerminal(NestedDiagram diagram)
	{
		BorderNodeTerminal borderNodeTerminal = MakeInnerTerminal("{0}", _primaryInnerTerminalName, diagram);
		borderNodeTerminal.Primary = true;
		return borderNodeTerminal;
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Its important that it be the diagram for understandability")]
	public BorderNodeTerminal MakeInnerTerminal(string identifierFormat, string name, NestedDiagram diagram)
	{
		BorderNodeTerminal borderNodeTerminal = CreateTerminal(string.Empty) as BorderNodeTerminal;
		if (diagram != null && !string.IsNullOrEmpty(identifierFormat))
		{
			borderNodeTerminal.Identifier = string.Format(CultureInfo.InvariantCulture, identifierFormat, new object[1] { diagram.Identifier });
		}
		borderNodeTerminal.Name = name;
		borderNodeTerminal.Role = BorderNodeTerminalRole.Inner;
		Terminals.Add(borderNodeTerminal);
		diagram?.Terminals.AddAlias(borderNodeTerminal);
		return borderNodeTerminal;
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "The derived type makes sense")]
	public BorderNodeTerminal MakeSiblingTerminal(string identifierFormat, string name, NestedDiagram diagram)
	{
		BorderNodeTerminal borderNodeTerminal = CreateTerminal(string.Empty) as BorderNodeTerminal;
		if (diagram != null && !string.IsNullOrEmpty(identifierFormat))
		{
			borderNodeTerminal.Identifier = string.Format(CultureInfo.InvariantCulture, identifierFormat, new object[1] { diagram.Identifier });
		}
		borderNodeTerminal.Name = name;
		borderNodeTerminal.Role = BorderNodeTerminalRole.Sibling;
		Terminals.Add(borderNodeTerminal);
		diagram?.Terminals.AddAlias(borderNodeTerminal);
		return borderNodeTerminal;
	}

	public BorderNodeTerminal MakePrimarySiblingTerminal(NestedDiagram diagram)
	{
		BorderNodeTerminal borderNodeTerminal = MakeSiblingTerminal("{0}", null, diagram);
		borderNodeTerminal.Primary = true;
		return borderNodeTerminal;
	}

	public override Terminal CreateTerminal(string identifier)
	{
		BorderNodeTerminal borderNodeTerminal = new BorderNodeTerminal();
		borderNodeTerminal.Identifier = identifier;
		return borderNodeTerminal;
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitBorderNode(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	private bool IsDiagramInStructure(Diagram diagram)
	{
		foreach (NestedDiagram nestedDiagram in Structure.NestedDiagrams)
		{
			if (object.ReferenceEquals(diagram, nestedDiagram))
			{
				return true;
			}
		}
		return false;
	}

	protected internal virtual bool HandleConnectedWireMovement(WireJoint joint, WireJoint otherJoint, SpatialOrientation orientation, double offset)
	{
		return false;
	}

	protected internal override void OnParentChanged(Element oldParent)
	{
		base.OnParentChanged(oldParent);
		Diagram ancestorDiagram = Connectable.GetAncestorDiagram(oldParent);
		if (ancestorDiagram == AncestorDiagram)
		{
			return;
		}
		ancestorDiagram?.RemoveDiagramDescendant(this);
		if (oldParent is Structure structure)
		{
			foreach (NestedDiagram nestedDiagram in structure.NestedDiagrams)
			{
				nestedDiagram.RemoveDiagramDescendant(this);
			}
		}
		Diagram.AddDiagramDescendantToDiagrams(RelatedDiagrams, this);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "NestedDiagram's", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "BorderNodeTerminals", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Parent == null || Parent is Structure || Parent is MergeScript, "invalid parent");
		context.Assert(Relationship != BorderNodeRelationship.Unknown, "invalid relationship");
		context.Assert(Multiplicity != BorderNodeMultiplicity.Unknown, "invalid multiplicity");
		context.Assert((Multiplicity == BorderNodeMultiplicity.OneToOne && Terminals.Count == 2) || Multiplicity == BorderNodeMultiplicity.OneToMany || Multiplicity == BorderNodeMultiplicity.ManyToMany, "multiplicity doesn't match terminal count");
		foreach (Terminal terminal in Terminals)
		{
			context.Assert(terminal is BorderNodeTerminal, "border must only contain BorderNodeTerminals");
			BorderNodeTerminal borderNodeTerminal = (BorderNodeTerminal)terminal;
			if (Structure == null)
			{
				continue;
			}
			switch (borderNodeTerminal.Role)
			{
			case BorderNodeTerminalRole.Unknown:
				context.Fail("cannot have terminals with no role");
				break;
			case BorderNodeTerminalRole.Outer:
				context.Assert(Structure.Terminals.IsAlias(terminal), "outer terminal must be in structure's terminals");
				break;
			case BorderNodeTerminalRole.Inner:
				context.Assert(Structure.NestedDiagrams.Where((NestedDiagram d) => d.Terminals.IsAlias(terminal)).Count() == 1, "inner terminal must be on a NestedDiagram's terminals");
				break;
			case BorderNodeTerminalRole.Sibling:
				context.Assert(Structure.NestedDiagrams.Where((NestedDiagram d) => d.Terminals.IsAlias(terminal)).Count() == 1, "sibling terminal must be on a NestedDiagram's terminals");
				break;
			}
		}
		return base.CheckModel(context);
	}

	public override void OnPropertyChanged(string propertyName)
	{
		base.OnPropertyChanged(propertyName);
		_viewElement.OnPropertyChanged(propertyName);
	}

	public virtual bool CheckView(ValidationContext context)
	{
		_viewElement.CheckView(context);
		if (context.State != ValidationState.PreCommit)
		{
			context.Assert(Docking != BorderNodeDocking.None, "invalid docking");
		}
		return context.IsValid;
	}

	public virtual void EnsureView(ValidationContext context)
	{
		_viewElement.EnsureView(context);
		EnsureView();
	}

	public virtual void EnsureView()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (Structure != null)
		{
			IBorderNodeGuide guide = Structure.GetGuide(this);
			if (guide != null)
			{
				BorderNodeGeometry geometry = new BorderNodeGeometry(Bounds, Docking);
				BorderNodeGeometry borderNodeGeometry = guide.ConstrainBounds(geometry);
				Bounds = borderNodeGeometry.Bounds;
				Docking = borderNodeGeometry.Docking;
			}
		}
		else
		{
			Left = 0.0;
			Top = 0.0;
			Docking = BorderNodeDocking.Left;
		}
	}

	public virtual IEnumerable<IViewElement> HitTest(Rect r)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return _viewElement.HitTest(r);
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

	public override bool Validate(ValidationContext context)
	{
		CheckView(context);
		return base.Validate(context);
	}

	public static BorderNodeDockingAxis GetBorderNodeDockingAxis(BorderNodeDocking docking)
	{
		switch (docking)
		{
		case BorderNodeDocking.None:
			return BorderNodeDockingAxis.Unknown;
		case BorderNodeDocking.Top:
		case BorderNodeDocking.Bottom:
			return BorderNodeDockingAxis.Horizontal;
		default:
			return BorderNodeDockingAxis.Vertical;
		}
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
		UnaliasTerminals();
	}

	protected override bool OnIdentifierChanging(string newIdentifier)
	{
		if (RelatedDiagrams.Any((Diagram d) => d.HasDiagramDescendantIdentitifer(newIdentifier)))
		{
			return false;
		}
		return base.OnIdentifierChanging(newIdentifier);
	}

	protected override void OnParse(ContentState oldState)
	{
		base.OnParse(oldState);
		_viewElement.EnsureMinimumSize();
		EnsureView();
	}

	public override void SwapConnections(Connectable connectable)
	{
		if (!(connectable is BorderNode node))
		{
			throw new ArgumentException("The connectable must be a BorderNode", "connectable");
		}
		base.SwapConnections(connectable);
		SwapView(node);
	}

	protected virtual void SwapView(BorderNode node)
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

	public void ConstrainBounds()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (Parent != null && Parent is Structure)
		{
			IBorderNodeGuide guide = Structure.GetGuide(this);
			if (guide != null)
			{
				BorderNodeGeometry borderNodeGeometry = guide.ConstrainBounds(new BorderNodeGeometry(Bounds, Docking));
				Bounds = borderNodeGeometry.Bounds;
				Docking = borderNodeGeometry.Docking;
			}
		}
	}

	public void EnsureDocking()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (Parent != null && Parent is Structure)
		{
			IBorderNodeGuide guide = Structure.GetGuide(this);
			if (guide != null)
			{
				Rect bounds = guide.EnforceDocking(new BorderNodeGeometry(Bounds, Docking));
				Bounds = bounds;
			}
		}
	}
}
