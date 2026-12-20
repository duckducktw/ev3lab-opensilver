using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("WireJoint, Point = {Point}")]
public class WireJoint : Content, IWiringStart, IWiringEnd, IWireChild, ICompositeWireJoint
{
	private const int JointPrecisionDigits = 5;

	public static readonly double JointDoubleEpsilon = 1.0 / Math.Pow(10.0, 2.0);

	public static readonly string SyntheticPropertyName = "Joints";

	private Point _point;

	private SiblingCollection<WireJoint> _adjacentJoints;

	private ReadOnlyObservableCollection<WireJoint> _readOnlyAdjacentJoints;

	public Wire Wire
	{
		get
		{
			if (Parent != null)
			{
				return (Wire)Parent;
			}
			return null;
		}
	}

	public WireJointPurpose Purpose
	{
		get
		{
			if (Terminal != null)
			{
				if (_adjacentJoints.Count == 1)
				{
					return WireJointPurpose.TerminalEnd;
				}
				if (_adjacentJoints.Count > 1)
				{
					return WireJointPurpose.TerminalBranch;
				}
				return WireJointPurpose.Unknown;
			}
			if (_adjacentJoints.Count > 2)
			{
				return WireJointPurpose.Branch;
			}
			if (_adjacentJoints.Count == 2)
			{
				return WireJointPurpose.Bend;
			}
			if (_adjacentJoints.Count == 1)
			{
				return WireJointPurpose.End;
			}
			return WireJointPurpose.Unknown;
		}
	}

	public bool Dangling
	{
		get
		{
			if (_adjacentJoints.Count == 1)
			{
				return Terminal == null;
			}
			return false;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Collapsable", Justification = "TODO")]
	public bool Collapsable => Terminal == null;

	public bool Terminating => Terminal != null;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "X", Justification = "TODO")]
	public double X
	{
		get
		{
			return _point.X;
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			Point = new Point(value, _point.Y);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Y", Justification = "TODO")]
	public double Y
	{
		get
		{
			return _point.Y;
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			Point = new Point(_point.X, value);
		}
	}

	public Point Point
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _point;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			UpdatePoint(value, updateSegments: true);
		}
	}

	public DiagramPoint DiagramPoint
	{
		get
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			if (Parent == null || !(Parent is Wire))
			{
				throw new InvalidOperationException("The joint must be a child of a wire");
			}
			if (Wire.Parent == null || !(Wire.Parent is Diagram))
			{
				throw new InvalidOperationException("The joint's wire must be a child of a diagram");
			}
			return new DiagramPoint(Wire.Diagram, _point);
		}
	}

	public WireTerminal Terminal
	{
		get
		{
			if (Parent is Wire)
			{
				for (int i = 0; i < Wire.WireTerminals.Count; i++)
				{
					if (Wire.WireTerminals[i].Joint == this)
					{
						return Wire.WireTerminals[i];
					}
				}
			}
			return null;
		}
	}

	public ReadOnlyObservableCollection<WireJoint> AdjacentJoints
	{
		get
		{
			if (_readOnlyAdjacentJoints == null)
			{
				_readOnlyAdjacentJoints = new ReadOnlyObservableCollection<WireJoint>(_adjacentJoints);
			}
			return _readOnlyAdjacentJoints;
		}
	}

	public virtual IWiringBehavior WiringBehavior
	{
		get
		{
			if (Wire != null)
			{
				return Wire.GetWiringBehavior();
			}
			return null;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "WireJoint", Justification = "TODO")]
	public IEnumerable<ICompositeWireJoint> AdjacentCompositeJoints
	{
		get
		{
			if (Parent == null || !(Parent is Wire))
			{
				throw new InvalidOperationException("WireJoint must be a child of a Wire");
			}
			IEnumerable<WireJoint> jointsEndingOnTunnels = from t in Wire.WireTerminals
				where t.Connected && t.ConnectedWireableTerminal.Wireable is Tunnel
				select t.Joint;
			if (!jointsEndingOnTunnels.Any())
			{
				yield break;
			}
			if (jointsEndingOnTunnels.Contains(this))
			{
				yield return Terminal.ConnectedWireableTerminal.Wireable as ICompositeWireJoint;
			}
			foreach (WireJoint adjacentJoint in AdjacentJoints)
			{
				yield return adjacentJoint;
			}
		}
	}

	public Wire ElementalWire => Wire;

	public bool IsCompositeBranch => _adjacentJoints.Count > 2;

	public bool IsCompositeDangling => _adjacentJoints.Count == 1;

	public bool CanTrimCompositeWireJoint
	{
		get
		{
			if (Terminating && Terminal.ConnectedWireableTerminal is NodeTerminal)
			{
				return false;
			}
			return true;
		}
	}

	public WireJoint()
		: this(new Point(0.0, 0.0))
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public WireJoint(Point p)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		CanHaveChildren = false;
		_adjacentJoints = new SiblingCollection<WireJoint>(this);
		_point = p;
	}

	internal void UpdatePoint(Point value, bool updateSegments)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (_point != value)
		{
			Point point = _point;
			_point.X = Math.Round(value.X, 5);
			_point.Y = Math.Round(value.Y, 5);
			TransactionRecruiter.EnlistPropertyItem(this, "Point", point, _point, (Point v, TransactionItemCallbackReason _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				_point = v;
			}, TransactionHints.Visual);
			if (updateSegments)
			{
				Wire.UpdateSegmentsPoints(this);
			}
			TransactionRecruiter.EnlistPropertyChanged(Wire, "Joints");
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<AdjacentOrderedPair<WireJoint>> WalkJoints()
	{
		if (Parent == null || !(Parent is Wire))
		{
			throw new InvalidOperationException("Cannot walk from a joint not on a wire");
		}
		return Wire.WalkJoints(this);
	}

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<AdjacentOrderedPair<WireJoint>> WalkJoints(WireJoint skipJoint)
	{
		if (Parent == null || !(Parent is Wire))
		{
			throw new InvalidOperationException("Cannot walk from a joint not on a wire");
		}
		return Wire.WalkJoints(this, skipJoint);
	}

	public bool IsAdjacent(WireJoint sibling)
	{
		if (Parent == sibling.Parent && _adjacentJoints.Contains(sibling))
		{
			return sibling._adjacentJoints.Contains(this);
		}
		return false;
	}

	public bool AreAdjacent(IEnumerable<WireJoint> siblings)
	{
		return siblings.All((WireJoint s) => Parent == s.Parent && _adjacentJoints.Contains(s) && s._adjacentJoints.Contains(this));
	}

	protected override void OnDeleting()
	{
		Disconnect();
		base.OnDeleting();
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "nonAdjacent", Justification = "TODO")]
	public void Connect(WireJoint nonAdjacentJoint)
	{
		if (nonAdjacentJoint == null)
		{
			throw new ArgumentNullException("nonAdjacentJoint");
		}
		if (!(Parent is Wire))
		{
			throw new InvalidOperationException("Cannot connect siblings joints without a parent");
		}
		if (Parent != nonAdjacentJoint.Parent)
		{
			throw new ArgumentException("Sibling joints must have the same parent", "nonAdjacentJoint");
		}
		if (IsAdjacent(nonAdjacentJoint))
		{
			throw new ArgumentException("Joints must no be siblings", "nonAdjacentJoint");
		}
		_adjacentJoints.Add(nonAdjacentJoint);
		nonAdjacentJoint._adjacentJoints.Add(this);
		Wire.AddSegment(this, nonAdjacentJoint);
	}

	public void Disconnect(WireJoint adjacentJoint)
	{
		if (adjacentJoint == null)
		{
			throw new ArgumentNullException("adjacentJoint");
		}
		if (!(Parent is Wire))
		{
			throw new InvalidOperationException("Cannot connect siblings joints without a parent");
		}
		if (Parent != adjacentJoint.Parent)
		{
			throw new ArgumentException("Joints must have the same parent", "adjacentJoint");
		}
		if (!IsAdjacent(adjacentJoint))
		{
			throw new ArgumentException("Joints must be siblings", "adjacentJoint");
		}
		WireSegment segment = GetSegment(adjacentJoint);
		_adjacentJoints.Remove(adjacentJoint);
		adjacentJoint._adjacentJoints.Remove(this);
		Wire.RemoveSegment(segment);
	}

	public void Disconnect()
	{
		List<WireJoint> list = new List<WireJoint>(AdjacentJoints);
		foreach (WireJoint item in list)
		{
			WireSegment segment = GetSegment(item);
			_adjacentJoints.Remove(item);
			item._adjacentJoints.Remove(this);
			Wire.RemoveSegment(segment);
		}
	}

	public void Split(WireJoint joint1, WireJoint joint2)
	{
		if (joint1 == null)
		{
			throw new ArgumentNullException("joint1");
		}
		if (joint2 == null)
		{
			throw new ArgumentNullException("joint2");
		}
		if (!(Parent is Wire))
		{
			throw new InvalidOperationException("Cannot connect siblings joints without a parent");
		}
		if (Parent != joint1.Parent || Parent != joint2.Parent)
		{
			throw new ArgumentException("Joints must have the same parent", "joint1");
		}
		if (!joint1.IsAdjacent(joint2))
		{
			throw new ArgumentException("joint1 and joint2 must be adjacent", "joint1");
		}
		WireSegment segment = joint1.GetSegment(joint2);
		joint1._adjacentJoints.Remove(joint2);
		joint2._adjacentJoints.Remove(joint1);
		_adjacentJoints.Add(joint1);
		joint1._adjacentJoints.Add(this);
		_adjacentJoints.Add(joint2);
		joint2._adjacentJoints.Add(this);
		segment.ReplaceJoint(joint2, this);
		Wire.AddSegment(this, joint2);
	}

	public void Replace(WireJoint oldJoint)
	{
		if (oldJoint == null)
		{
			throw new ArgumentNullException("oldJoint");
		}
		if (!(Parent is Wire))
		{
			throw new InvalidOperationException("Cannot connect siblings joints without a parent");
		}
		if (Parent != oldJoint.Parent)
		{
			throw new ArgumentException("Joints must have the same parent", "oldJoint");
		}
		if (IsAdjacent(oldJoint))
		{
			throw new ArgumentException("Cannot replace a sibling joint", "oldJoint");
		}
		List<WireJoint> list = new List<WireJoint>(oldJoint.AdjacentJoints);
		List<WireSegment> list2 = new List<WireSegment>();
		foreach (WireJoint item in list)
		{
			WireSegment segment = oldJoint.GetSegment(item);
			list2.Add(segment);
		}
		foreach (WireJoint item2 in list)
		{
			item2._adjacentJoints.Remove(oldJoint);
			oldJoint._adjacentJoints.Remove(item2);
		}
		foreach (WireJoint item3 in list)
		{
			item3._adjacentJoints.Add(this);
			_adjacentJoints.Add(item3);
		}
		foreach (WireSegment item4 in list2)
		{
			item4.ReplaceJoint(oldJoint, this);
		}
	}

	public void Collapse(WireJoint adjacentJoint)
	{
		if (adjacentJoint == null)
		{
			throw new ArgumentNullException("adjacentJoint");
		}
		if (!(Parent is Wire))
		{
			throw new InvalidOperationException("Cannot connect siblings joints without a parent");
		}
		if (Parent != adjacentJoint.Parent)
		{
			throw new ArgumentException("Joints must have the same parent", "adjacentJoint");
		}
		if (!IsAdjacent(adjacentJoint))
		{
			throw new ArgumentException("Joints must be adjacent", "adjacentJoint");
		}
		List<WireJoint> list = new List<WireJoint>(adjacentJoint.AdjacentJoints);
		WireSegment segment = GetSegment(adjacentJoint);
		List<WireSegment> list2 = new List<WireSegment>();
		foreach (WireJoint item in list)
		{
			if (item != this)
			{
				list2.Add(adjacentJoint.GetSegment(item));
			}
		}
		foreach (WireJoint item2 in list)
		{
			item2._adjacentJoints.Remove(adjacentJoint);
			adjacentJoint._adjacentJoints.Remove(item2);
		}
		foreach (WireJoint item3 in list)
		{
			if (item3 != this)
			{
				_adjacentJoints.Add(item3);
				item3._adjacentJoints.Add(this);
			}
		}
		foreach (WireSegment item4 in list2)
		{
			item4.ReplaceJoint(adjacentJoint, this);
		}
		Wire.RemoveSegment(segment);
	}

	public void Join(WireJoint adjacentSibling1, WireJoint adjacentSibling2)
	{
		if (adjacentSibling1 == null)
		{
			throw new ArgumentNullException("adjacentSibling1");
		}
		if (adjacentSibling2 == null)
		{
			throw new ArgumentNullException("adjacentSibling2");
		}
		if (!(Parent is Wire))
		{
			throw new InvalidOperationException("Cannot connect siblings joints without a parent");
		}
		if (_adjacentJoints.Count != 2)
		{
			throw new InvalidOperationException("Cannot join two siblings joints if we have more don't have two siblings");
		}
		if (Parent != adjacentSibling1.Parent || Parent != adjacentSibling2.Parent)
		{
			throw new ArgumentException("Joints must have the same parent", "adjacentSibling1");
		}
		if (!IsAdjacent(adjacentSibling1))
		{
			throw new ArgumentException("Joints must be adjacent", "adjacentSibling1");
		}
		if (!IsAdjacent(adjacentSibling2))
		{
			throw new ArgumentException("Joints must be adjacent", "adjacentSibling2");
		}
		if (adjacentSibling1.IsAdjacent(adjacentSibling2))
		{
			throw new ArgumentException("Siblings are not adjacent", "adjacentSibling1");
		}
		WireSegment segment = GetSegment(adjacentSibling1);
		WireSegment segment2 = GetSegment(adjacentSibling2);
		adjacentSibling1._adjacentJoints.Remove(this);
		_adjacentJoints.Remove(adjacentSibling1);
		adjacentSibling2._adjacentJoints.Remove(this);
		_adjacentJoints.Remove(adjacentSibling2);
		adjacentSibling1._adjacentJoints.Add(adjacentSibling2);
		adjacentSibling2._adjacentJoints.Add(adjacentSibling1);
		segment.ReplaceJoint(this, adjacentSibling2);
		Wire.RemoveSegment(segment2);
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "nonAdjacent", Justification = "TODO")]
	public void Redirect(WireJoint adjacentJoint, WireJoint nonAdjacentJoint)
	{
		if (adjacentJoint == null)
		{
			throw new ArgumentNullException("adjacentJoint");
		}
		if (nonAdjacentJoint == null)
		{
			throw new ArgumentNullException("nonAdjacentJoint");
		}
		if (!IsAdjacent(adjacentJoint))
		{
			throw new ArgumentException("Must be adjacent", "adjacentJoint");
		}
		if (IsAdjacent(nonAdjacentJoint))
		{
			throw new ArgumentException("Must not be adjacent", "nonAdjacentJoint");
		}
		if (adjacentJoint != nonAdjacentJoint)
		{
			WireSegment segment = GetSegment(adjacentJoint);
			_adjacentJoints.Remove(adjacentJoint);
			adjacentJoint._adjacentJoints.Remove(this);
			_adjacentJoints.Add(nonAdjacentJoint);
			nonAdjacentJoint._adjacentJoints.Add(this);
			segment.ReplaceJoint(adjacentJoint, nonAdjacentJoint);
		}
	}

	public double GetDistance(WireJoint joint)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return GetDistance(joint.Point);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public double GetDistance(Point p)
	{
		return Math.Sqrt(Math.Pow(_point.X - p.X, 2.0) + Math.Pow(_point.Y - p.Y, 2.0));
	}

	public bool Hit(Point point, bool useEpsilon)
	{
		return Hit(point.X, point.Y, useEpsilon);
	}

	public bool Hit(double left, double top, bool useEpsilon)
	{
		if (useEpsilon)
		{
			if (JointEqual(left, X))
			{
				return JointEqual(top, Y);
			}
			return false;
		}
		if (left == X)
		{
			return top == Y;
		}
		return false;
	}

	public bool HasSamePoint(WireJoint otherJoint)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		double x = _point.X;
		Point point = otherJoint.Point;
		if (JointEqual(x, point.X))
		{
			double y = _point.Y;
			Point point2 = otherJoint.Point;
			return JointEqual(y, point2.Y);
		}
		return false;
	}

	public static int CompareJointsByX(WireJoint joint1, WireJoint joint2)
	{
		if (JointEqual(joint1.X, joint2.X))
		{
			return 0;
		}
		if (joint1.X < joint2.X)
		{
			return -1;
		}
		return 1;
	}

	public static int CompareJointsByY(WireJoint joint1, WireJoint joint2)
	{
		if (JointEqual(joint1.Y, joint2.Y))
		{
			return 0;
		}
		if (joint1.Y < joint2.Y)
		{
			return -1;
		}
		return 1;
	}

	public static bool JointEqual(double value1, double value2)
	{
		double num = Math.Abs(value1 - value2);
		if (num <= JointDoubleEpsilon)
		{
			return true;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public static bool ArePointsEqual(Point p1, Point p2)
	{
		if (JointEqual(p1.X, p2.X))
		{
			return JointEqual(p1.Y, p2.Y);
		}
		return false;
	}

	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Parent == null || Parent is Wire, "invalid parent");
		context.Assert(Children.Count == 0, "invalid children, no children allowed");
		if (Parent != null)
		{
			foreach (WireJoint adjacentJoint in _adjacentJoints)
			{
				context.Assert(adjacentJoint._adjacentJoints.Contains(this), "invalid joints; joints not properly connected");
			}
		}
		return base.CheckModel(context);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "WireJoint", Justification = "TODO")]
	public WireSegment GetSegment(WireJoint adjacentJoint)
	{
		if (adjacentJoint == null)
		{
			throw new ArgumentNullException("adjacentJoint");
		}
		if (!IsAdjacent(adjacentJoint))
		{
			throw new ArgumentException("Joint must be adjacent", "adjacentJoint");
		}
		if (Parent == null || !(Parent is Wire))
		{
			throw new InvalidOperationException("WireJoint must be a child of a Wire");
		}
		return Wire.GetSegment(this, adjacentJoint);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "WireJoint", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public IEnumerable<WireSegment> GetSegments()
	{
		if (Parent == null || !(Parent is Wire))
		{
			throw new InvalidOperationException("WireJoint must be a child of a Wire");
		}
		foreach (WireJoint j in _adjacentJoints)
		{
			yield return Wire.GetSegment(this, j);
		}
	}

	public WiringContext StartWiring(WiringScope scope, WireDanglingEndHandling danglingEndHandling)
	{
		if (Parent == null || !(Parent is Wire))
		{
			throw new InvalidOperationException("Segment must be a child of a Wire");
		}
		if (Wire.Model == null || Wire.GetWiringBehavior() == null)
		{
			throw new InvalidOperationException("Wire must be an ancestor of a model with a wiring behavior");
		}
		WiringContext wiringContext = new WiringContext(Wire.GetWiringBehavior(), scope, danglingEndHandling);
		wiringContext.StartFromJoint(this);
		return wiringContext;
	}

	public WiringContext StartWiring(WiringScope scope, WireDanglingEndHandling danglingEndHandling, DiagramPoint p)
	{
		return StartWiring(scope, danglingEndHandling);
	}

	public WireJoint PreviewEndWiring(WiringContext wiringContext, WireRouteHint userHint, DiagramPoint p)
	{
		return wiringContext.PreviewEndOnJoint(userHint, this);
	}

	public WiringResult EndWiring(WiringContext context, WireRouteHint userHint, DiagramPoint p)
	{
		return EndWiring(context, userHint);
	}

	public WiringResult EndWiring(WiringContext context, WireRouteHint userHint)
	{
		return context.EndOnJoint(userHint, this);
	}

	public DiagramPoint GetNearestBranchPoint(DiagramPoint p)
	{
		return DiagramPoint;
	}

	public override void OnPropertyChanged(string propertyName)
	{
		base.OnPropertyChanged(propertyName);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitWireJoint(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	public IWiringStart GetWiringStart(Diagram diagram)
	{
		if (Wire != null && Wire.Diagram == diagram)
		{
			return this;
		}
		return null;
	}

	public void TrimCompositeWireJoint()
	{
		if (Terminating)
		{
			Terminal.Delete();
		}
		Delete();
	}
}
