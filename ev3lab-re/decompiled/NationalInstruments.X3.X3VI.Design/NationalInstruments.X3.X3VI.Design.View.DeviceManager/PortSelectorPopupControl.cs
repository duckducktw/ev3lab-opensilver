using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.X3VI.Design.View.Block;

namespace NationalInstruments.X3.X3VI.Design.View.DeviceManager;

public partial class PortSelectorPopupControl : UserControl, IPopupControl<BlockDefinition>, INotifyPropertyChanged, IWeakEventListener
{
	private PortSelectorControl _portSelectorControl;

	private ModePickerPopup _modePickerPopup;





	[Import]
	public IClient Client { get; set; }

	public BlockDefinition ControlValue
	{
		get
		{
			return _modePickerPopup.ControlValue;
		}
		set
		{
			if (value != _modePickerPopup.ControlValue)
			{
				_modePickerPopup.ControlValue = value;
				IconImagePlaceholder.Source = GetImage(value.PolyGroup.GetDiagramIconPath());
				BlockBasicsPictoImagePlaceholder.Source = GetImage(value.BlockIconWithHardwarePath);
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public PortSelectorPopupControl(PortSelectorControl portSelecterControl, ModePickerPopup modePickerPopup)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += PortSelectorPopupControl_FirstLoaded;
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)LayoutRoot).Children).Insert(0, (UIElement)(object)modePickerPopup);
		_modePickerPopup = modePickerPopup;
		_portSelectorControl = portSelecterControl;
		((FrameworkElement)this).DataContext = portSelecterControl.ViewModel;
		PropertyChangedEventManager.AddListener(_modePickerPopup, this, string.Empty);
	}

	private void PortSelectorPopupControl_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= PortSelectorPopupControl_FirstLoaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
		}
	}

	private ImageSource GetImage(string path)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		return (ImageSource)new BitmapImage(Client.GetUriForFileRead(path));
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager) && sender is ModePickerPopup)
		{
			NotifyPropertyChanged("ControlValue");
		}
		return true;
	}

}
