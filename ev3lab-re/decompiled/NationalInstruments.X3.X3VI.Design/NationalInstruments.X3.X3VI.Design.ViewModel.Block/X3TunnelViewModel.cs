using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.X3VI.Design.ViewModel.Block;

public class X3TunnelViewModel : BorderNodeViewModel
{
	public const string X3TypePropertyName = "X3Type";

	public const string TunnelBarUriPropertyName = "TunnelBarUri";

	public const string BottomPlugOpacityPropertyName = "BottomPlugOpacity";

	public const string NubSidePropertyName = "NubSide";

	public const string DirectionPropertyName = "Direction";

	private const double TunnelBarImageHeight = 11.0;

	public const string TunnelBarRenderTransformPropertyName = "TunnelBarRenderTransform";

	public Tunnel Model => (Tunnel)Element;

	public X3Type X3Type => X3DataTypeHelper.GetX3TypeFromDataType(Model.DataType);

	public Uri TunnelBarUri => X3ViewHelper.NameToUri("TunnelBar" + X3Type);

	public double BottomPlugOpacity
	{
		get
		{
			if (!Model.PrimaryOuterTerminal.Connected)
			{
				return 0.5;
			}
			return 1.0;
		}
	}

	public Dock NubSide
	{
		get
		{
			if (Model.PrimaryOuterTerminal.Direction == Direction.Output)
			{
				return Dock.Bottom;
			}
			return Dock.Top;
		}
	}

	public Direction Direction
	{
		get
		{
			if (NubSide == Dock.Top)
			{
				return Direction.Input;
			}
			if (NubSide == Dock.Bottom)
			{
				return Direction.Output;
			}
			return Direction.Unknown;
		}
	}

	public Transform TunnelBarRenderTransform
	{
		get
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			X3Log.DebugLog.Assert(Model.Width == 30.0, "Model width is not 30 for tunnel ?!?!");
			RotateTransform val = new RotateTransform();
			if (Direction == Direction.Output)
			{
				val.Angle = 180.0;
				val.CenterX = Model.Width / 2.0;
				val.CenterY = 5.5;
			}
			return (Transform)(object)val;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public X3TunnelViewModel(Element viewElement)
		: base(viewElement)
	{
		Initialize(null, viewElement);
	}

	private void Initialize(Element oldElement, Element newElement)
	{
		AddRemoveListeners(oldElement, newElement);
		NotifyPropertyChanged("X3Type");
		NotifyPropertyChanged("TunnelBarUri");
		NotifyPropertyChanged("NubSide");
		NotifyPropertyChanged("Direction");
		NotifyPropertyChanged("TunnelBarRenderTransform");
		NotifyPropertyChanged("BottomPlugOpacity");
	}

	private void AddRemoveListeners(Element oldElement, Element newElement)
	{
		if (oldElement != null)
		{
			Tunnel tunnel = (Tunnel)oldElement;
			PropertyChangedEventManager.RemoveListener(tunnel.PrimaryOuterTerminal, this, string.Empty);
		}
		if (newElement != null)
		{
			Tunnel tunnel2 = (Tunnel)newElement;
			PropertyChangedEventManager.AddListener(tunnel2.PrimaryOuterTerminal, this, string.Empty);
		}
	}

	protected override void Rebind(Element oldElement, Element newElement)
	{
		base.Rebind(oldElement, newElement);
		Initialize(oldElement, newElement);
	}

	protected override void NotifyPropertyChanged(string name)
	{
		base.NotifyPropertyChanged(name);
		if (name == "DataType")
		{
			NotifyPropertyChanged("X3Type");
			NotifyPropertyChanged("TunnelBarUri");
		}
	}

	public override bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			string propertyName = ((PropertyChangedEventArgs)e).PropertyName;
			if (sender == Model.PrimaryOuterTerminal)
			{
				if (propertyName == "Direction")
				{
					NotifyPropertyChanged("NubSide");
					NotifyPropertyChanged("Direction");
					NotifyPropertyChanged("TunnelBarRenderTransform");
				}
				else if (propertyName == "Connected")
				{
					NotifyPropertyChanged("BottomPlugOpacity");
				}
			}
		}
		return base.ReceiveWeakEvent(managerType, sender, e);
	}
}
