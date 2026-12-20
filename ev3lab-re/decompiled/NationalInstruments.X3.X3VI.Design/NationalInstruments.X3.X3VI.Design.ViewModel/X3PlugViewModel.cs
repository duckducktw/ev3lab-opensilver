using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Behavior;
using NationalInstruments.X3.Model.Wiring;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class X3PlugViewModel : ViewModelBase, IWeakEventListener, IShiftableViewModel
{
	public const string NubSidePropertyName = "NubSide";

	public const string RenderTransformPropertyName = "RenderTransform";

	public const string LeftPropertyName = "Left";

	public const string TopPropertyName = "Top";

	public const string IsSequencePlugPropertyName = "IsSequencePlug";

	public const string ConnectedPropertyName = "Connected";

	public const string DisconnectedPropertyName = "Disconnected";

	public const string X3TypePropertyName = "X3Type";

	public const string VisibilityPropertyName = "Visibility";

	private bool _dimensionsInjected;

	private Wire _wireForWireJoint;

	private WireJoint _wireJoint;

	private Dock _nubSide;

	private TransformGroup _renderTransform;

	private bool _connected;

	private X3Type _x3Type;

	private Visibility _visibility;

	private double _canvasOffsetLeft;

	private double _canvasOffsetTop;

	private double SequenceConnectedWidth { get; set; }

	private double SequenceConnectedHeight { get; set; }

	private double SequenceDisconnectedWidth { get; set; }

	private double SequenceDisconnectedHeight { get; set; }

	private double DataWidth { get; set; }

	private double DataHeight { get; set; }

	public WireJoint WireJoint
	{
		get
		{
			return _wireJoint;
		}
		set
		{
			if (value != _wireJoint)
			{
				if (_wireJoint != null)
				{
					PropertyChangedEventManager.RemoveListener(_wireJoint, this, "Point");
					PropertyChangedEventManager.RemoveListener(_wireForWireJoint, this, string.Empty);
				}
				_wireJoint = value;
				RaisePropertyChanged("IsSequencePlug");
				if (WireJoint != null && WireJoint.Wire != null)
				{
					_wireForWireJoint = WireJoint.Wire;
					PropertyChangedEventManager.AddListener(WireJoint, this, "Point");
					PropertyChangedEventManager.AddListener(WireJoint.Wire, this, string.Empty);
				}
				Refresh();
			}
		}
	}

	public Dock NubSide
	{
		get
		{
			return _nubSide;
		}
		set
		{
			if (value != _nubSide)
			{
				_nubSide = value;
				RaisePropertyChanged("NubSide");
			}
		}
	}

	public TransformGroup RenderTransform
	{
		get
		{
			return _renderTransform;
		}
		set
		{
			if (value != _renderTransform)
			{
				_renderTransform = value;
				RaisePropertyChanged("RenderTransform");
			}
		}
	}

	public double Left
	{
		get
		{
			if (WireJoint == null)
			{
				return 0.0;
			}
			return WireJoint.X;
		}
	}

	public double Top
	{
		get
		{
			if (WireJoint == null)
			{
				return 0.0;
			}
			return WireJoint.Y;
		}
	}

	public bool IsSequencePlug
	{
		get
		{
			if (!HasDataType)
			{
				return false;
			}
			return WireJoint.Wire.DataType == X3SequenceWireDataType.DataType;
		}
	}

	public bool Connected
	{
		get
		{
			return _connected;
		}
		set
		{
			if (value != _connected)
			{
				_connected = value;
				RaisePropertyChanged("Connected");
				RaisePropertyChanged("Disconnected");
			}
		}
	}

	public bool Disconnected => !Connected;

	public X3Type X3Type
	{
		get
		{
			return _x3Type;
		}
		set
		{
			if (_x3Type != value)
			{
				_x3Type = value;
				RaisePropertyChanged("X3Type");
			}
		}
	}

	public Visibility Visibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _visibility;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000a: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			if (_visibility != value)
			{
				_visibility = value;
				RaisePropertyChanged("Visibility");
			}
		}
	}

	public double CanvasOffsetLeft
	{
		get
		{
			return _canvasOffsetLeft;
		}
		set
		{
			if (value != _canvasOffsetLeft)
			{
				_canvasOffsetLeft = value;
				RaisePropertyChanged("CanvasOffsetLeft");
			}
		}
	}

	public double CanvasOffsetTop
	{
		get
		{
			return _canvasOffsetTop;
		}
		set
		{
			if (value != _canvasOffsetTop)
			{
				_canvasOffsetTop = value;
				RaisePropertyChanged("CanvasOffsetTop");
			}
		}
	}

	private bool HasDataType
	{
		get
		{
			if (WireJoint != null && WireJoint.Wire != null)
			{
				return WireJoint.Wire.DataType != null;
			}
			return false;
		}
	}

	private bool IsTerminalWireJoint
	{
		get
		{
			if (WireJoint.Purpose == WireJointPurpose.TerminalEnd || WireJoint.Purpose == WireJointPurpose.TerminalBranch)
			{
				X3Log.DebugLog.Assert(WireJoint.Terminal != null, "Warning: Terminaljoint with no terminal");
			}
			if (WireJoint.Purpose != WireJointPurpose.TerminalEnd)
			{
				return WireJoint.Purpose == WireJointPurpose.TerminalBranch;
			}
			return true;
		}
	}

	public double Width
	{
		get
		{
			if (IsSequencePlug)
			{
				if (Connected)
				{
					return SequenceConnectedWidth;
				}
				return SequenceDisconnectedWidth;
			}
			return DataWidth;
		}
	}

	public double Height
	{
		get
		{
			if (IsSequencePlug)
			{
				if (Connected)
				{
					return SequenceConnectedHeight;
				}
				return SequenceDisconnectedHeight;
			}
			return DataHeight;
		}
	}

	public X3PlugViewModel()
	{
	}

	public X3PlugViewModel(WireJoint wireJoint)
	{
		WireJoint = wireJoint;
	}

	public void InjectDimensions(double sequenceConnectedWidth, double sequenceConnectedHeight, double sequenceDisconnectedWidth, double sequenceDisconnectedHeight, double dataWidth, double dataHeight)
	{
		_dimensionsInjected = true;
		SequenceConnectedWidth = sequenceConnectedWidth;
		SequenceConnectedHeight = sequenceConnectedHeight;
		SequenceDisconnectedWidth = sequenceDisconnectedWidth;
		SequenceDisconnectedHeight = sequenceDisconnectedHeight;
		DataWidth = dataWidth;
		DataHeight = dataHeight;
		Refresh();
	}

	private TransformGroup GetRenderTransform()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Expected Obj, but got Unknown
		if (!HasDataType)
		{
			return null;
		}
		TranslateTransform val = new TranslateTransform();
		val.X = (0.0 - Width) / 2.0;
		val.Y = (0.0 - Height) / 2.0;
		if (IsTerminalWireJoint)
		{
			if (IsSequencePlug)
			{
				val.X = 0.0 - Width;
			}
			else if (WireJoint.Terminal.ConnectedTerminal is BorderNodeTerminal { Role: BorderNodeTerminalRole.Inner })
			{
				val.Y = 0.0;
			}
			else
			{
				val.Y = 0.0 - Height;
			}
		}
		TransformGroup val2 = new TransformGroup();
		((PresentationFrameworkCollection<Transform>)(object)val2.Children).Add((Transform)(object)val);
		return val2;
	}

	private Dock GetNubSide()
	{
		if (!HasDataType)
		{
			return Dock.Top;
		}
		if (X3Type == X3Type.X3Sequence)
		{
			return Dock.Right;
		}
		if (WireJoint == null || WireJoint.Terminal == null || WireJoint.Terminal.ConnectedTerminal == null)
		{
			return Dock.Top;
		}
		if (IsTerminalWireJoint)
		{
			bool flag = WireJoint.Terminal.ConnectedTerminal.Parent is Tunnel && ((BorderNodeTerminal)WireJoint.Terminal.ConnectedTerminal).Role == BorderNodeTerminalRole.Inner;
			if ((WireJoint.Terminal.Direction != Direction.Output || flag) && (WireJoint.Terminal.Direction != Direction.Input || !flag))
			{
				return Dock.Bottom;
			}
		}
		return Dock.Top;
	}

	private X3Type GetX3Type()
	{
		if (!HasDataType)
		{
			return X3Type.X3Unknown;
		}
		return X3DataTypeHelper.GetX3TypeFromDataType(WireJoint.Wire.DataType);
	}

	private Visibility GetVisibility()
	{
		if (IsSequencePlug && IsTerminalWireJoint)
		{
			if (X3WireHelper.IsWireSnapped(WireJoint.Wire))
			{
				return (Visibility)1;
			}
			if (WireJoint.Terminal.Direction == Direction.Input)
			{
				return (Visibility)1;
			}
		}
		return (Visibility)0;
	}

	private void Refresh()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_dimensionsInjected)
		{
			RaisePropertyChanged("Left");
			RaisePropertyChanged("Top");
			Connected = IsTerminalWireJoint;
			X3Type = GetX3Type();
			NubSide = GetNubSide();
			RenderTransform = GetRenderTransform();
			Visibility = GetVisibility();
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			string propertyName = ((PropertyChangedEventArgs)e).PropertyName;
			if (WireJoint != null)
			{
				if (sender == WireJoint && propertyName == "Point")
				{
					Refresh();
				}
				if (sender == WireJoint.Wire && (propertyName == "Joints" || propertyName == "DataType"))
				{
					Refresh();
				}
			}
		}
		return true;
	}
}
