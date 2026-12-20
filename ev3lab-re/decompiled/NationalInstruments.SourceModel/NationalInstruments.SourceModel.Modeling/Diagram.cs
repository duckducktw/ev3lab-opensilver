using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.SourceModel.Modeling;

public abstract class Diagram : Wireable, IViewDiagram, IViewConnectable, IViewElement, IWiringEnd, IMergeTarget
{
	private ViewElementHelper<Diagram> _viewModel;

	private TypeFilteredCollection<Node, Element> _nodes;

	private TypeFilteredCollection<Wire, Element> _wires;

	private TypeFilteredCollection<Connectable, Element> _connectables;

	private List<IDiagramDescendant> _descendants = new List<IDiagramDescendant>();

	public override bool Aggregrate => false;

	public IParentChildCollection<Node> Nodes
	{
		get
		{
			if (_nodes == null)
			{
				_nodes = new TypeFilteredCollection<Node, Element>(Children);
			}
			return _nodes;
		}
	}

	public IParentChildCollection<Wire> Wires
	{
		get
		{
			if (_wires == null)
			{
				_wires = new TypeFilteredCollection<Wire, Element>(Children);
			}
			return _wires;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Connectables", Justification = "TODO")]
	public IParentChildCollection<Connectable> Connectables
	{
		get
		{
			if (_connectables == null)
			{
				_connectables = new TypeFilteredCollection<Connectable, Element>(Children);
			}
			return _connectables;
		}
	}

	public RootDiagram RootDiagram
	{
		get
		{
			Diagram diagram = this;
			while (diagram.AncestorDiagram != null)
			{
				diagram = diagram.AncestorDiagram;
			}
			return diagram as RootDiagram;
		}
	}

	public Diagram AncestorDiagram => GetFirstAncestorOfType<Diagram>();

	public Element LogicalModel => this;

	public double Left
	{
		get
		{
			return _viewModel.Left;
		}
		set
		{
			UpdateBounds((double left) =>
			{
				_viewModel.Left = left;
			}, value);
		}
	}

	public double Top
	{
		get
		{
			return _viewModel.Top;
		}
		set
		{
			UpdateBounds((double top) =>
			{
				_viewModel.Top = top;
			}, value);
		}
	}

	public double Width
	{
		get
		{
			return _viewModel.Width;
		}
		set
		{
			UpdateBounds((double w) =>
			{
				_viewModel.Width = w;
			}, value);
		}
	}

	public double Height
	{
		get
		{
			return _viewModel.Height;
		}
		set
		{
			UpdateBounds((double h) =>
			{
				_viewModel.Height = h;
			}, value);
		}
	}

	public Rect Bounds
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _viewModel.Bounds;
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			UpdateBounds((Rect b) =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				_viewModel.Bounds = b;
			}, value);
		}
	}

	public Size MinimumSize
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return _viewModel.MinimumSize;
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_viewModel.MinimumSize = value;
		}
	}

	public double Angle
	{
		get
		{
			return _viewModel.Angle;
		}
		set
		{
			_viewModel.Angle = value;
		}
	}

	public double Scale
	{
		get
		{
			return _viewModel.Scale;
		}
		set
		{
			_viewModel.Scale = value;
		}
	}

	public Transform Transform => _viewModel.Transform;

	public virtual bool Selectable => false;

	public virtual bool FavorChildSelection => true;

	public virtual bool Resizable => false;

	public virtual bool Reparentable => false;

	public IEnumerable<Terminal> VisibleTerminals => Terminals;

	public string Template
	{
		get
		{
			return string.Empty;
		}
		set
		{
			throw new NotImplementedException();
		}
	}

	protected Diagram()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		_viewModel = new ViewElementHelper<Diagram>(this);
		MinimumSize = new Size(50.0, 50.0);
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Wereworkingwithdiagramshere")]
	public bool IsDiagramDescendantOf(Diagram otherDiagram)
	{
		if (otherDiagram == null)
		{
			throw new ArgumentNullException("otherDiagram");
		}
		return GetAncestors().Contains(otherDiagram);
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Wereworkingwithdiagramshere")]
	public bool IsDiagramAncestorOf(Diagram otherDiagram)
	{
		if (otherDiagram == null)
		{
			throw new ArgumentNullException("otherDiagram");
		}
		return otherDiagram.IsDiagramDescendantOf(this);
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Wereworkingwithdiagramshere")]
	public bool IsDiagramSiblingOf(Diagram otherDiagram)
	{
		if (otherDiagram == null)
		{
			throw new ArgumentNullException("otherDiagram");
		}
		return otherDiagram.Parent == Parent;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override Terminal CreateTerminal(string id)
	{
		throw new NotImplementedException();
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitDiagram(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	public override void OnPropertyChanged(string propertyName)
	{
		base.OnPropertyChanged(propertyName);
		_viewModel.OnPropertyChanged(propertyName);
	}

	public virtual bool CheckView(ValidationContext context)
	{
		return context.IsValid;
	}

	public virtual void EnsureView(ValidationContext context)
	{
		EnsureView();
	}

	public virtual void EnsureView()
	{
	}

	public Diagram PointToVisibleDiagram(Point point)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (!Contains(point))
		{
			return null;
		}
		foreach (Structure item in Nodes.OfType<Structure>())
		{
			foreach (NestedDiagram visibleNestedDiagram in item.VisibleNestedDiagrams)
			{
				Point point2 = this.TransformPoint(point, visibleNestedDiagram);
				Diagram diagram = visibleNestedDiagram.PointToVisibleDiagram(point2);
				if (diagram != null)
				{
					return diagram;
				}
			}
		}
		return this;
	}

	public IEnumerable<IViewElement> HitTest(Rect r)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return _viewModel.HitTest(r);
	}

	internal bool Contains(Point relativePoint)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Diagram rootDiagram = RootDiagram;
		if (rootDiagram == this)
		{
			return true;
		}
		Rect val = new Rect(new Point(0.0, 0.0), new Point(Width, Height));
		return val.Contains(relativePoint);
	}

	private void UpdateBounds<T>(Action<T> updater, T value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = _viewModel.Bounds;
		updater(value);
		if (bounds != _viewModel.Bounds)
		{
			OnBoundsChanged(bounds, _viewModel.Bounds);
		}
	}

	protected virtual void OnBoundsChanged(Rect oldBounds, Rect newBounds)
	{
	}

	public Connectable GetConnectableWithPath(string[] identifiers)
	{
		if (identifiers == null || identifiers.Length == 0)
		{
			throw new ArgumentException("cannot have a null or zero lenth identifier path", "identifiers");
		}
		int num = 0;
		if (identifiers[0] == Identifier)
		{
			num = 1;
		}
		string message = string.Format(CultureInfo.InvariantCulture, "invalid connectable identifier path, could not find connectable with the id '{0}'", new object[1] { identifiers[^1] });
		Diagram diagram = this;
		for (int i = num; i < identifiers.Length - 1; i++)
		{
			if (diagram.TryGetConnectable(identifiers[i], out var connectable))
			{
				if (!(connectable is Diagram diagram2))
				{
					throw new ArgumentException(message, "identifiers");
				}
				diagram = diagram2;
				continue;
			}
			throw new ArgumentException(message, "identifiers");
		}
		if (diagram.TryGetConnectable(identifiers[^1], out var connectable2))
		{
			return connectable2;
		}
		throw new ArgumentException(message, "identifiers");
	}

	public Connectable GetConnectableWithPath(string path)
	{
		return GetConnectableWithPath(ConvertStringToIdentifiers(path));
	}

	public WireableTerminal GetTerminalWithPath(string[] identifiers)
	{
		string[] array = new string[identifiers.Length - 1];
		Array.Copy(identifiers, array, identifiers.Length - 1);
		Wireable wireable = (Wireable)GetConnectableWithPath(array);
		return wireable.GetWireableTerminal(identifiers[^1]);
	}

	public WireableTerminal GetTerminalWithPath(string path)
	{
		return GetTerminalWithPath(ConvertStringToIdentifiers(path));
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string[] ConvertStringToIdentifiers(string path)
	{
		List<string> list = new List<string>();
		using MixedInlineTokenizer mixedInlineTokenizer = new MixedInlineTokenizer(path);
		while (true)
		{
			InlineToken inlineToken = mixedInlineTokenizer.ReadToken();
			if (inlineToken.TokenType != InlineTokenType.Identifier)
			{
				throw new ArgumentException("not a valid path", "path");
			}
			list.Add(inlineToken.Text);
			if (mixedInlineTokenizer.PeekTokenType() != InlineTokenType.Colon)
			{
				break;
			}
			mixedInlineTokenizer.EatToken();
		}
		if (mixedInlineTokenizer.PeekTokenType() == InlineTokenType.EndOfStream)
		{
			return list.ToArray();
		}
		throw new ArgumentException("not a valid path", "path");
	}

	public virtual Connectable GetConnectable(string identifier)
	{
		for (int i = 0; i < _descendants.Count; i++)
		{
			if (_descendants[i].Identifier == identifier)
			{
				return (Connectable)_descendants[i];
			}
		}
		throw new ArgumentException("the connectable cannot be found", "identifier");
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public virtual Wireable GetWireable(string identifier)
	{
		for (int i = 0; i < _descendants.Count; i++)
		{
			if (_descendants[i].Identifier == identifier)
			{
				return (Wireable)_descendants[i];
			}
		}
		throw new ArgumentException("the connectable cannot be found", "identifier");
	}

	public virtual bool TryGetConnectable(string identifier, out Connectable connectable)
	{
		connectable = null;
		for (int i = 0; i < _descendants.Count; i++)
		{
			if (_descendants[i].Identifier == identifier)
			{
				connectable = (Connectable)_descendants[i];
				return true;
			}
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "wireable", Justification = "TODO")]
	public virtual bool TryGetWireable(string identifier, out Wireable wireable)
	{
		wireable = null;
		for (int i = 0; i < _descendants.Count; i++)
		{
			if (_descendants[i].Identifier == identifier)
			{
				wireable = (Wireable)_descendants[i];
				return true;
			}
		}
		return false;
	}

	public virtual bool TryGetDescendant(string identifier, out IDiagramDescendant descendant)
	{
		descendant = null;
		for (int i = 0; i < _descendants.Count; i++)
		{
			if (_descendants[i].Identifier == identifier)
			{
				descendant = _descendants[i];
				return true;
			}
		}
		return false;
	}

	internal bool HasDiagramDescendantIdentitifer(string identifier)
	{
		for (int i = 0; i < _descendants.Count; i++)
		{
			if (_descendants[i].Identifier == identifier)
			{
				return true;
			}
		}
		return false;
	}

	public void AddDiagramDescendant(IDiagramDescendant descendant)
	{
		if (descendant == null)
		{
			throw new ArgumentNullException("descendant");
		}
		bool flag = false;
		if (string.IsNullOrEmpty(descendant.Identifier))
		{
			flag = true;
		}
		else if (HasDiagramDescendantIdentitifer(descendant.Identifier))
		{
			flag = true;
		}
		if (flag)
		{
			int num = _descendants.Count + 1;
			string identifier;
			while (true)
			{
				identifier = string.Format(CultureInfo.InvariantCulture, descendant.IdentifierFormat, new object[1] { num.ToString(CultureInfo.InvariantCulture) });
				if (!HasDiagramDescendantIdentitifer(identifier))
				{
					break;
				}
				num++;
			}
			descendant.Identifier = identifier;
		}
		_descendants.Add(descendant);
		int index = _descendants.Count - 1;
		TransactionRecruiter.EnlistListItem(this, _descendants, ListChangeTypes.Add, null, descendant, index, TransactionHints.None);
	}

	internal static void AddDiagramDescendantToDiagrams(IEnumerable<Diagram> diagrams, IDiagramDescendant descendant)
	{
		if (descendant == null)
		{
			throw new ArgumentNullException("descendant");
		}
		bool flag = false;
		if (string.IsNullOrEmpty(descendant.Identifier))
		{
			flag = true;
		}
		else if (diagrams.Any((Diagram d) => d.HasDiagramDescendantIdentitifer(descendant.Identifier)))
		{
			flag = true;
		}
		if (flag)
		{
			int num = 0;
			foreach (Diagram diagram in diagrams)
			{
				if (diagram._descendants.Count > num)
				{
					num = diagram._descendants.Count;
				}
			}
			string identifier;
			while (true)
			{
				identifier = string.Format(CultureInfo.InvariantCulture, descendant.IdentifierFormat, new object[1] { num.ToString(CultureInfo.InvariantCulture) });
				if (!diagrams.Any((Diagram d) => d.HasDiagramDescendantIdentitifer(identifier)))
				{
					break;
				}
				num++;
			}
			descendant.Identifier = identifier;
		}
		foreach (Diagram diagram2 in diagrams)
		{
			diagram2._descendants.Add(descendant);
			int index = diagram2._descendants.Count - 1;
			diagram2.TransactionRecruiter.EnlistListItem(diagram2, diagram2._descendants, ListChangeTypes.Add, null, descendant, index, TransactionHints.None);
		}
	}

	public void RemoveDiagramDescendant(IDiagramDescendant descendant)
	{
		int index = _descendants.IndexOf(descendant);
		_descendants.Remove(descendant);
		TransactionRecruiter.EnlistListItem(this, _descendants, ListChangeTypes.Remove, descendant, null, index, TransactionHints.None);
	}

	public override void SwapConnections(Connectable connectable)
	{
		throw new NotImplementedException();
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public WiringResult WireWithin(IWiringStart start, IWiringEnd end, IList<DiagramPoint> tackPoints)
	{
		if (start == null)
		{
			throw new ArgumentNullException("start");
		}
		if (end == null)
		{
			throw new ArgumentNullException("end");
		}
		if (tackPoints.Count < 2)
		{
			throw new ArgumentException("There must be at least two task points", "tackPoints");
		}
		WireRouteHint anyDirection = WireRouteHint.AnyDirection;
		WiringContext wiringContext = start.StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.Clip, tackPoints[0]);
		for (int i = 1; i < tackPoints.Count - 1; i++)
		{
			wiringContext.TackCurrentWire(anyDirection, tackPoints[i], WiringTackBehavior.HitVisibleDiagram);
		}
		return end.EndWiring(wiringContext, anyDirection, tackPoints[tackPoints.Count - 1]);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public WiringResult WireWithin(IWiringStart start, IWiringEnd end)
	{
		if (start == null)
		{
			throw new ArgumentNullException("start");
		}
		if (end == null)
		{
			throw new ArgumentNullException("end");
		}
		WiringContext context = start.StartWiring(WiringScope.IntraDiagram, WireDanglingEndHandling.Clip);
		return end.EndWiring(context, WireRouteHint.AnyDirection);
	}

	public WiringResult WireWithinNoAutoRouting(IWiringStart start, IWiringEnd end)
	{
		if (start == null)
		{
			throw new ArgumentNullException("start");
		}
		if (end == null)
		{
			throw new ArgumentNullException("end");
		}
		bool autoRoutingEnabled = start.WiringBehavior.AutoRoutingEnabled;
		start.WiringBehavior.AutoRoutingEnabled = false;
		WiringResult result = WireWithin(start, end);
		start.WiringBehavior.AutoRoutingEnabled = autoRoutingEnabled;
		return result;
	}

	public WiringResult WireWithin(string startIdentifierPath, string endIdentifierPath)
	{
		return WireWithin(GetTerminalWithPath(startIdentifierPath), GetTerminalWithPath(endIdentifierPath));
	}

	public WiringResult WireWithin(string wireDescription)
	{
		if (Model == null)
		{
			throw new InvalidOperationException("Requires a model");
		}
		if (Model.DefaultWiringBehavior == null)
		{
			throw new InvalidOperationException("Requires a wiring behavior");
		}
		Wire wire = Model.DefaultWiringBehavior.CreateWire();
		try
		{
			Wires.Add(wire);
			WireDescription wireDescription2 = new WireDescription(wire, XmlModelParser.ParseJoints(wireDescription));
			DiagramWireDescriptionContext context = new DiagramWireDescriptionContext(this);
			if (!wireDescription2.TryConnectAndLayoutWire(context))
			{
				throw new ArgumentException("Bad wire description", "wireDescription");
			}
			return new WiringResult(from j in wire.WalkJoints()
				select j.Current, Enumerable.Empty<Mapping<WireJoint>>());
		}
		catch
		{
			Wires.Remove(wire);
			throw;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Diagram> GetPathToDiagram(Diagram endDiagram)
	{
		List<Diagram> list = new List<Diagram>();
		List<Diagram> list2 = CollectParentDiagrams(this, RootDiagram);
		List<Diagram> list3 = CollectParentDiagrams(endDiagram, endDiagram.RootDiagram);
		Diagram diagram = null;
		NestedDiagram nestedDiagram = null;
		NestedDiagram nestedDiagram2 = null;
		foreach (Diagram item in list2)
		{
			foreach (Diagram item2 in list3)
			{
				if (item == item2)
				{
					diagram = item;
					break;
				}
				if (item.IsDiagramSiblingOf(item2))
				{
					nestedDiagram = (NestedDiagram)item;
					nestedDiagram2 = (NestedDiagram)item2;
					break;
				}
			}
			if (nestedDiagram != null || diagram != null)
			{
				break;
			}
		}
		int num = 0;
		num = ((nestedDiagram == null) ? list2.IndexOf(diagram) : list2.IndexOf(nestedDiagram));
		for (int i = 0; i < num; i++)
		{
			list.Add(list2[i]);
		}
		if (nestedDiagram != null)
		{
			for (NestedDiagram nestedDiagram3 = nestedDiagram; nestedDiagram3 != nestedDiagram2; nestedDiagram3 = ((nestedDiagram.Index >= nestedDiagram2.Index) ? nestedDiagram3.PreviousNestedDiagram : nestedDiagram3.NextNestedDiagram))
			{
				list.Add(nestedDiagram3);
			}
		}
		num = ((nestedDiagram2 == null) ? list3.IndexOf(diagram) : list3.IndexOf(nestedDiagram2));
		for (int num2 = num; num2 >= 0; num2--)
		{
			list.Add(list3[num2]);
		}
		return list;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private List<Diagram> CollectParentDiagrams(Diagram startDiagram, Diagram endDiagram)
	{
		List<Diagram> list = new List<Diagram>();
		Diagram diagram = startDiagram;
		while (diagram != null && diagram != endDiagram)
		{
			list.Add(diagram);
			diagram = diagram.AncestorDiagram;
		}
		list.Add(endDiagram);
		return list;
	}

	public WireJoint PreviewEndWiring(WiringContext wiringContext, WireRouteHint userHint, DiagramPoint p)
	{
		return wiringContext.PreviewEndOnDiagram(userHint, p);
	}

	public WiringResult EndWiring(WiringContext context, WireRouteHint userHint, DiagramPoint p)
	{
		return context.EndOnDiagram(userHint, p.TransformTo(this));
	}

	public WiringResult EndWiring(WiringContext context, WireRouteHint userHint)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		DiagramPoint p = new DiagramPoint(this, new Point(0.0, 0.0));
		return EndWiring(context, userHint, p);
	}

	public virtual MergeResult Merge(MergeScriptResolver resolver, IEnumerable<Element> toMerge)
	{
		Children.AddRange(toMerge);
		MergeResult mergeResult = new MergeResult();
		mergeResult.ElementsAdded = toMerge.ToList();
		return mergeResult;
	}
}
