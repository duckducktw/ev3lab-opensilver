using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.DataTypes;

namespace NationalInstruments.SourceModel.Modeling;

[DebuggerDisplay("WireableTerminal, Id = {Identifier}, Name = {Name}, Bounds = {Bounds}, Hotspot = {RelativeHotspot}")]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
public abstract class WireableTerminal : Terminal, IViewTerminal, IViewElement, IWiringStart, IWiringEnd, IWireShapingElement
{
	private WireTerminal _connectedTerminal;

	private string _identifier = string.Empty;

	private string _name = string.Empty;

	private IDataType _dataType;

	private Direction _direction;

	private TerminalUsage _usage;

	private readonly ViewElementHelper<WireableTerminal> _viewElement;

	private Point _relativeHotspot = default;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Wireable", Justification = "TODO")]
	public Wireable Wireable
	{
		get
		{
			if (Parent != null)
			{
				return (Wireable)Parent;
			}
			return null;
		}
	}

	public abstract override Diagram Diagram { get; }

	public object DefaultValue => Wireable.GetDefaultValueForTerminal(this);

	public object CurrentValue => Wireable.GetCurrentValueForTerminal(this);

	public abstract TerminalSide Side { get; }

	public DiagramPoint HotspotDiagramPoint
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return new DiagramPoint(Diagram, TransformActualHotspot(Diagram));
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "WireTerminal", Justification = "TODO")]
	public override Terminal ConnectedTerminal
	{
		get
		{
			return _connectedTerminal;
		}
		set
		{
			if (value != null && !(value is WireTerminal))
			{
				throw new InvalidOperationException("The connected terminal must be a WireTerminal");
			}
			ConnectedWireTerminal = (WireTerminal)value;
		}
	}

	public WireTerminal ConnectedWireTerminal
	{
		get
		{
			return _connectedTerminal;
		}
		set
		{
			if (_connectedTerminal != value)
			{
				if (_connectedTerminal != null)
				{
					_connectedTerminal.ClearConnectedTerminal();
				}
				WireTerminal connectedTerminal = _connectedTerminal;
				_connectedTerminal = value;
				if (_connectedTerminal != null)
				{
					_connectedTerminal.ConnectedTerminal = this;
				}
				TransactionRecruiter.EnlistPropertyItem(this, "ConnectedTerminal", connectedTerminal, value, (WireTerminal v, TransactionItemCallbackReason _) =>
				{
					_connectedTerminal = v;
				}, TransactionHints.Semantic);
			}
		}
	}

	public override string Identifier
	{
		get
		{
			return _identifier;
		}
		set
		{
			if (!_identifier.Equals(value))
			{
				string identifier = _identifier;
				_identifier = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Identifier", identifier, value, (string i, TransactionItemCallbackReason _) =>
				{
					_identifier = i;
				}, TransactionHints.Semantic | TransactionHints.Visual);
			}
		}
	}

	public override string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (!_name.Equals(value))
			{
				string name = _name;
				_name = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Name", name, value, (string v, TransactionItemCallbackReason _) =>
				{
					_name = v;
				}, TransactionHints.None);
			}
		}
	}

	public override TerminalUsage Usage
	{
		get
		{
			return _usage;
		}
		set
		{
			if (_usage != value)
			{
				TerminalUsage usage = _usage;
				_usage = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Usage", usage, value, (TerminalUsage v, TransactionItemCallbackReason _) =>
				{
					_usage = v;
				}, TransactionHints.Semantic);
			}
		}
	}

	public override Direction Direction
	{
		get
		{
			return _direction;
		}
		set
		{
			if (_direction != value)
			{
				Direction direction = _direction;
				_direction = value;
				TransactionRecruiter.EnlistPropertyItem(this, "Direction", direction, value, (Direction v, TransactionItemCallbackReason _) =>
				{
					_direction = v;
				}, TransactionHints.Semantic);
			}
		}
	}

	public override IDataType DataType
	{
		get
		{
			return _dataType;
		}
		set
		{
			if (_dataType != value)
			{
				IDataType dataType = _dataType;
				_dataType = value;
				TransactionRecruiter.EnlistPropertyItem(this, "DataType", dataType, value, (IDataType d, TransactionItemCallbackReason _) =>
				{
					_dataType = d;
				}, TransactionHints.Semantic);
			}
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
			_viewElement.Left = value;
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
			_viewElement.Top = value;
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
			_viewElement.Width = value;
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
			_viewElement.Height = value;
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
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			_viewElement.Bounds = value;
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

	public Transform Transform
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			MatrixTransform val = new MatrixTransform();
			val.Matrix = this.GetMatrix();
			return (Transform)(object)val;
		}
	}

	public virtual bool Selectable => false;

	public virtual bool FavorChildSelection => false;

	public virtual bool Resizable => false;

	public virtual bool Reparentable => false;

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

	public double RelativeHotspotX
	{
		get
		{
			return _relativeHotspot.X;
		}
		set
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			if (_relativeHotspot.X != value)
			{
				Point relativeHotspot = _relativeHotspot;
				_relativeHotspot.X = value;
				TransactionRecruiter.EnlistPropertyItem(this, "RelativeHotspot", relativeHotspot, _relativeHotspot, (Point h, TransactionItemCallbackReason _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					_relativeHotspot = h;
				}, TransactionHints.Visual);
			}
		}
	}

	public double RelativeHotspotY
	{
		get
		{
			return _relativeHotspot.Y;
		}
		set
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			if (_relativeHotspot.Y != value)
			{
				Point relativeHotspot = _relativeHotspot;
				_relativeHotspot.Y = value;
				TransactionRecruiter.EnlistPropertyItem(this, "RelativeHotspot", relativeHotspot, _relativeHotspot, (Point h, TransactionItemCallbackReason _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					_relativeHotspot = h;
				}, TransactionHints.Visual);
			}
		}
	}

	public Point RelativeHotspot
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _relativeHotspot;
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
			if (_relativeHotspot != value)
			{
				Point relativeHotspot = _relativeHotspot;
				_relativeHotspot = value;
				TransactionRecruiter.EnlistPropertyItem(this, "RelativeHotspot", relativeHotspot, _relativeHotspot, (Point h, TransactionItemCallbackReason _) =>
				{
					//IL_0001: Unknown result type (might be due to invalid IL or missing references)
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					_relativeHotspot = h;
				}, TransactionHints.Visual);
			}
		}
	}

	public Point ActualHotspot
	{
		get
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			Point result = default;
			Rect bounds = _viewElement.Bounds;
			double left = bounds.Left;
			Rect bounds2 = _viewElement.Bounds;
			result.X = left + bounds2.Width * _relativeHotspot.X;
			Rect bounds3 = _viewElement.Bounds;
			double top = bounds3.Top;
			Rect bounds4 = _viewElement.Bounds;
			result.Y = top + bounds4.Height * _relativeHotspot.Y;
			return result;
		}
	}

	public virtual IWiringBehavior WiringBehavior
	{
		get
		{
			if (Model != null)
			{
				return Model.DefaultWiringBehavior;
			}
			return null;
		}
	}

	public WireShapingWirePart EffectedWirePart => WireShapingWirePart.Terminal;

	public IEnumerable<WireJoint> EffectedJoints
	{
		get
		{
			if (Connected)
			{
				yield return _connectedTerminal.Joint;
			}
		}
	}

	protected WireableTerminal()
		: this(Direction.None, BuiltinDataType.Void, string.Empty, string.Empty, new Rect(0.0, 0.0, 14.0, 14.0), new Point(0.5, 0.5))
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
	}

	protected WireableTerminal(Direction direction, IDataType dataType, string identifier, string name, TerminalGeometry geometry)
		: this(direction, dataType, identifier, name, geometry.Bounds, geometry.RelativeHotspot)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	protected WireableTerminal(Direction direction, IDataType dataType, string identifier, string name, Rect bounds, Point hotspot)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		_direction = direction;
		_dataType = dataType;
		_identifier = identifier;
		_name = name;
		_viewElement = new ViewElementHelper<WireableTerminal>(this);
		_viewElement.Bounds = bounds;
		_relativeHotspot = hotspot;
	}

	public abstract Point TransformActualHotspot(Diagram diagram);

	public override void OnPropertyChanged(string propertyName)
	{
		base.OnPropertyChanged(propertyName);
		if (propertyName.Equals("RelativeHotspot"))
		{
			base.OnPropertyChanged("RelativeHotspotX");
			base.OnPropertyChanged("RelativeHotspotY");
			base.OnPropertyChanged("ActualHotspot");
		}
		if (propertyName.Equals("Bounds"))
		{
			base.OnPropertyChanged("ActualHotspot");
		}
		if (propertyName.Equals("ConnectedTerminal"))
		{
			base.OnPropertyChanged("Connected");
		}
		if (_connectedTerminal != null)
		{
			_connectedTerminal.OnPropertyChanged(propertyName);
		}
	}

	public bool CheckView(ValidationContext context)
	{
		return _viewElement.CheckView(context);
	}

	public void EnsureView(ValidationContext context)
	{
		_viewElement.EnsureView(context);
		EnsureView();
	}

	public void EnsureView()
	{
	}

	public IEnumerable<IViewElement> HitTest(Rect r)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return _viewElement.HitTest(r);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "Wireable", Justification = "TODO")]
	public override bool CheckModel(ValidationContext context)
	{
		context.Assert(!(Parent is Wire), "parent must be a wire");
		context.Assert(Parent == null || !string.IsNullOrEmpty(Identifier), "Wireable.Identifier cannot be null or empty");
		if (context.State == ValidationState.PostCommit)
		{
			context.Assert(_connectedTerminal == null || _connectedTerminal.Diagram == Diagram || (_connectedTerminal.Diagram == null && Diagram == null), "Wireable terminal is connected to a wire terminal and they don't have the same diagram");
		}
		return base.CheckModel(context);
	}

	public override bool Validate(ValidationContext context)
	{
		CheckView(context);
		return base.Validate(context);
	}

	protected override void OnParse(ContentState oldState)
	{
		base.OnParse(oldState);
		_viewElement.EnsureMinimumSize();
	}

	public override void ClearConnectedTerminal()
	{
		WireTerminal connectedTerminal = _connectedTerminal;
		_connectedTerminal = null;
		TransactionRecruiter.EnlistPropertyItem(this, "ConnectedTerminal", connectedTerminal, _connectedTerminal, (WireTerminal v, TransactionItemCallbackReason _) =>
		{
			_connectedTerminal = v;
		}, TransactionHints.Semantic);
	}

	public WiringContext StartWiring(WiringScope scope, WireDanglingEndHandling danglingEndHandling, DiagramPoint p)
	{
		return StartWiring(scope, danglingEndHandling);
	}

	public WiringContext StartWiring(WiringScope scope, WireDanglingEndHandling danglingEndHandling)
	{
		WiringContext wiringContext = new WiringContext(WiringBehavior, scope, danglingEndHandling);
		wiringContext.StartFromTerminal(this);
		return wiringContext;
	}

	public WireJoint PreviewEndWiring(WiringContext wiringContext, WireRouteHint userHint, DiagramPoint p)
	{
		return wiringContext.PreviewEndOnTerminal(userHint, this);
	}

	public WiringResult EndWiring(WiringContext context, WireRouteHint userHint, DiagramPoint p)
	{
		return EndWiring(context, userHint);
	}

	public WiringResult EndWiring(WiringContext context, WireRouteHint userHint)
	{
		return context.EndOnTerminal(userHint, this);
	}

	public override void AcceptVisitor(IElementVisitor visitor)
	{
		if (visitor.BaseCalling == ElementVisitorBaseCalling.Before)
		{
			base.AcceptVisitor(visitor);
		}
		visitor.VisitWireableTerminal(this);
		if (visitor.BaseCalling == ElementVisitorBaseCalling.After)
		{
			base.AcceptVisitor(visitor);
		}
	}

	public Point GetJointOffset(WireJoint wireJoint)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Point val = TransformActualHotspot(wireJoint.Wire.Diagram);
		return new Point(val.X - wireJoint.X, val.Y - wireJoint.Y);
	}
}
