using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class TerminalSliderHorizontal : UserControl, IPopupControl<string>, INotifyPropertyChanged, IAcceptTerminalPopupCreationInfo<string>
{
	public const string Identifier = "SliderHorizontal";

	private TerminalSliderCore _terminalSliderCore;

	private BlockTerminalViewModel _blockTerminalViewModel;






	public string ControlValue
	{
		get
		{
			return _terminalSliderCore.ControlValue;
		}
		set
		{
			_terminalSliderCore.ControlValue = value;
		}
	}

	public BlockTerminalViewModel BlockTerminalViewModel => _blockTerminalViewModel;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public TerminalSliderHorizontal()
	{
		InitializeComponent();
		_terminalSliderCore = new TerminalSliderCore((UserControl)(object)this, this, Slider, TextBox, CenterLine, NotifyPropertyChanged);
	}

	protected void NotifyPropertyChanged(string propertyName)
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
		_terminalSliderCore.SetInfoForPopup(point, creator);
	}

}
