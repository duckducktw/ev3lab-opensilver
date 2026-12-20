using System;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.Modeling.Parsing;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.BrickServerShared;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class TerminalPairedDeviceSelector : UserControl, IPopupControl<string>, INotifyPropertyChanged, IAcceptTerminalPopupCreationInfo<string>
{
	public const string Identifier = "PairedDeviceSelector";

	public const double CustomLeftOffset = 15.0;

	public const double CustomTopOffset = -3.0;

	public const string ControlValueName = "ControlValue";

	private string _controlValue;

	private TerminalTextBoxCore _textBox;

	private BlockTerminalViewModel _blockTerminalViewModel;




	[Import]
	public IBrickServerClient BrickServerClient { get; set; }

	public string ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			if (!(value == _controlValue))
			{
				_controlValue = value;
				NotifyPropertyChanged("ControlValue");
			}
		}
	}

	public BlockTerminalViewModel BlockTerminalViewModel => _blockTerminalViewModel;

	public event PropertyChangedEventHandler PropertyChanged;

	public TerminalPairedDeviceSelector()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Expected Obj, but got Unknown
		InitializeComponent();
		_textBox = VisualTreeWalker.FindVisualChild<TerminalTextBoxCore>((DependencyObject)(object)Adorner.BodyContent);
		((FrameworkElement)this).Loaded += TerminalPairedDeviceSelector_Loaded;
		_textBox.IPopupParent = this;
	}

	private void TerminalPairedDeviceSelector_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= TerminalPairedDeviceSelector_Loaded;
		if (!DocumentEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			DocumentEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			CreateViewModel();
		}
	}

	private void CreateViewModel()
	{
		PairedDevicesRequest request = new PairedDevicesRequest();
		BrickServerClient.IssueRequest(request, (object theSender, RequestCompletedEventArgs theE) =>
		{
			if (theE.Error == null && !theE.Cancelled)
			{
				((FrameworkElement)LayoutRoot).DataContext = (theE.Response as PairedDevicesResponse).PairedDevices;
			}
		});
	}

	private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count == 1)
		{
			PairedDeviceInfo pairedDeviceInfo = (PairedDeviceInfo)e.AddedItems[0];
			ControlValue = X3Serialization.Serialize(pairedDeviceInfo.Name);
			PopupControlHelpers.ClosePopup((UserControl)(object)this);
		}
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

	public void SetInfoForPopup(Point point, ICreateTerminalPopup<string> creator)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		_blockTerminalViewModel = creator.BlockTerminalViewModel;
		_textBox.SetInfoForPopup(point, creator);
	}

}
