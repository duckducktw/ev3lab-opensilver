using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "Structure", Justification = "Thisisanacceptablename")]
[DebuggerDisplay("Structure, Id = {Identifier}, Bounds = {Bounds}")]
[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "TODO")]
public abstract class Structure : Node, IViewStructure, IViewNode, IViewConnectable, IViewElement, IWiringEnd
{
	private TypeFilteredCollection<BorderNode, Element> _borderNodes;

	private TypeFilteredCollection<NestedDiagram, Element> _diagrams;

	private Thickness _outerBorderThickness;

	private double _innerBorderThickness;

	private bool _autoGrow = true;

	public override bool Resizable => true;

	public virtual NestedDiagramLayout NestedDiagramLayout => NestedDiagramLayout.Stacked;

	public double InnerBorderThickness
	{
		get
		{
			return _innerBorderThickness;
		}
		set
		{
			if (_innerBorderThickness != value)
			{
				double innerBorderThickness = _innerBorderThickness;
				_innerBorderThickness = value;
				TransactionRecruiter.EnlistPropertyItem(this, "InnerBorderThickness", innerBorderThickness, _innerBorderThickness, (double i, TransactionItemCallbackReason _) =>
				{
					_innerBorderThickness = i;
				}, TransactionHints.Visual);
			}
		}
	}

	public Thickness OuterBorderThickness
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _outerBorderThickness;
		}
		set
		{
			//IL_0003: Unknown result type (might be due to invalid IL or missing references)
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			if (_outerBorderThickness != value)
			{
				Thickness outerBorderThickness = _outerBorderThickness;
				_outerBorderThickness = value;
				TransactionRecruiter.EnlistPropertyItem(this, "OuterBorderThickness", outerBorderThickness, _outerBorderThickness, (Thickness t, TransactionItemCallbackReason _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					_outerBorderThickness = t;
				}, TransactionHints.Visual);
			}
		}
	}

	public abstract IEnumerable<NestedDiagram> VisibleNestedDiagrams { get; }

	public virtual NestedDiagram PrimaryNestedDiagram => NestedDiagrams.FirstOrDefault();

	public bool AutoGrow
	{
		get
		{
			return _autoGrow;
		}
		set
		{
			if (_autoGrow != value)
			{
				bool autoGrow = _autoGrow;
				_autoGrow = value;
				TransactionRecruiter.EnlistPropertyItem(this, "AutoGrow", autoGrow, _autoGrow, (bool b, TransactionItemCallbackReason _) =>
				{
					_autoGrow = b;
				}, TransactionHints.Visual);
			}
		}
	}

	public IList<BorderNode> BorderNodes
	{
		get
		{
			if (_borderNodes == null)
			{
				_borderNodes = new TypeFilteredCollection<BorderNode, Element>(Children);
			}
			return _borderNodes;
		}
	}

	public IList<NestedDiagram> NestedDiagrams
	{
		get
		{
			if (_diagrams == null)
			{
				_diagrams = new TypeFilteredCollection<NestedDiagram, Element>(Children);
			}
			return _diagrams;
		}
	}

	public IEnumerable<BorderNodeTerminal> AliasedTerminals => Terminals.Where((Terminal t) => t.IsAliased).OfType<BorderNodeTerminal>();

	public IEnumerable<Diagram> RelatedDiagrams
	{
		get
		{
			if (Diagram != null)
			{
				yield return Diagram;
			}
			foreach (NestedDiagram nestedDiagram in NestedDiagrams)
			{
				yield return nestedDiagram;
			}
		}
	}

	protected Structure()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		Height = 140.0;
		Width = 140.0;
		MinimumSize = new Size(70.0, 70.0);
		_innerBorderThickness = 7.0;
		_outerBorderThickness = new Thickness(7.0, 7.0, 7.0, 7.0);
	}

	public abstract IBorderNodeGuide GetGuide(BorderNode borderNode);

	public bool IsFirstNestedDiagram(NestedDiagram diagram)
	{
		if (diagram == null)
		{
			throw new ArgumentNullException("diagram");
		}
		if (!NestedDiagrams.Contains(diagram))
		{
			throw new ArgumentException("diagram not in child diagram collection", "diagram");
		}
		if (NestedDiagrams.IndexOf(diagram) == 0)
		{
			return true;
		}
		return false;
	}

	public bool IsLastNestedDiagram(NestedDiagram diagram)
	{
		if (diagram == null)
		{
			throw new ArgumentNullException("diagram");
		}
		if (!NestedDiagrams.Contains(diagram))
		{
			throw new ArgumentException("diagram not in child diagram collection", "diagram");
		}
		if (NestedDiagrams.IndexOf(diagram) == NestedDiagrams.Count - 1)
		{
			return true;
		}
		return false;
	}

	public NestedDiagram GetNextNestedDiagram(NestedDiagram diagram, bool wrap)
	{
		if (diagram == null)
		{
			throw new ArgumentNullException("diagram");
		}
		if (!NestedDiagrams.Contains(diagram))
		{
			throw new ArgumentException("diagram not in child diagram collection", "diagram");
		}
		int num = NestedDiagrams.IndexOf(diagram);
		if (num != NestedDiagrams.Count - 1)
		{
			return NestedDiagrams[num + 1];
		}
		if (wrap)
		{
			return NestedDiagrams[0];
		}
		return null;
	}

	public NestedDiagram GetPreviousNestedDiagram(NestedDiagram diagram, bool wrap)
	{
		if (diagram == null)
		{
			throw new ArgumentNullException("diagram");
		}
		if (!NestedDiagrams.Contains(diagram))
		{
			throw new ArgumentException("diagram not in child diagram collection", "diagram");
		}
		int num = NestedDiagrams.IndexOf(diagram);
		if (num > 0)
		{
			return NestedDiagrams[num - 1];
		}
		if (wrap)
		{
			return NestedDiagrams[NestedDiagrams.Count - 1];
		}
		return null;
	}

	public bool AreNestedDiagramsAdjacent(NestedDiagram diagram1, NestedDiagram diagram2)
	{
		if (diagram1 == null)
		{
			throw new ArgumentNullException("diagram1");
		}
		if (diagram2 == null)
		{
			throw new ArgumentNullException("diagram2");
		}
		if (diagram1.Parent != this)
		{
			throw new ArgumentException("Not a nested diagram", "diagram1");
		}
		if (diagram2.Parent != this)
		{
			throw new ArgumentException("Not a nested diagram", "diagram2");
		}
		int num = NestedDiagrams.IndexOf(diagram1);
		int num2 = NestedDiagrams.IndexOf(diagram2);
		if (Math.Abs(num2 - num) == 1)
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Something")]
	public T MakeBorderNode<T>() where T : BorderNode, new()
	{
		T val = new T();
		BorderNodes.Add(val);
		if (val.Relationship == BorderNodeRelationship.AncestorToDescendant && val.Multiplicity == BorderNodeMultiplicity.OneToOne && NestedDiagrams.Count == 1)
		{
			foreach (BorderNodeTerminal item in val.Terminals.OfType<BorderNodeTerminal>())
			{
				switch (item.Role)
				{
				case BorderNodeTerminalRole.Outer:
					Terminals.AddAlias(item);
					break;
				case BorderNodeTerminalRole.Inner:
					NestedDiagrams[0].Terminals.AddAlias(item);
					break;
				default:
					throw new InvalidOperationException("cannot create an ancestor/descendant border node with unknown or sibling terminals");
				}
			}
		}
		return val;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Something")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public T MakeTunnel<T>(Diagram diagram1, Diagram diagram2) where T : Tunnel, new()
	{
		if (diagram1 == diagram2)
		{
			throw new ArgumentException("cannot have the same diagram in the arguments", "diagram1");
		}
		bool flag = NestedDiagrams.Contains(diagram1 as NestedDiagram);
		bool flag2 = NestedDiagrams.Contains(diagram2 as NestedDiagram);
		if (!flag && !flag2)
		{
			throw new ArgumentException("neither diagram is nested within the structure", "diagram1");
		}
		T val = new T();
		BorderNodes.Add(val);
		if (!flag && flag2)
		{
			if (val.Relationship == BorderNodeRelationship.Unknown)
			{
				val.Relationship = BorderNodeRelationship.AncestorToDescendant;
			}
			if (val.Multiplicity == BorderNodeMultiplicity.Unknown)
			{
				val.Multiplicity = BorderNodeMultiplicity.OneToOne;
			}
			val.MakePrimaryOuterTerminal(this);
			val.MakePrimaryInnerTerminal(diagram2 as NestedDiagram);
		}
		else if (flag && !flag2)
		{
			if (val.Relationship == BorderNodeRelationship.Unknown)
			{
				val.Relationship = BorderNodeRelationship.AncestorToDescendant;
			}
			if (val.Multiplicity == BorderNodeMultiplicity.Unknown)
			{
				val.Multiplicity = BorderNodeMultiplicity.OneToOne;
			}
			val.MakePrimaryOuterTerminal(this);
			val.MakePrimaryInnerTerminal(diagram1 as NestedDiagram);
		}
		else
		{
			if (val.Relationship == BorderNodeRelationship.Unknown)
			{
				val.Relationship = BorderNodeRelationship.SiblingToSibling;
			}
			if (val.Multiplicity == BorderNodeMultiplicity.Unknown)
			{
				val.Multiplicity = BorderNodeMultiplicity.OneToOne;
			}
			val.MakePrimarySiblingTerminal(diagram1 as NestedDiagram);
			val.MakePrimarySiblingTerminal(diagram2 as NestedDiagram);
		}
		return val;
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Something")]
	public T MakeTunnel<T>(IEnumerable<Diagram> diagrams) where T : Tunnel, new()
	{
		if (diagrams.Distinct().Count() != diagrams.Count())
		{
			throw new ArgumentException("all diagrams in the enumeration must be distinct", "diagrams");
		}
		IEnumerable<Diagram> source = diagrams.Where((Diagram d) => !NestedDiagrams.Contains(d as NestedDiagram));
		IEnumerable<Diagram> enumerable = diagrams.Where((Diagram d) => NestedDiagrams.Contains(d as NestedDiagram));
		if (source.Count() > 1)
		{
			throw new ArgumentException("there cannot be more than 1 outer diagram", "diagrams");
		}
		T val = new T();
		BorderNodes.Add(val);
		if (source.Count() == 1)
		{
			if (val.Relationship == BorderNodeRelationship.Unknown)
			{
				val.Relationship = BorderNodeRelationship.AncestorToDescendant;
			}
			if (val.Multiplicity == BorderNodeMultiplicity.Unknown)
			{
				int multiplicity = ((enumerable.Count() <= 1) ? 1 : 2);
				val.Multiplicity = (BorderNodeMultiplicity)multiplicity;
			}
			val.MakePrimaryOuterTerminal(this);
			foreach (Diagram item in enumerable)
			{
				val.MakePrimaryInnerTerminal(item as NestedDiagram);
			}
		}
		else
		{
			if (val.Relationship == BorderNodeRelationship.Unknown)
			{
				val.Relationship = BorderNodeRelationship.SiblingToSibling;
			}
			if (val.Multiplicity == BorderNodeMultiplicity.Unknown)
			{
				int multiplicity2 = ((enumerable.Count() <= 2) ? 1 : 2);
				val.Multiplicity = (BorderNodeMultiplicity)multiplicity2;
			}
			foreach (Diagram item2 in enumerable)
			{
				val.MakePrimarySiblingTerminal(item2 as NestedDiagram);
			}
		}
		return val;
	}

	public abstract Tunnel MakeDefaultTunnel(Diagram startDiagram, Diagram endDiagram, Wire wire);

	public NestedDiagram MakeNestedDiagram(int diagramIndex)
	{
		NestedDiagram nestedDiagram = CreateNestedDiagram();
		if (diagramIndex == -1)
		{
			NestedDiagrams.Add(nestedDiagram);
		}
		else
		{
			NestedDiagrams.Insert(diagramIndex, nestedDiagram);
		}
		return nestedDiagram;
	}

	public virtual NestedDiagram CreateNestedDiagram()
	{
		return new NestedDiagram();
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitStructure(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "BorderNode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "BorderNodes", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "NestedDiagrams", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "NestedDiagram", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		foreach (Element child in Children)
		{
			context.Assert(child is BorderNode || child is NestedDiagram || child is Terminal, "invalid child; must derive from BorderNode, NestedDiagram or Terminal");
		}
		foreach (BorderNode borderNode in BorderNodes)
		{
			context.Assert((NestedDiagrams.Count == 1 && borderNode.Relationship == BorderNodeRelationship.AncestorToDescendant) || (NestedDiagrams.Count > 1 && borderNode.Relationship == BorderNodeRelationship.AncestorToDescendant) || borderNode.Relationship == BorderNodeRelationship.SiblingToSibling, "invalid NestedDiagrams and BorderNodes; border node relationship and or multiplicity doesn't match NestedDiagrams");
			if (borderNode.Relationship == BorderNodeRelationship.AncestorToDescendant)
			{
				context.Assert(borderNode.SiblingTerminals.Count() == 0, "invalid border node, ancestor-to-descendant border node has sibling terminals");
				foreach (BorderNodeTerminal outerTerminal in borderNode.OuterTerminals)
				{
					context.Assert(Terminals.Contains(outerTerminal), "invalid terminals; outer terminals of border node must be in Structure.Terminals");
				}
				foreach (BorderNodeTerminal innerTerminal in borderNode.InnerTerminals)
				{
					IList<NestedDiagram> nestedDiagrams = NestedDiagrams;
					Func<NestedDiagram, bool> predicate = (NestedDiagram d) => d.Terminals.Contains(innerTerminal);
					context.Assert(nestedDiagrams.Where(predicate).Count() == 1, "invalid terminals; inner terminals must be in a single NestedDiagrams.Terminals");
				}
			}
			else
			{
				if (borderNode.Relationship != BorderNodeRelationship.SiblingToSibling)
				{
					continue;
				}
				context.Assert(borderNode.OuterTerminals.Count() == 0, "invalid border node, sibling border node has outer terminals");
				context.Assert(borderNode.InnerTerminals.Count() == 0, "invalid border node, sibling border node has inner terminals");
				foreach (BorderNodeTerminal siblingTerminal in borderNode.SiblingTerminals)
				{
					IList<NestedDiagram> nestedDiagrams2 = NestedDiagrams;
					Func<NestedDiagram, bool> predicate2 = (NestedDiagram d) => d.Terminals.Contains(siblingTerminal);
					context.Assert(nestedDiagrams2.Where(predicate2).Count() == 1, "invalid terminals; sibling terminals must be in a single NestedDiagrams.Terminals");
				}
			}
		}
		return base.CheckModel(context);
	}

	public void TransferToParentDiagram()
	{
		if (Parent == null || !(Parent is Diagram))
		{
			throw new InvalidOperationException("Structure's parent must be a Diagram");
		}
		List<Mapping<DisconnectedJoint>> mappings = DisconnectBorderNodes();
		foreach (NestedDiagram visibleNestedDiagram in VisibleNestedDiagrams)
		{
			TransferNodesAndWires(visibleNestedDiagram, Diagram);
		}
		WireDisconnectedJoints(mappings);
		Delete();
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	protected List<Mapping<DisconnectedJoint>> DisconnectBorderNodes()
	{
		List<Mapping<DisconnectedJoint>> list = new List<Mapping<DisconnectedJoint>>();
		foreach (BorderNode borderNode in BorderNodes)
		{
			IEnumerable<BorderNodeTerminal> source = borderNode.BorderNodeTerminals.Where((BorderNodeTerminal t) => t.Connected);
			if (!source.Any())
			{
				continue;
			}
			IEnumerable<BorderNodeTerminal> source2 = source.Where((BorderNodeTerminal t) => t.Diagram == Diagram);
			IEnumerable<BorderNodeTerminal> source3 = source.Where((BorderNodeTerminal t) => VisibleNestedDiagrams.Contains(t.Diagram as NestedDiagram));
			if (source2.Count() == 1 && source3.Count() == 1)
			{
				BorderNodeTerminal borderNodeTerminal = source2.First();
				WireJoint joint = borderNodeTerminal.ConnectedWireTerminal.Joint;
				BorderNodeTerminal borderNodeTerminal2 = source3.First();
				WireJoint joint2 = borderNodeTerminal2.ConnectedWireTerminal.Joint;
				list.Add(new Mapping<DisconnectedJoint>(new DisconnectedJoint(joint, borderNodeTerminal), new DisconnectedJoint(joint2, borderNodeTerminal2)));
			}
			else if (source2.Count() == 0 && source3.Count() == 2)
			{
				WireJoint joint3 = source3.First().ConnectedWireTerminal.Joint;
				WireJoint joint4 = source3.Last().ConnectedWireTerminal.Joint;
				list.Add(new Mapping<DisconnectedJoint>(new DisconnectedJoint(joint3, source3.First()), new DisconnectedJoint(joint4, source3.Last())));
			}
			else
			{
				if (source2.Count() == 1)
				{
					BorderNodeTerminal borderNodeTerminal3 = source2.First();
					WireJoint joint5 = borderNodeTerminal3.ConnectedWireTerminal.Joint;
					list.Add(new Mapping<DisconnectedJoint>(new DisconnectedJoint(joint5, borderNodeTerminal3), new DisconnectedJoint(null, null)));
				}
				if (source3.Count() == 1)
				{
					BorderNodeTerminal borderNodeTerminal4 = source3.First();
					WireJoint joint6 = borderNodeTerminal4.ConnectedWireTerminal.Joint;
					list.Add(new Mapping<DisconnectedJoint>(new DisconnectedJoint(joint6, borderNodeTerminal4), new DisconnectedJoint(null, null)));
				}
			}
			borderNode.Disconnect();
		}
		return list;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	protected List<DisconnectedJoint> TransferNodesAndWires(Diagram startDiagram, Diagram endDiagram)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		List<DisconnectedJoint> list = new List<DisconnectedJoint>();
		List<IViewElement> list2 = startDiagram.Children.OfType<IViewElement>().Except(startDiagram.Terminals.OfType<IViewElement>()).ToList();
		IViewElement[] array = new IViewElement[Enumerable.Count(list2)];
		list2.CopyTo(array, 0);
		IViewElement[] array2 = array;
		foreach (IViewElement viewElement in array2)
		{
			Point val = viewElement.TransformPoint(default, endDiagram);
			if (viewElement is StructureBuiltIn { NodeTerminals: var nodeTerminals })
			{
				foreach (NodeTerminal item in nodeTerminals.Where((NodeTerminal t) => t.Connected))
				{
					list.Add(new DisconnectedJoint(item.ConnectedWireTerminal.Joint, item));
					item.ConnectedWireTerminal = null;
				}
			}
			else
			{
				endDiagram.Children.Add(viewElement as Element);
			}
			viewElement.Top = val.Y;
			viewElement.Left = val.X;
		}
		Wire[] array3 = new Wire[startDiagram.Wires.Count];
		startDiagram.Wires.CopyTo(array3, 0);
		Wire[] array4 = array3;
		foreach (Wire wire in array4)
		{
			wire.Joints.First();
			Point val2 = wire.Diagram.TransformPoint(default, endDiagram);
			foreach (WireJoint joint in wire.Joints)
			{
				joint.X += val2.X;
				joint.Y += val2.Y;
			}
			endDiagram.Wires.Add(wire);
		}
		return list;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	protected static void WireDisconnectedJoints(List<Mapping<DisconnectedJoint>> mappings)
	{
		while (mappings.Count > 0)
		{
			Mapping<DisconnectedJoint> mapping = mappings[0];
			mappings.RemoveAt(0);
			if (mapping.From.Joint != null && mapping.To.Joint != null)
			{
				WiringContext context = mapping.From.Joint.StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.None);
				WiringResult wiringResult = mapping.To.Joint.EndWiring(context, WireRouteHint.AnyDirection);
				for (int i = 0; i < mappings.Count; i++)
				{
					WireJoint joint = wiringResult.Map(mappings[i].From.Joint);
					WireJoint joint2 = wiringResult.Map(mappings[i].To.Joint);
					mappings[i] = new Mapping<DisconnectedJoint>(new DisconnectedJoint(joint, mappings[i].From.Terminal), new DisconnectedJoint(joint2, mappings[i].To.Terminal));
				}
			}
		}
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
	}

	protected override void OnIdentifierChanged(string oldIdentifier)
	{
		base.OnIdentifierChanged(oldIdentifier);
		foreach (BorderNodeTerminal aliasedTerminal in AliasedTerminals)
		{
			aliasedTerminal.Identifier = Identifier;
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
			foreach (BorderNode borderNode in BorderNodes)
			{
				ancestorDiagram.RemoveDiagramDescendant(borderNode);
			}
			foreach (NestedDiagram nestedDiagram in NestedDiagrams)
			{
				ancestorDiagram.RemoveDiagramDescendant(nestedDiagram);
			}
		}
		if (AncestorDiagram == null)
		{
			return;
		}
		foreach (BorderNode borderNode2 in BorderNodes)
		{
			Diagram.AddDiagramDescendantToDiagrams(borderNode2.RelatedDiagrams, borderNode2);
		}
		foreach (NestedDiagram nestedDiagram2 in NestedDiagrams)
		{
			AncestorDiagram.AddDiagramDescendant(nestedDiagram2);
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

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public RectOrthogonalDistance GetNearestOrthogonalDistance(DiagramPoint p, bool includeBoundary)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = Bounds;
		if (!includeBoundary)
		{
			double x = bounds.X;
			Thickness outerBorderThickness = OuterBorderThickness;
			bounds.X = x + outerBorderThickness.Left;
			double y = bounds.Y;
			Thickness outerBorderThickness2 = OuterBorderThickness;
			bounds.Y = y + outerBorderThickness2.Top;
			double width = bounds.Width;
			Thickness outerBorderThickness3 = OuterBorderThickness;
			bounds.Width = width - 2.0 * outerBorderThickness3.Right;
			double height = bounds.Height;
			Thickness outerBorderThickness4 = OuterBorderThickness;
			bounds.Height = height - 2.0 * outerBorderThickness4.Bottom;
		}
		DiagramPoint diagramPoint = p.TransformTo(Diagram);
		return bounds.GetNearestOrthogonalDistance(diagramPoint.Point);
	}

	[SuppressMessage("Microsoft.Naming", "CA1716:IdentifiersShouldNotMatchKeywords", MessageId = "End", Justification = "TODO")]
	public virtual StructureIntersection GetIntersection(DiagramPoint start, DiagramPoint end, IWiringBehavior wiringBehavior)
	{
		if (Parent == null || !(Parent is Diagram))
		{
			throw new InvalidOperationException("Structure must be a child of a Diagram");
		}
		if (start.Diagram == Diagram)
		{
			if (!NestedDiagrams.Contains(end.Diagram as NestedDiagram))
			{
				throw new ArgumentException("The point is not a child diagram of the structure", "end");
			}
			return GetOuterIntersection(start, end);
		}
		if (end.Diagram == Diagram)
		{
			if (!NestedDiagrams.Contains(start.Diagram as NestedDiagram))
			{
				throw new ArgumentException("The point is not a child diagram of the structure", "start");
			}
			return GetOuterIntersection(end, start);
		}
		if (NestedDiagrams.Contains(start.Diagram as NestedDiagram) && NestedDiagrams.Contains(end.Diagram as NestedDiagram))
		{
			if (start.Diagram == end.Diagram)
			{
				throw new ArgumentException("Cannot get an intersection within a single diagram", "start");
			}
			return GetInnerIntersection(start, end, wiringBehavior);
		}
		throw new ArgumentException("The start and end points are not in diagrams related to this structure", "end");
	}

	private StructureIntersection GetOuterIntersection(DiagramPoint outer, DiagramPoint inner)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		DiagramPoint outer2 = outer.TransformTo(Diagram);
		DiagramPoint inner2 = inner.TransformTo(Diagram);
		bool outerIntersectionCrossing = GetOuterIntersectionCrossing(outer2, inner2);
		Point point = inner.TransformTo(outer.Diagram).Point;
		double x = point.X;
		Point point2 = outer.Point;
		double dx = x - point2.X;
		double y = point.Y;
		Point point3 = outer.Point;
		double dy = y - point3.Y;
		bool flag = TryGetOrthogonalOuterIntersection(outer, dx, dy, outerIntersectionCrossing, out var intersection);
		Point point4 = outer.TransformTo(inner.Diagram).Point;
		double x2 = point4.X;
		Point point5 = inner.Point;
		double dx2 = x2 - point5.X;
		double y2 = point4.Y;
		Point point6 = inner.Point;
		double dy2 = y2 - point6.Y;
		bool flag2 = TryGetOrthogonalOuterIntersection(inner, dx2, dy2, outerIntersectionCrossing, out var intersection2);
		Rect bounds = Bounds;
		if (!bounds.Contains(outer2.Point))
		{
			Rect bounds2 = Bounds;
			if (bounds2.Contains(inner2.Point))
			{
				if (flag)
				{
					return intersection;
				}
				return intersection2;
			}
		}
		Rect bounds3 = Bounds;
		if (bounds3.Contains(outer2.Point))
		{
			Rect bounds4 = Bounds;
			if (!bounds4.Contains(inner2.Point))
			{
				return intersection;
			}
		}
		Rect bounds5 = Bounds;
		if (!bounds5.Contains(outer2.Point))
		{
			Rect bounds6 = Bounds;
			if (!bounds6.Contains(inner2.Point))
			{
				if (flag)
				{
					return intersection;
				}
				if (flag2)
				{
					return intersection2;
				}
				Diagram diagram = Diagram;
				Rect bounds7 = Bounds;
				double x3 = bounds7.X;
				Rect bounds8 = Bounds;
				double num = x3 + bounds8.Width / 2.0;
				Rect bounds9 = Bounds;
				double y3 = bounds9.Y;
				Rect bounds10 = Bounds;
				DiagramPoint diagramPoint = new DiagramPoint(diagram, new Point(num, y3 + bounds10.Height / 2.0));
				return StructureIntersection.ChangeOriginalPointSubstituted(GetOuterIntersection(outer, diagramPoint.TransformTo(inner.Diagram)), value: true);
			}
		}
		return intersection2;
	}

	private bool GetOuterIntersectionCrossing(DiagramPoint outer, DiagramPoint inner)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = Bounds;
		if (!bounds.Contains(outer.Point))
		{
			Rect bounds2 = Bounds;
			if (bounds2.Contains(inner.Point))
			{
				return true;
			}
		}
		return false;
	}

	private bool TryGetOrthogonalOuterIntersection(DiagramPoint point, double dx, double dy, bool crossing, out StructureIntersection intersection)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0389: Unknown result type (might be due to invalid IL or missing references)
		//IL_038e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_0345: Unknown result type (might be due to invalid IL or missing references)
		//IL_034a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Unknown result type (might be due to invalid IL or missing references)
		//IL_027a: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0257: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		Point point2 = point.TransformTo(Diagram).Point;
		if (dx == 0.0 && dy == 0.0)
		{
			switch (Bounds.GetNearestOrthogonalDistance(point2).Position)
			{
			case RelativePositionOfPointToRectangle.Top:
			{
				Diagram diagram4 = Diagram;
				double x2 = point2.X;
				Rect bounds4 = Bounds;
				intersection = new StructureIntersection(new DiagramPoint(diagram4, new Point(x2, bounds4.Top)), BorderNodeDocking.Top, crossing, point);
				return true;
			}
			case RelativePositionOfPointToRectangle.Left:
			{
				Diagram diagram3 = Diagram;
				Rect bounds3 = Bounds;
				intersection = new StructureIntersection(new DiagramPoint(diagram3, new Point(bounds3.Left, point2.Y)), BorderNodeDocking.Left, crossing, point);
				return true;
			}
			case RelativePositionOfPointToRectangle.Bottom:
			{
				Diagram diagram2 = Diagram;
				double x = point2.X;
				Rect bounds2 = Bounds;
				intersection = new StructureIntersection(new DiagramPoint(diagram2, new Point(x, bounds2.Bottom)), BorderNodeDocking.Bottom, crossing, point);
				return true;
			}
			case RelativePositionOfPointToRectangle.Right:
			{
				Diagram diagram = Diagram;
				Rect bounds = Bounds;
				intersection = new StructureIntersection(new DiagramPoint(diagram, new Point(bounds.Right, point2.Y)), BorderNodeDocking.Right, crossing, point);
				return true;
			}
			}
		}
		if (Math.Abs(dx) > Math.Abs(dy))
		{
			double y = point2.Y;
			Rect bounds5 = Bounds;
			if (y >= bounds5.Top)
			{
				double y2 = point2.Y;
				Rect bounds6 = Bounds;
				if (y2 <= bounds6.Bottom)
				{
					Rect bounds7 = Bounds;
					if (bounds7.Contains(point2))
					{
						if (dx > 0.0)
						{
							Diagram diagram5 = Diagram;
							Rect bounds8 = Bounds;
							intersection = new StructureIntersection(new DiagramPoint(diagram5, new Point(bounds8.Right, point2.Y)), BorderNodeDocking.Right, crossing, point);
							return true;
						}
						Diagram diagram6 = Diagram;
						Rect bounds9 = Bounds;
						intersection = new StructureIntersection(new DiagramPoint(diagram6, new Point(bounds9.Left, point2.Y)), BorderNodeDocking.Left, crossing, point);
						return true;
					}
					if (dx > 0.0)
					{
						Diagram diagram7 = Diagram;
						Rect bounds10 = Bounds;
						intersection = new StructureIntersection(new DiagramPoint(diagram7, new Point(bounds10.Left, point2.Y)), BorderNodeDocking.Left, crossing, point);
						return true;
					}
					Diagram diagram8 = Diagram;
					Rect bounds11 = Bounds;
					intersection = new StructureIntersection(new DiagramPoint(diagram8, new Point(bounds11.Right, point2.Y)), BorderNodeDocking.Right, crossing, point);
					return true;
				}
			}
		}
		else
		{
			double x3 = point2.X;
			Rect bounds12 = Bounds;
			if (x3 >= bounds12.Left)
			{
				double x4 = point2.X;
				Rect bounds13 = Bounds;
				if (x4 <= bounds13.Right)
				{
					Rect bounds14 = Bounds;
					if (bounds14.Contains(point2))
					{
						if (dy > 0.0)
						{
							Diagram diagram9 = Diagram;
							double x5 = point2.X;
							Rect bounds15 = Bounds;
							intersection = new StructureIntersection(new DiagramPoint(diagram9, new Point(x5, bounds15.Bottom)), BorderNodeDocking.Bottom, crossing, point);
							return true;
						}
						Diagram diagram10 = Diagram;
						double x6 = point2.X;
						Rect bounds16 = Bounds;
						intersection = new StructureIntersection(new DiagramPoint(diagram10, new Point(x6, bounds16.Top)), BorderNodeDocking.Top, crossing, point);
						return true;
					}
					if (dy > 0.0)
					{
						Diagram diagram11 = Diagram;
						double x7 = point2.X;
						Rect bounds17 = Bounds;
						intersection = new StructureIntersection(new DiagramPoint(diagram11, new Point(x7, bounds17.Top)), BorderNodeDocking.Top, crossing, point);
						return true;
					}
					Diagram diagram12 = Diagram;
					double x8 = point2.X;
					Rect bounds18 = Bounds;
					intersection = new StructureIntersection(new DiagramPoint(diagram12, new Point(x8, bounds18.Bottom)), BorderNodeDocking.Bottom, crossing, point);
					return true;
				}
			}
		}
		intersection = default;
		return false;
	}

	private StructureIntersection GetInnerIntersection(DiagramPoint sibling1, DiagramPoint sibling2, IWiringBehavior wiringBehavior)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_023b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0240: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Unknown result type (might be due to invalid IL or missing references)
		//IL_025f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_026c: Unknown result type (might be due to invalid IL or missing references)
		NestedDiagramSpatialRelationship nestedDiagramSpatialRelationship = GetNestedDiagramSpatialRelationship(sibling1.Diagram as NestedDiagram, sibling2.Diagram as NestedDiagram);
		if (nestedDiagramSpatialRelationship.Stacked)
		{
			throw new NotSupportedException("Cannot get intersection point for siblings diagrams");
		}
		bool innerIntersectionCrossing = GetInnerIntersectionCrossing(sibling1, sibling2, wiringBehavior);
		Point val = sibling1.Diagram.TransformPoint(sibling1.Point, this);
		Point val2 = sibling2.Diagram.TransformPoint(sibling2.Point, this);
		double num;
		if (nestedDiagramSpatialRelationship.Orientation == SpatialOrientation.Horizontal)
		{
			num = 0.0;
			double y = val.Y;
			Rect separator = nestedDiagramSpatialRelationship.Separator;
			if (y >= separator.Top)
			{
				double y2 = val.Y;
				Rect separator2 = nestedDiagramSpatialRelationship.Separator;
				if (y2 <= separator2.Bottom)
				{
					num = val.Y;
					goto IL_011c;
				}
			}
			double y3 = val2.Y;
			Rect separator3 = nestedDiagramSpatialRelationship.Separator;
			if (y3 >= separator3.Top)
			{
				double y4 = val.Y;
				Rect separator4 = nestedDiagramSpatialRelationship.Separator;
				if (y4 <= separator4.Bottom)
				{
					num = val2.Y;
					goto IL_011c;
				}
			}
			Rect separator5 = nestedDiagramSpatialRelationship.Separator;
			double top = separator5.Top;
			Rect separator6 = nestedDiagramSpatialRelationship.Separator;
			num = top + separator6.Height / 2.0;
			goto IL_011c;
		}
		double num2;
		if (nestedDiagramSpatialRelationship.Orientation == SpatialOrientation.Vertical)
		{
			num2 = 0.0;
			double x = val.X;
			Rect separator7 = nestedDiagramSpatialRelationship.Separator;
			if (x >= separator7.Left)
			{
				double x2 = val.X;
				Rect separator8 = nestedDiagramSpatialRelationship.Separator;
				if (x2 <= separator8.Right)
				{
					num2 = val.X;
					goto IL_0228;
				}
			}
			double x3 = val2.X;
			Rect separator9 = nestedDiagramSpatialRelationship.Separator;
			if (x3 >= separator9.Left)
			{
				double x4 = val.X;
				Rect separator10 = nestedDiagramSpatialRelationship.Separator;
				if (x4 <= separator10.Right)
				{
					num2 = val2.X;
					goto IL_0228;
				}
			}
			Rect separator11 = nestedDiagramSpatialRelationship.Separator;
			double left = separator11.Left;
			Rect separator12 = nestedDiagramSpatialRelationship.Separator;
			num2 = left + separator12.Width / 2.0;
			goto IL_0228;
		}
		throw new NotSupportedException("Cannot get intersection point for siblings diagrams");
		IL_011c:
		Rect separator13 = nestedDiagramSpatialRelationship.Separator;
		double x5 = separator13.X;
		Rect separator14 = nestedDiagramSpatialRelationship.Separator;
		Point p = this.TransformPoint(new Point(x5 + separator14.Width / 2.0, num), Diagram);
		return new StructureIntersection(new DiagramPoint(Diagram, p), BorderNodeDocking.VerticalSplitter, innerIntersectionCrossing, sibling1);
		IL_0228:
		double num3 = num2;
		Rect separator15 = nestedDiagramSpatialRelationship.Separator;
		double y5 = separator15.Y;
		Rect separator16 = nestedDiagramSpatialRelationship.Separator;
		Point p2 = this.TransformPoint(new Point(num3, y5 + separator16.Height / 2.0), Diagram);
		return new StructureIntersection(new DiagramPoint(Diagram, p2), BorderNodeDocking.HorizontalSplitter, innerIntersectionCrossing, sibling1);
	}

	private static bool GetInnerIntersectionCrossing(DiagramPoint sibling1, DiagramPoint sibling2, IWiringBehavior wiringBehavior)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Structure structure = sibling1.Diagram.Parent as Structure;
		_ = sibling2.Diagram.Parent;
		if (sibling1.InBounds && sibling2.InBounds)
		{
			return true;
		}
		if (sibling2.InBounds)
		{
			Rect bounds = structure.Bounds;
			if (bounds.Contains(sibling1.TransformTo(structure.Parent as Diagram).Point))
			{
				return true;
			}
		}
		if (wiringBehavior != null && wiringBehavior.PassesThroughDiagram(sibling2.Diagram, sibling1, sibling2))
		{
			return true;
		}
		return false;
	}

	public NestedDiagramSpatialRelationship GetNestedDiagramSpatialRelationship(NestedDiagram sibling1, NestedDiagram sibling2)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_022a: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0283: Unknown result type (might be due to invalid IL or missing references)
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		//IL_029f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_02af: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Unknown result type (might be due to invalid IL or missing references)
		if (sibling1 == null)
		{
			throw new ArgumentNullException("sibling1");
		}
		if (sibling2 == null)
		{
			throw new ArgumentNullException("sibling2");
		}
		if (!NestedDiagrams.Contains(sibling1))
		{
			throw new ArgumentException("Not a child of the structure", "sibling1");
		}
		if (!NestedDiagrams.Contains(sibling2))
		{
			throw new ArgumentException("Not a child of the structure", "sibling2");
		}
		Rect bounds = sibling1.Bounds;
		bounds.Intersect(sibling2.Bounds);
		if (bounds == sibling1.Bounds)
		{
			return new NestedDiagramSpatialRelationship(stacked: true);
		}
		if (bounds.Width > 0.0 || bounds.Height > 0.0)
		{
			throw new InvalidOperationException("Cannot get the relationship between overlapping nested diagrams");
		}
		Rect bounds2 = sibling1.Bounds;
		double top = bounds2.Top;
		Rect bounds3 = sibling2.Bounds;
		double num = Math.Max(top, bounds3.Top);
		Rect bounds4 = sibling1.Bounds;
		double bottom = bounds4.Bottom;
		Rect bounds5 = sibling2.Bounds;
		double num2 = Math.Min(bottom, bounds5.Bottom);
		double num3 = num2 - num;
		Rect bounds6 = sibling1.Bounds;
		double left = bounds6.Left;
		Rect bounds7 = sibling2.Bounds;
		double num4 = Math.Max(left, bounds7.Left);
		Rect bounds8 = sibling1.Bounds;
		double right = bounds8.Right;
		Rect bounds9 = sibling2.Bounds;
		double num5 = Math.Min(right, bounds9.Right);
		double num6 = num5 - num4;
		if (num3 > 0.0)
		{
			Rect bounds10 = sibling1.Bounds;
			double left2 = bounds10.Left;
			Rect bounds11 = sibling2.Bounds;
			NestedDiagram nestedDiagram = ((left2 < bounds11.Left) ? sibling1 : sibling2);
			NestedDiagram nestedDiagram2 = ((nestedDiagram == sibling1) ? sibling2 : sibling1);
			Rect bounds12 = nestedDiagram.Bounds;
			double right2 = bounds12.Right;
			Rect bounds13 = nestedDiagram.Bounds;
			double top2 = bounds13.Top;
			Rect bounds14 = nestedDiagram2.Bounds;
			Point val = new Point(right2, Math.Max(top2, bounds14.Top));
			Rect bounds15 = nestedDiagram2.Bounds;
			double left3 = bounds15.Left;
			Rect bounds16 = nestedDiagram.Bounds;
			double bottom2 = bounds16.Bottom;
			Rect bounds17 = nestedDiagram2.Bounds;
			Point val2 = new Point(left3, Math.Min(bottom2, bounds17.Bottom));
			return new NestedDiagramSpatialRelationship(SpatialOrientation.Horizontal, nestedDiagram, nestedDiagram2, new Rect(val, val2));
		}
		if (num6 > 0.0)
		{
			Rect bounds18 = sibling1.Bounds;
			double top3 = bounds18.Top;
			Rect bounds19 = sibling2.Bounds;
			NestedDiagram nestedDiagram3 = ((top3 < bounds19.Top) ? sibling1 : sibling2);
			NestedDiagram nestedDiagram4 = ((nestedDiagram3 == sibling1) ? sibling2 : sibling1);
			Rect bounds20 = nestedDiagram3.Bounds;
			double left4 = bounds20.Left;
			Rect bounds21 = nestedDiagram4.Bounds;
			double num7 = Math.Max(left4, bounds21.Left);
			Rect bounds22 = nestedDiagram3.Bounds;
			Point val3 = new Point(num7, bounds22.Bottom);
			Rect bounds23 = nestedDiagram3.Bounds;
			double right3 = bounds23.Right;
			Rect bounds24 = nestedDiagram4.Bounds;
			double num8 = Math.Min(right3, bounds24.Right);
			Rect bounds25 = nestedDiagram4.Bounds;
			Point val4 = new Point(num8, bounds25.Top);
			return new NestedDiagramSpatialRelationship(SpatialOrientation.Vertical, nestedDiagram3, nestedDiagram4, new Rect(val3, val4));
		}
		throw new InvalidOperationException("The siblings diagrams have no sides in common");
	}

	public WireJoint PreviewEndWiring(WiringContext wiringContext, WireRouteHint userHint, DiagramPoint p)
	{
		return wiringContext.PreviewEndOnStructure(userHint, this, p);
	}

	public WiringResult EndWiring(WiringContext context, WireRouteHint userHint, DiagramPoint p)
	{
		return context.EndOnStructure(userHint, this, p);
	}

	public WiringResult EndWiring(WiringContext context, WireRouteHint userHint)
	{
		throw new NotImplementedException();
	}
}
