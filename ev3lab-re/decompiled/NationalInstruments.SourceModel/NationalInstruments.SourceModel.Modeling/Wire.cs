using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("Wire, Id = {Identifier}")]
public class Wire : Connectable, IDiagramChild, IDiagramDescendant
{
	private TypeFilteredCollection<WireJoint, Element> _joints;

	private TypeFilteredCollection<WireSegment, Element> _segments;

	private TypeFilteredCollection<WireTerminal, Element> _wireTerminals;

	public IDataType DataType
	{
		get
		{
			IEnumerable<WireableTerminal> source = from t in WireTerminals
				where t.Connected && t.ConnectedWireableTerminal.DataType != null
				select t.ConnectedWireableTerminal;
			WireableTerminal wireableTerminal = source.FirstOrDefault((WireableTerminal t) => t.Direction == Direction.Output);
			if (wireableTerminal != null)
			{
				return wireableTerminal.DataType;
			}
			return source.Select((WireableTerminal t) => t.DataType).FirstOrDefault();
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireables", Justification = "TODO")]
	public IEnumerable<Wireable> ConnectedWireables
	{
		get
		{
			List<Wireable> returnedWireables = new List<Wireable>();
			foreach (WireTerminal terminal in WireTerminals)
			{
				if (terminal.Connected)
				{
					Wireable wireable = terminal.ConnectedWireableTerminal.Wireable;
					if (!returnedWireables.Contains(wireable))
					{
						returnedWireables.Add(wireable);
						yield return wireable;
					}
				}
			}
		}
	}

	public IList<WireTerminal> WireTerminals
	{
		get
		{
			if (_wireTerminals == null)
			{
				_wireTerminals = new TypeFilteredCollection<WireTerminal, Element>(Children);
			}
			return _wireTerminals;
		}
	}

	public IList<WireJoint> Joints => _joints;

	public IList<WireSegment> Segments
	{
		get
		{
			if (_segments == null)
			{
				_segments = new TypeFilteredCollection<WireSegment, Element>(Children, readOnly: true);
			}
			return _segments;
		}
	}

	public WireConnectivity Connectivity
	{
		get
		{
			bool flag = Joints.Any((WireJoint j) => j.Dangling);
			if (!flag)
			{
				return WireConnectivity.Fully;
			}
			if (Terminals.Count >= 2 && flag)
			{
				return WireConnectivity.Partial;
			}
			return WireConnectivity.None;
		}
	}

	public WireJoint StartJoint => GetStartJoint(Joints);

	public WireTerminal SourceTerminal => InputTerminals.FirstOrDefault() as WireTerminal;

	public string IdentifierFormat => "w{0}";

	public Diagram AncestorDiagram => GetFirstAncestorOfType<Diagram>();

	public Diagram Diagram
	{
		get
		{
			if (Parent != null)
			{
				return (Diagram)Parent;
			}
			return null;
		}
	}

	public Rect Bounds
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Wire()
	{
		_joints = new TypeFilteredCollection<WireJoint, Element>(Children);
		_joints.CollectionChanged += JointsCollectionChanged;
	}

	private static WireJoint GetStartJoint(IEnumerable<WireJoint> joints)
	{
		if (joints.Count() == 0)
		{
			return null;
		}
		if (joints.Count() == 1)
		{
			return joints.First();
		}
		IEnumerable<WireJoint> source = from j in joints
			let reducedSiblings = j.AdjacentJoints.Where((WireJoint s) => joints.Contains(s))
			where reducedSiblings.Count() == 1 || j.Terminal != null
			select j;
		IEnumerable<WireJoint> source2 = source.Where((WireJoint j) => j.Terminal != null);
		IEnumerable<WireJoint> source3 = source2.Where((WireJoint j) => j.Terminal.Direction == Direction.Input);
		if (source3.Any())
		{
			return source3.First();
		}
		IEnumerable<WireJoint> source4 = source2.Where((WireJoint j) => j.Terminal.Direction == Direction.Output);
		if (source4.Any())
		{
			return source4.First();
		}
		if (source2.Any())
		{
			return source2.First();
		}
		if (source.Any())
		{
			return source.First();
		}
		return null;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override Terminal CreateTerminal(string name)
	{
		return new WireTerminal();
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitWire(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	public WireTerminal GetWireTerminal(string identifier)
	{
		try
		{
			return WireTerminals.First((WireTerminal t) => t.Identifier.Equals(identifier));
		}
		catch (InvalidOperationException innerException)
		{
			throw new ArgumentException("terminal does not exist", innerException);
		}
	}

	public bool TryGetWireTerminal(string identifier, out WireTerminal terminal)
	{
		terminal = WireTerminals.FirstOrDefault((WireTerminal t) => t.Identifier.Equals(identifier));
		if (terminal == null)
		{
			return false;
		}
		return true;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public WireJoint MakeJoint(Point p)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		WireJoint wireJoint = new WireJoint(p);
		Joints.Add(wireJoint);
		return wireJoint;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public WireJoint MakeJoint(Point p, WireJoint existingJoint)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (existingJoint != null && !Joints.Contains(existingJoint))
		{
			throw new ArgumentException("existingJoint does not exist in wire");
		}
		WireJoint wireJoint = MakeJoint(p);
		wireJoint.Connect(existingJoint);
		return wireJoint;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public WireJoint MakeJoint(Point p, WireJoint joint1, WireJoint joint2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		WireJoint wireJoint = MakeJoint(p);
		wireJoint.Split(joint1, joint2);
		return wireJoint;
	}

	public WireSegment GetSegment(WireJoint joint1, WireJoint joint2)
	{
		if (joint1 == null)
		{
			throw new ArgumentNullException("joint1");
		}
		if (joint2 == null)
		{
			throw new ArgumentNullException("joint2");
		}
		if (joint1.Parent != this || joint2.Parent != this)
		{
			throw new ArgumentException("Both joint1 and joint2 must be in the wire's joint collection", "joint1");
		}
		return Segments.First((WireSegment s) => s.HasSameJoints(joint1, joint2));
	}

	public bool TryGetSegment(WireJoint joint1, WireJoint joint2, out WireSegment segment)
	{
		if (joint1 == null)
		{
			throw new ArgumentNullException("joint1");
		}
		if (joint2 == null)
		{
			throw new ArgumentNullException("joint2");
		}
		if (joint1.Parent != this || joint2.Parent != this)
		{
			throw new ArgumentException("Both joint1 and joint2 must be in the wire's joint collection", "joint1");
		}
		segment = Segments.FirstOrDefault((WireSegment s) => s.HasSameJoints(joint1, joint2));
		return segment != null;
	}

	public IList<Wire> DeleteBranchWithSegment(WireSegment segment)
	{
		return DeleteSegments(GetBranchWithSegment(segment), segment.Wire.GetWiringBehavior());
	}

	public IList<WireSegment> GetBranchWithSegment(WireSegment segment)
	{
		if (!Segments.Contains(segment))
		{
			throw new ArgumentException("Segment is not in this wire's list of segments", "segment");
		}
		List<WireSegment> list = new List<WireSegment>();
		WireJoint wireJoint = segment.SecondJoint;
		WireJoint prevJoint = null;
		WireSegment item = segment;
		while (wireJoint.Purpose == WireJointPurpose.Bend)
		{
			list.Add(item);
			WireJoint wireJoint2 = wireJoint.AdjacentJoints.Where((WireJoint j) => j != prevJoint && j != segment.FirstJoint).FirstOrDefault();
			item = GetSegment(wireJoint, wireJoint2);
			prevJoint = wireJoint;
			wireJoint = wireJoint2;
		}
		list.Add(item);
		wireJoint = segment.FirstJoint;
		prevJoint = null;
		while (wireJoint.Purpose == WireJointPurpose.Bend)
		{
			WireJoint wireJoint3 = wireJoint.AdjacentJoints.Where((WireJoint j) => j != prevJoint && j != segment.SecondJoint).FirstOrDefault();
			WireSegment segment2 = GetSegment(wireJoint, wireJoint3);
			list.Add(segment2);
			prevJoint = wireJoint;
			wireJoint = wireJoint3;
		}
		return list;
	}

	public IList<Wire> DeleteSegments(IList<WireSegment> segments, IWiringBehavior wiringBehavior)
	{
		if (Parent == null || !(Parent is Diagram))
		{
			throw new InvalidOperationException("Cannot delete segments from a wire not on a diagram");
		}
		if (segments.Any((WireSegment s) => s.Parent != this))
		{
			throw new ArgumentException("One or more of the segments doesn't belong to this wire", "segments");
		}
		if (Enumerable.Count(segments) == Segments.Count)
		{
			Delete();
			return new List<Wire>();
		}
		foreach (WireSegment segment in segments)
		{
			segment.FirstJoint.Disconnect(segment.SecondJoint);
		}
		List<WireJoint> list = new List<WireJoint>(Joints);
		Dictionary<Wire, List<Mapping<WireJoint>>> dictionary = new Dictionary<Wire, List<Mapping<WireJoint>>>();
		while (list.Count > 0)
		{
			WireJoint wireJoint = list[0];
			list.RemoveAt(0);
			IEnumerable<AdjacentOrderedPair<WireJoint>> enumerable = wireJoint.WalkJoints();
			if (enumerable.Count() <= 1)
			{
				continue;
			}
			Wire wire = wiringBehavior.CreateWire();
			List<Mapping<WireJoint>> value = wire.CopyJoints(enumerable);
			dictionary.Add(wire, value);
			foreach (AdjacentOrderedPair<WireJoint> item in enumerable)
			{
				list.Remove(item.Current);
			}
		}
		foreach (KeyValuePair<Wire, List<Mapping<WireJoint>>> item2 in dictionary)
		{
			Diagram.Wires.Add(item2.Key);
		}
		foreach (KeyValuePair<Wire, List<Mapping<WireJoint>>> item3 in dictionary)
		{
			foreach (Mapping<WireJoint> item4 in item3.Value)
			{
				if (item4.From.Terminal != null)
				{
					item4.To.Terminal.ConnectedTerminal = item4.From.Terminal.ConnectedTerminal;
				}
			}
		}
		foreach (Wire key in dictionary.Keys)
		{
			wiringBehavior.SimplifyWire(key, null, WireOverlapHandling.Collapse, WireDanglingEndHandling.None);
		}
		Delete();
		return dictionary.Keys.ToList();
	}

	private static bool NotAllBranchesVisited(WireJoint branchJoint, List<AdjacentOrderedPair<WireJoint>> visitedJoints)
	{
		foreach (WireJoint joint in branchJoint.AdjacentJoints)
		{
			Func<AdjacentOrderedPair<WireJoint>, bool> predicate = (AdjacentOrderedPair<WireJoint> p) => p.Current == joint;
			if (!visitedJoints.Any(predicate))
			{
				return true;
			}
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<AdjacentOrderedPair<WireJoint>> WalkJoints()
	{
		return WalkJoints(StartJoint, null, Joints);
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<AdjacentOrderedPair<WireJoint>> WalkJoints(WireJoint startJoint)
	{
		return WalkJoints(startJoint, null, Joints);
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<AdjacentOrderedPair<WireJoint>> WalkJoints(WireJoint startJoint, WireJoint skipJoint)
	{
		return WalkJoints(startJoint, skipJoint, Joints);
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public static IEnumerable<AdjacentOrderedPair<WireJoint>> WalkJoints(IEnumerable<WireJoint> joints)
	{
		return WalkJoints(GetStartJoint(joints), null, joints);
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public static IEnumerable<AdjacentOrderedPair<WireJoint>> WalkJoints(WireJoint startJoint, WireJoint skipJoint, IEnumerable<WireJoint> siblingJoints)
	{
		if (startJoint == null)
		{
			yield break;
		}
		if (skipJoint != null && !skipJoint.IsAdjacent(startJoint))
		{
			throw new ArgumentException("skipJoint must be adjacent to start joint", "skipJoint");
		}
		WireJoint previousJoint = null;
		List<AdjacentOrderedPair<WireJoint>> walkedJoints = new List<AdjacentOrderedPair<WireJoint>>();
		Stack<WireJoint> pendingJoints = new Stack<WireJoint>();
		pendingJoints.Push(startJoint);
		bool isBranchStart = false;
		bool checkForCycles = false;
		while (pendingJoints.Count > 0)
		{
			WireJoint currentJoint = pendingJoints.Pop();
			bool singleAdjacent = GetPossibleAdjacentJoints(currentJoint, siblingJoints).Count() == 1;
			AdjacentOrderedPair<WireJoint> pair = new AdjacentOrderedPair<WireJoint>(isCycle: checkForCycles && walkedJoints.Any((AdjacentOrderedPair<WireJoint> w) => w.Current == currentJoint), didBranch: previousJoint != null && GetPossibleAdjacentJoints(previousJoint, siblingJoints).Count() >= 3, current: currentJoint, previous: previousJoint, isBranch: isBranchStart, singleAdjacent: singleAdjacent);
			yield return pair;
			walkedJoints.Add(pair);
			isBranchStart = false;
			if (singleAdjacent && pendingJoints.Count > 0)
			{
				WireJoint previousJoint2 = GetPreviousJoint(currentJoint, walkedJoints);
				while (previousJoint2 != null)
				{
					if (previousJoint2 == startJoint || (GetPossibleAdjacentJoints(previousJoint2, siblingJoints).Count() > 2 && NotAllBranchesVisited(previousJoint2, walkedJoints)))
					{
						isBranchStart = true;
						break;
					}
					previousJoint2 = GetPreviousJoint(previousJoint2, walkedJoints);
					previousJoint = previousJoint2;
				}
				continue;
			}
			List<WireJoint> list = GetPossibleAdjacentJoints(currentJoint, siblingJoints).ToList();
			checkForCycles = checkForCycles || list.Count > 2;
			foreach (WireJoint nextJoint in list)
			{
				if (nextJoint != previousJoint && (skipJoint == null || skipJoint != nextJoint) && !walkedJoints.Any((AdjacentOrderedPair<WireJoint> w) => w.Current == nextJoint))
				{
					pendingJoints.Push(nextJoint);
				}
			}
			previousJoint = currentJoint;
		}
	}

	private static WireJoint GetPreviousJoint(WireJoint currentJoint, List<AdjacentOrderedPair<WireJoint>> walkedJoints)
	{
		return walkedJoints.First((AdjacentOrderedPair<WireJoint> p) => p.Current == currentJoint).Previous;
	}

	private static IEnumerable<WireJoint> GetPossibleAdjacentJoints(WireJoint joint, IEnumerable<WireJoint> joints)
	{
		return joint.AdjacentJoints.Where((WireJoint s) => joints.Contains(s));
	}

	internal List<WireSegment> GetAdjacentSegments(WireSegment segment)
	{
		if (segment == null)
		{
			throw new ArgumentNullException("segment");
		}
		if (segment.Parent != this)
		{
			throw new ArgumentException("The segment doesn't exist in this wire", "segment");
		}
		List<WireSegment> list = new List<WireSegment>();
		foreach (WireJoint adjacentJoint in segment.FirstJoint.AdjacentJoints)
		{
			if (adjacentJoint != segment.SecondJoint)
			{
				list.Add(GetSegment(segment.FirstJoint, adjacentJoint));
			}
		}
		foreach (WireJoint adjacentJoint2 in segment.SecondJoint.AdjacentJoints)
		{
			if (adjacentJoint2 != segment.FirstJoint)
			{
				list.Add(GetSegment(segment.SecondJoint, adjacentJoint2));
			}
		}
		return list;
	}

	public virtual void CopyPropertiesFrom(Wire fromWire)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public virtual IWiringBehavior GetWiringBehavior()
	{
		if (Terminals.Any())
		{
			WireableTerminal wireableTerminal = (from t in Terminals
				where t.ConnectedTerminal != null
				select t.ConnectedTerminal as WireableTerminal).FirstOrDefault();
			if (wireableTerminal != null)
			{
				return wireableTerminal.WiringBehavior;
			}
		}
		if (Model != null)
		{
			return Model.DefaultWiringBehavior;
		}
		return null;
	}

	internal static Wire CreateWireFromSegments(List<WireSegment> wireSegments, out Dictionary<WireJoint, WireJoint> jointMapping)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Wire wire = wireSegments.First().WiringBehavior.CreateWire();
		jointMapping = new Dictionary<WireJoint, WireJoint>();
		foreach (WireSegment wireSegment in wireSegments)
		{
			if (!Enumerable.Contains(jointMapping.Keys, wireSegment.SecondJoint))
			{
				jointMapping[wireSegment.SecondJoint] = wire.MakeJoint(wireSegment.SecondJoint.Point);
			}
			if (!Enumerable.Contains(jointMapping.Keys, wireSegment.FirstJoint))
			{
				jointMapping[wireSegment.FirstJoint] = wire.MakeJoint(wireSegment.FirstJoint.Point);
			}
		}
		Stack<WireJoint> stack = new Stack<WireJoint>();
		stack.Push(GetStartJoint(jointMapping.Keys));
		List<WireJoint> list = new List<WireJoint>();
		while (stack.Count > 0)
		{
			WireJoint wireJoint = stack.Pop();
			WireJoint wireJoint2 = jointMapping[wireJoint];
			foreach (WireJoint adjacentJoint in wireJoint.AdjacentJoints)
			{
				if (Enumerable.Contains(jointMapping.Keys, adjacentJoint) && !list.Contains(adjacentJoint))
				{
					stack.Push(adjacentJoint);
					wireJoint2.Connect(jointMapping[adjacentJoint]);
				}
			}
			list.Add(wireJoint);
		}
		return wire;
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "WireSegment", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "WireJoint", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "WireTerminal", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Parent == null || Parent is Diagram || Parent is MergeScript, "invalid parent");
		foreach (Element child in Children)
		{
			context.Assert(child is WireTerminal || child is WireJoint || child is WireSegment, "invalid child; must be WireTerminal, WireJoint, or WireSegment");
		}
		if (Parent != null)
		{
			context.Assert(Joints.Count == 1 || Joints.Count == (from joint in Joints
				from sibling in joint.AdjacentJoints
				select sibling).Distinct().Count(), "Not all joints are connected");
			context.Assert((Segments.Count == 0 && (Joints.Count == 0 || Joints.Count == 1)) || Segments.Count == Joints.Count - 1, "invalid wire segments; wire segment count doesn't match joint count");
			foreach (WireSegment segment in Segments)
			{
				context.Assert(segment.FirstJoint.AdjacentJoints.Contains(segment.SecondJoint) && segment.SecondJoint.AdjacentJoints.Contains(segment.FirstJoint), "invalid segments; joints are not adjacent");
				foreach (WireJoint joint in segment.Joints)
				{
					context.Assert(Joints.Contains(joint), "invalid wire segments; wire segment joint not in wire's joints");
				}
			}
			foreach (WireTerminal wireTerminal in WireTerminals)
			{
				context.Assert(wireTerminal.Joint != null, "invalid wire; terminals on wires must reference a joint");
			}
		}
		return base.CheckModel(context);
	}

	public override bool Validate(ValidationContext context)
	{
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
		throw new NotImplementedException();
	}

	internal void AddSegment(WireJoint wireJoint, WireJoint joint)
	{
		Children.Add(new WireSegment(wireJoint, joint));
	}

	internal void RemoveSegment(WireSegment segment)
	{
		Children.Remove(segment);
	}

	public void RemoveBrokenSegments()
	{
		if (Parent == null)
		{
			return;
		}
		IEnumerable<Terminal> source = Terminals.Where((Terminal terminal) => terminal.Connected && terminal.ConnectedTerminal.Messages.Any((Message message) => message.Severity == MessageSeverity.Error));
		source.ToList().ForEach((Terminal t) =>
		{
			t.Delete();
		});
		if (Connectivity == WireConnectivity.Partial)
		{
			if (Enumerable.Count(Messages, (Message m) => m.Severity == MessageSeverity.Error) > 1)
			{
				Delete();
			}
			else
			{
				GetWiringBehavior().SimplifyWire(this, null, WireOverlapHandling.Collapse, WireDanglingEndHandling.Clip);
			}
		}
		else if (Connectivity == WireConnectivity.None || Messages.Any((Message message) => message.Severity == MessageSeverity.Error))
		{
			Delete();
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Mapping<WireJoint>> CopyJoints(IEnumerable<AdjacentOrderedPair<WireJoint>> joints)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		List<Mapping<WireJoint>> list = new List<Mapping<WireJoint>>();
		foreach (AdjacentOrderedPair<WireJoint> pair in joints)
		{
			WireJoint wireJoint = ((pair.Previous != null) ? MakeJoint(pair.Current.Point, list.First((Mapping<WireJoint> m) => m.From == pair.Previous).To) : MakeJoint(pair.Current.Point));
			list.Add(new Mapping<WireJoint>(pair.Current, wireJoint));
			if (pair.Current.Terminal != null)
			{
				WireTerminal wireTerminal = WireTerminals.AddNew();
				wireTerminal.Joint = wireJoint;
			}
		}
		return list;
	}

	public IEnumerable<WireJoint> GetPathBetweenJoints(WireJoint startJoint, WireJoint endJoint)
	{
		if (startJoint == endJoint)
		{
			yield return startJoint;
			yield break;
		}
		if (startJoint.IsAdjacent(endJoint))
		{
			yield return startJoint;
			yield return endJoint;
			yield break;
		}
		IEnumerable<AdjacentOrderedPair<WireJoint>> pairsBetween = WalkJoints(endJoint);
		if (!pairsBetween.Any())
		{
			yield break;
		}
		AdjacentOrderedPair<WireJoint> lastPair = pairsBetween.FirstOrDefault((AdjacentOrderedPair<WireJoint> p) => p.Current == startJoint);
		if (lastPair == null)
		{
			yield break;
		}
		while (lastPair.Current != endJoint)
		{
			yield return lastPair.Current;
			lastPair = pairsBetween.First((AdjacentOrderedPair<WireJoint> p) => p.Current == lastPair.Previous);
		}
		yield return lastPair.Current;
	}

	public WireJoint GetCommonBranchJoint(IEnumerable<WireJoint> joints)
	{
		if (!joints.Any((WireJoint j) => j.Terminating || j.Dangling))
		{
			throw new ArgumentException("One or more the joints are not terminating", "joints");
		}
		Dictionary<WireJoint, double> dictionary = new Dictionary<WireJoint, double>();
		foreach (WireJoint joint in joints)
		{
			IEnumerable<AdjacentOrderedPair<WireJoint>> enumerable = WalkJoints(joint);
			foreach (AdjacentOrderedPair<WireJoint> item in enumerable)
			{
				if (item.Current.Purpose == WireJointPurpose.Branch || item.Current.Purpose == WireJointPurpose.TerminalBranch)
				{
					int num = GetPathBetweenJoints(joint, item.Current).Count() - 1;
					if (!dictionary.ContainsKey(item.Current))
					{
						dictionary[item.Current] = 0.0;
					}
					dictionary[item.Current] = dictionary[item.Current] + (double)(num * num);
				}
			}
		}
		if (dictionary.Any())
		{
			return dictionary.OrderBy((KeyValuePair<WireJoint, double> w) => w.Value).First().Key;
		}
		return null;
	}

	private IEnumerable<WireSegment> GetSegments(WireJoint wireJoint)
	{
		foreach (WireSegment segment in Segments)
		{
			if (segment.Joints.Contains(wireJoint))
			{
				yield return segment;
			}
		}
	}

	internal void UpdateSegmentsPoints(WireJoint wireJoint)
	{
		IEnumerable<WireSegment> segments = GetSegments(wireJoint);
		foreach (WireSegment item in segments)
		{
			item.UpdateSegmentPoint(wireJoint);
		}
	}

	public void Shape(IEnumerable<IWireShapingElement> changedShapingElements, bool simplifyWire)
	{
		if (Model == null)
		{
			throw new InvalidOperationException("Cannot shape a wire not in a model");
		}
		IWiringBehavior wiringBehavior = GetWiringBehavior();
		if (wiringBehavior == null)
		{
			throw new InvalidOperationException("Cannot shape a wire without a behavior");
		}
		wiringBehavior.ShapeWire(this, changedShapingElements, simplifyWire);
	}

	protected internal void UpdateSegmentsBounds()
	{
		foreach (WireSegment segment in _segments)
		{
			segment.UpdateBoundsFromJoints();
		}
	}

	public void OffsetJoints(double deltaX, double deltaY)
	{
		foreach (WireJoint joint in _joints)
		{
			joint.X += deltaX;
			joint.Y += deltaY;
		}
	}

	private void RecomputeBounds()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		Rect bounds = new Rect(0.0, 0.0, 0.0, 0.0);
		if (Joints.Any())
		{
			double num = double.PositiveInfinity;
			double num2 = double.PositiveInfinity;
			double num3 = double.NegativeInfinity;
			double num4 = double.NegativeInfinity;
			for (int i = 0; i < Joints.Count; i++)
			{
				double val = num;
				Point point = Joints[i].Point;
				num = Math.Min(val, point.X);
				double val2 = num2;
				Point point2 = Joints[i].Point;
				num2 = Math.Min(val2, point2.Y);
				double val3 = num3;
				Point point3 = Joints[i].Point;
				num3 = Math.Max(val3, point3.X);
				double val4 = num4;
				Point point4 = Joints[i].Point;
				num4 = Math.Max(val4, point4.Y);
			}
			bounds.X = num;
			bounds.Y = num2;
			bounds.Width = num3 - num;
			bounds.Height = num4 - num2;
		}
		Bounds = bounds;
	}

	public override void OnPropertyChanged(string propertyName)
	{
		if (propertyName == "Joints")
		{
			RecomputeBounds();
		}
		base.OnPropertyChanged(propertyName);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public void JointsCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		OnPropertyChanged("Joints");
	}
}
