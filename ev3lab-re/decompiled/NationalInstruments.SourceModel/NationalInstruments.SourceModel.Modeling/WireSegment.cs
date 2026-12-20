using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("WireSegment")]
public class WireSegment : Content, IWiringStart, IWiringEnd, IWireChild, IWireShapingElement
{
	private WireJoint _firstJoint;

	private WireJoint _secondJoint;

	private Rect _bounds;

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

	public WireJoint FirstJoint => _firstJoint;

	public WireJoint SecondJoint => _secondJoint;

	public WireJoint LeftJoint
	{
		get
		{
			if (object.Equals(_firstJoint.X, _secondJoint.X))
			{
				throw new InvalidOperationException("Both joints have the same X coordinate");
			}
			if (!(_firstJoint.X < _secondJoint.X))
			{
				return _secondJoint;
			}
			return _firstJoint;
		}
	}

	public WireJoint RightJoint
	{
		get
		{
			if (object.Equals(_firstJoint.X, _secondJoint.X))
			{
				throw new InvalidOperationException("Both joints have the same X coordinate");
			}
			if (!(_firstJoint.X < _secondJoint.X))
			{
				return _firstJoint;
			}
			return _secondJoint;
		}
	}

	public WireJoint TopJoint
	{
		get
		{
			if (object.Equals(_firstJoint.Y, _secondJoint.Y))
			{
				throw new InvalidOperationException("Both joints have the same Y coordinate");
			}
			if (!(_firstJoint.Y < _secondJoint.Y))
			{
				return _secondJoint;
			}
			return _firstJoint;
		}
	}

	public WireJoint BottomJoint
	{
		get
		{
			if (object.Equals(_firstJoint.Y, _secondJoint.Y))
			{
				throw new InvalidOperationException("Both joints have the same X coordinate");
			}
			if (!(_firstJoint.Y < _secondJoint.Y))
			{
				return _firstJoint;
			}
			return _secondJoint;
		}
	}

	public double Length => _firstJoint.GetDistance(_secondJoint);

	public Rect Bounds
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _bounds;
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
			if (_bounds != value)
			{
				Rect bounds = _bounds;
				_bounds = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Bounds", bounds, _bounds, (Rect v, TransactionItemCallbackReason r) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					_bounds = v;
				}, TransactionHints.Visual);
			}
		}
	}

	public double Top
	{
		get
		{
			return Math.Min(_firstJoint.Y, _secondJoint.Y);
		}
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			if (!WireJoint.JointEqual(_bounds.Y, value))
			{
				Rect bounds = _bounds;
				_bounds.Y = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Bounds", bounds, _bounds, (Rect v, TransactionItemCallbackReason r) =>
				{
					_bounds.Y = v.Y;
				}, TransactionHints.Visual);
			}
		}
	}

	public double Left
	{
		get
		{
			return Math.Min(_firstJoint.X, _secondJoint.X);
		}
		set
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			if (!WireJoint.JointEqual(_bounds.X, value))
			{
				Rect bounds = _bounds;
				_bounds.X = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Bounds", bounds, _bounds, (Rect v, TransactionItemCallbackReason r) =>
				{
					_bounds.X = v.X;
				}, TransactionHints.Visual);
			}
		}
	}

	public double Bottom => Top + Height;

	public double Right => Left + Width;

	public double Width => Math.Max(_firstJoint.X, _secondJoint.X) - Math.Min(_firstJoint.X, _secondJoint.X);

	public double Height => Math.Max(_firstJoint.Y, _secondJoint.Y) - Math.Min(_firstJoint.Y, _secondJoint.Y);

	public IEnumerable<WireJoint> Joints
	{
		get
		{
			yield return SecondJoint;
			yield return FirstJoint;
		}
	}

	public SpatialOrientation Orientation
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			return GetOrientation(_firstJoint.Point, _secondJoint.Point);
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

	public WireShapingWirePart EffectedWirePart => WireShapingWirePart.Branch;

	public IEnumerable<WireJoint> EffectedJoints
	{
		get
		{
			yield return _firstJoint;
			yield return _secondJoint;
		}
	}

	public static SpatialOrientation GetOrientation(WireJoint joint1, WireJoint joint2)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetOrientation(joint1.Point, joint2.Point);
	}

	public static SpatialOrientation GetOrientation(Point point1, Point point2)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (WireJoint.ArePointsEqual(point1, point2))
		{
			return SpatialOrientation.None;
		}
		if (WireJoint.JointEqual(point1.X, point2.X))
		{
			return SpatialOrientation.Vertical;
		}
		if (WireJoint.JointEqual(point1.Y, point2.Y))
		{
			return SpatialOrientation.Horizontal;
		}
		return SpatialOrientation.Diagonal;
	}

	public WireSegment()
		: this(null, null)
	{
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	internal WireSegment(WireJoint firstJoint, WireJoint secondJoint)
	{
		CanHaveChildren = false;
		UpdateFirstJoint(firstJoint);
		UpdateSecondJoint(secondJoint);
	}

	public bool HasSameJoints(WireJoint joint1, WireJoint joint2)
	{
		if (_firstJoint != joint1 || _secondJoint != joint2)
		{
			if (_firstJoint == joint2)
			{
				return _secondJoint == joint1;
			}
			return false;
		}
		return true;
	}

	public bool HasSameJoints(WireSegment otherSegment)
	{
		return HasSameJoints(otherSegment.FirstJoint, otherSegment.SecondJoint);
	}

	public bool HasSameJointPoints(WireJoint joint1, WireJoint joint2)
	{
		if (!_firstJoint.HasSamePoint(joint1) || !_secondJoint.HasSamePoint(joint2))
		{
			if (_firstJoint.HasSamePoint(joint2))
			{
				return _secondJoint.HasSamePoint(joint1);
			}
			return false;
		}
		return true;
	}

	public bool HasSameJointPoints(WireSegment otherSegment)
	{
		return HasSameJointPoints(otherSegment.FirstJoint, otherSegment.SecondJoint);
	}

	public bool IsAdjacent(WireSegment otherSegment)
	{
		if (_firstJoint != otherSegment.FirstJoint && _firstJoint != otherSegment.SecondJoint && _secondJoint != otherSegment.FirstJoint)
		{
			return _secondJoint == otherSegment.SecondJoint;
		}
		return true;
	}

	public bool IsEitherJointConnectedToTerminal()
	{
		if (_firstJoint.Terminal == null && _secondJoint.Terminal == null)
		{
			return false;
		}
		return true;
	}

	public WireJoint GetOtherJoint(WireJoint joint)
	{
		if (joint == _firstJoint)
		{
			return _secondJoint;
		}
		if (joint == _secondJoint)
		{
			return _firstJoint;
		}
		throw new ArgumentException("WireJoint passed into wire segment is not one of the segment's two jointsAdded");
	}

	private void UpdateSecondJoint(WireJoint newJoint)
	{
		_secondJoint = newJoint;
		UpdateBoundsFromJoints();
	}

	private void UpdateFirstJoint(WireJoint newJoint)
	{
		_firstJoint = newJoint;
		UpdateBoundsFromJoints();
	}

	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(Parent == null || Parent is Wire, "invalid parent");
		context.Assert(Children.Count == 0, "invalid children, no children allowed");
		if (Parent != null)
		{
			context.Assert(_firstJoint != null);
			context.Assert(_secondJoint != null);
			context.Assert(_firstJoint.IsAdjacent(_secondJoint));
			if (context.State == ValidationState.PostCommit)
			{
				double value = Math.Min(_firstJoint.X, _secondJoint.X);
				double value2 = Math.Min(_firstJoint.Y, _secondJoint.Y);
				double value3 = Math.Max(_firstJoint.X, _secondJoint.X);
				double value4 = Math.Max(_firstJoint.Y, _secondJoint.Y);
				context.Assert(WireJoint.JointEqual(_bounds.Top, value2) && WireJoint.JointEqual(_bounds.Left, value) && WireJoint.JointEqual(_bounds.Right, value3) && WireJoint.JointEqual(_bounds.Bottom, value4), "segment out of sync with joints");
			}
			if (Model != null)
			{
				context.Assert(Wire.GetWiringBehavior().ValidateSegmentPoints(_firstJoint.DiagramPoint, _secondJoint.DiagramPoint), "The segments joint position do not make a valid segment for the wiring behavior");
			}
		}
		return base.CheckModel(context);
	}

	internal void ReplaceJoint(WireJoint existingJoint, WireJoint newJoint)
	{
		if (existingJoint == null)
		{
			throw new ArgumentNullException("existingJoint");
		}
		if (newJoint == null)
		{
			throw new ArgumentNullException("newJoint");
		}
		if (_firstJoint == existingJoint)
		{
			UpdateFirstJoint(newJoint);
			TransactionRecruiter.EnlistPropertyItem(this, "FirstJoint", existingJoint, newJoint, (WireJoint j, TransactionItemCallbackReason _) =>
			{
				_firstJoint = j;
			}, TransactionHints.None);
			return;
		}
		if (_secondJoint == existingJoint)
		{
			UpdateSecondJoint(newJoint);
			TransactionRecruiter.EnlistPropertyItem(this, "SecondJoint", existingJoint, newJoint, (WireJoint j, TransactionItemCallbackReason _) =>
			{
				_secondJoint = j;
			}, TransactionHints.None);
			return;
		}
		throw new ArgumentException("The oldJoint is not the FirstJoint or SecondJoint", "existingJoint");
	}

	protected override void OnDeleting()
	{
		base.OnDeleting();
	}

	public WiringContext StartWiring(WiringScope scope, WireDanglingEndHandling danglingEndHandling)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		DiagramPoint p = new DiagramPoint(Wire.Diagram, default);
		return StartWiring(scope, danglingEndHandling, p);
	}

	public WiringContext StartWiring(WiringScope scope, WireDanglingEndHandling danglingEndHandling, DiagramPoint p)
	{
		if (Parent == null || !(Parent is Wire))
		{
			throw new InvalidOperationException("Segment must be a child of a Wire");
		}
		if (WiringBehavior == null)
		{
			throw new InvalidOperationException("Wire must have a wiring behavior");
		}
		WiringContext wiringContext = new WiringContext(WiringBehavior, scope, danglingEndHandling);
		wiringContext.StartFromSegment(this, p);
		return wiringContext;
	}

	public WireJoint PreviewEndWiring(WiringContext wiringContext, WireRouteHint userHint, DiagramPoint p)
	{
		return wiringContext.PreviewEndWiringOnSegment(userHint, this, p);
	}

	public WiringResult EndWiring(WiringContext context, WireRouteHint userHint, DiagramPoint p)
	{
		return context.EndOnSegment(userHint, this, p);
	}

	public WiringResult EndWiring(WiringContext context, WireRouteHint userHint)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		DiagramPoint p = new DiagramPoint(null, default);
		return context.EndOnSegment(userHint, this, p);
	}

	public DiagramPoint GetNearestBranchPoint(DiagramPoint p)
	{
		if (Parent == null || !(Parent is Wire))
		{
			throw new InvalidOperationException("Segment must be a child of a wire");
		}
		if (Wire.Model == null || WiringBehavior == null)
		{
			throw new InvalidOperationException("Segment's wire must have a model with a wiring behavior");
		}
		return WiringBehavior.GetNearestPointOnSegment(this, p).TransformTo(Wire.Diagram);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitWireSegment(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "wireJoint", Justification = "TODO")]
	internal void UpdateSegmentPoint(WireJoint wireJoint)
	{
		UpdateBoundsFromJoints();
	}

	internal void UpdateBoundsFromJoints()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (_firstJoint != null && _secondJoint != null)
		{
			Rect bounds = default;
			double num = Math.Max(_firstJoint.X, _secondJoint.X);
			double num2 = Math.Max(_firstJoint.Y, _secondJoint.Y);
			bounds.X = Math.Min(_firstJoint.X, _secondJoint.X);
			bounds.Y = Math.Min(_firstJoint.Y, _secondJoint.Y);
			bounds.Width = num - bounds.Left;
			bounds.Height = num2 - bounds.Top;
			Bounds = bounds;
		}
	}

	public Point GetJointOffset(WireJoint wireJoint)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		Point val = new Point(_bounds.X, _bounds.Y);
		Point val2 = new Point(_bounds.Right, _bounds.Bottom);
		switch (Orientation)
		{
		case SpatialOrientation.Horizontal:
			if (wireJoint == LeftJoint)
			{
				return new Point(val.X - wireJoint.X, val.Y - wireJoint.Y);
			}
			if (wireJoint == RightJoint)
			{
				return new Point(val2.X - wireJoint.X, val2.Y - wireJoint.Y);
			}
			break;
		case SpatialOrientation.Vertical:
			if (wireJoint == TopJoint)
			{
				return new Point(val.X - wireJoint.X, val.Y - wireJoint.Y);
			}
			if (wireJoint == BottomJoint)
			{
				return new Point(val2.X - wireJoint.X, val2.Y - wireJoint.Y);
			}
			break;
		case SpatialOrientation.None:
			return new Point(val.X - wireJoint.X, val.Y - wireJoint.Y);
		}
		throw new ArgumentException("Not a joint in the segment", "wireJoint");
	}
}
