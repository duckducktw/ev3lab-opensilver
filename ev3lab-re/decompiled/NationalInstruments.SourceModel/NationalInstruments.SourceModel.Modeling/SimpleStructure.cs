using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("Microsoft.Maintainability", "CA1501:AvoidExcessiveInheritance", Justification = "TODO")]
public abstract class SimpleStructure : Structure
{
	private NestedDiagram _nestedDiagram;

	private TypeFilteredCollection<SimpleTunnel, Element> _simpleTunnels;

	public IList<SimpleTunnel> Tunnels
	{
		get
		{
			if (_simpleTunnels == null)
			{
				_simpleTunnels = new TypeFilteredCollection<SimpleTunnel, Element>(Children);
			}
			return _simpleTunnels;
		}
	}

	public NestedDiagram NestedDiagram
	{
		get
		{
			return _nestedDiagram;
		}
		set
		{
			if (_nestedDiagram != null)
			{
				Children.Remove(_nestedDiagram);
			}
			_nestedDiagram = value;
			if (_nestedDiagram != null)
			{
				Children.Add(_nestedDiagram);
			}
		}
	}

	public override IEnumerable<NestedDiagram> VisibleNestedDiagrams => NestedDiagrams;

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	protected SimpleStructure()
	{
		_nestedDiagram = CreateNestedDiagram();
		NestedDiagrams.Add(_nestedDiagram);
	}

	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	public void TransferToSiblingStructure(SimpleStructure destination)
	{
		if (Parent == null || !(Parent is Diagram))
		{
			throw new InvalidOperationException("Structure must be a child of a Diagram");
		}
		if (destination.Parent == null || !(destination.Parent is Diagram))
		{
			throw new ArgumentException("Structure must be a child of a Diagram", "destination");
		}
		if (Diagram != destination.Diagram)
		{
			throw new ArgumentException("The two structures must have the same parent diagram", "destination");
		}
		if (!TryTransferToSiblingStructure(destination))
		{
			throw new ArgumentException("The structures connections and contents cannot be transferred", "destination");
		}
		TransferProperties(destination);
		List<Mapping<DisconnectedJoint>> source = DisconnectBorderNodes();
		List<DisconnectedJoint> source2 = TransferNodesAndWires(NestedDiagram, destination.NestedDiagram);
		List<Mapping<WireableTerminal>> list = TransferBorderNodes(destination, BorderNodes);
		foreach (Mapping<WireableTerminal> terminalMapping in list)
		{
			Func<Mapping<DisconnectedJoint>, bool> predicate = (Mapping<DisconnectedJoint> d) =>
			{
				_ = d.From;
				WireableTerminal terminal = d.From.Terminal;
				Mapping<WireableTerminal> mapping4 = terminalMapping;
				return terminal == mapping4.From;
			};
			WireJoint wireJoint = (from d in source.Where(predicate)
				select d.From.Joint).SingleOrDefault();
			WireJoint wireJoint2 = (from d in source.Where((Mapping<DisconnectedJoint> d) =>
				{
					_ = d.To;
					WireableTerminal terminal = d.To.Terminal;
					Mapping<WireableTerminal> mapping4 = terminalMapping;
					return terminal == mapping4.From;
				})
				select d.To.Joint).SingleOrDefault();
			if (wireJoint != null)
			{
				WiringContext context = wireJoint.StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.None);
				Mapping<WireableTerminal> mapping = terminalMapping;
				mapping.To.EndWiring(context, WireRouteHint.AnyDirection);
			}
			if (wireJoint2 != null)
			{
				WiringContext context2 = wireJoint2.StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.None);
				Mapping<WireableTerminal> mapping2 = terminalMapping;
				mapping2.To.EndWiring(context2, WireRouteHint.AnyDirection);
			}
		}
		foreach (StructureBuiltIn item in NestedDiagram.Nodes.OfType<StructureBuiltIn>())
		{
			List<Mapping<WireableTerminal>> list2 = TransferBuiltIn(destination, item);
			foreach (Mapping<WireableTerminal> terminalMapping2 in list2)
			{
				Func<DisconnectedJoint, bool> predicate2 = (DisconnectedJoint d) =>
				{
					WireableTerminal terminal = d.Terminal;
					Mapping<WireableTerminal> mapping4 = terminalMapping2;
					return terminal == mapping4.From;
				};
				WireJoint wireJoint3 = (from d in source2.Where(predicate2)
					select d.Joint).SingleOrDefault();
				if (wireJoint3 != null)
				{
					WiringContext context3 = wireJoint3.StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.None);
					Mapping<WireableTerminal> mapping3 = terminalMapping2;
					mapping3.To.EndWiring(context3, WireRouteHint.AnyDirection);
				}
			}
		}
	}

	protected virtual bool TryTransferToSiblingStructure(SimpleStructure destination)
	{
		throw new NotImplementedException();
	}

	protected virtual void TransferProperties(SimpleStructure destination)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		destination.Bounds = Bounds;
		destination.EnsureView();
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Builtin", Justification = "TODO")]
	protected virtual List<Mapping<WireableTerminal>> TransferBuiltIn(SimpleStructure destination, StructureBuiltIn sourceBuiltin)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	protected virtual List<Mapping<WireableTerminal>> TransferBorderNodes(SimpleStructure destination, IList<BorderNode> sourceBorderNodes)
	{
		throw new NotImplementedException();
	}

	public override IBorderNodeGuide GetGuide(BorderNode borderNode)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		return new RectangleGuide(new Rect(0.0, 0.0, Width, Height), RectangleSides.All, BorderNodeDocking.None, OuterBorderThickness, BorderNodes.Where((BorderNode node) => node != borderNode).Select((BorderNode node) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return node.Bounds;
		}));
	}

	[SuppressMessage("Microsoft.Design", "CA1004:GenericMethodsShouldProvideTypeParameter", Justification = "Make sense to me")]
	public T MakeSimpleTunnel<T>() where T : SimpleTunnel, new()
	{
		T val = new T
		{
			Relationship = BorderNodeRelationship.AncestorToDescendant,
			Multiplicity = BorderNodeMultiplicity.OneToOne
		};
		AddSimpleTunnel(val);
		return val;
	}

	public void AddSimpleTunnel(SimpleTunnel simpleTunnel)
	{
		if (!BorderNodes.Contains(simpleTunnel))
		{
			BorderNodes.Add(simpleTunnel);
		}
		BorderNodeTerminal borderNodeTerminal = simpleTunnel.PrimaryOuterTerminal;
		if (borderNodeTerminal == null)
		{
			borderNodeTerminal = simpleTunnel.MakePrimaryOuterTerminal(this);
		}
		if (!Terminals.Contains(borderNodeTerminal))
		{
			Terminals.AddAlias(borderNodeTerminal);
			borderNodeTerminal.Identifier = Identifier;
		}
		BorderNodeTerminal borderNodeTerminal2 = simpleTunnel.PrimaryInnerTerminals.FirstOrDefault();
		if (borderNodeTerminal2 == null)
		{
			borderNodeTerminal2 = simpleTunnel.MakePrimaryInnerTerminal(NestedDiagram);
		}
		if (!NestedDiagram.Terminals.Contains(borderNodeTerminal2))
		{
			NestedDiagram.Terminals.AddAlias(borderNodeTerminal2);
			borderNodeTerminal2.Identifier = NestedDiagram.Identifier;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "NestedDiagram", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "NestedDiagrams", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(NestedDiagrams.Count == 1, "invalid NestedDiagrams.Count; must on have one NestedDiagram");
		return base.CheckModel(context);
	}

	public override void EnsureModel(ValidationContext context)
	{
		if (NestedDiagrams.Count == 0)
		{
			_nestedDiagram = CreateNestedDiagram();
			NestedDiagrams.Add(_nestedDiagram);
		}
		else if (NestedDiagrams.Count > 1)
		{
			while (NestedDiagrams.Count != 1)
			{
				NestedDiagrams.RemoveAt(NestedDiagrams.Count - 1);
			}
		}
	}

	public override void EnsureView(ValidationContext context)
	{
		base.EnsureView(context);
	}

	public override void EnsureView()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		base.EnsureView();
		NestedDiagram nestedDiagram = NestedDiagram;
		Thickness outerBorderThickness = OuterBorderThickness;
		nestedDiagram.Left = outerBorderThickness.Left;
		NestedDiagram nestedDiagram2 = NestedDiagram;
		Thickness outerBorderThickness2 = OuterBorderThickness;
		nestedDiagram2.Top = outerBorderThickness2.Top;
		NestedDiagram nestedDiagram3 = NestedDiagram;
		double width = Width;
		Thickness outerBorderThickness3 = OuterBorderThickness;
		double left = outerBorderThickness3.Left;
		Thickness outerBorderThickness4 = OuterBorderThickness;
		nestedDiagram3.Width = width - (left + outerBorderThickness4.Right);
		NestedDiagram nestedDiagram4 = NestedDiagram;
		double height = Height;
		Thickness outerBorderThickness5 = OuterBorderThickness;
		double top = outerBorderThickness5.Top;
		Thickness outerBorderThickness6 = OuterBorderThickness;
		nestedDiagram4.Height = height - (top + outerBorderThickness6.Bottom);
	}

	protected override void OnParse(ContentState oldState)
	{
		base.OnParse(oldState);
		EnsureView();
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitSimpleStructure(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}
}
