using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;

public partial class SpecialTerminalTextWiredConfigurator : UserControl, IPopupControl<string>, INotifyPropertyChanged, IAcceptTerminalPopupCreationInfo<string>
{
	public const string Identifier = "SpecialTextWired";

	public const string ControlValuePropertyName = "ControlValue";

	private string _controlValue;

	private BlockTerminalViewModel _blockTerminalViewModel;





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

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public SpecialTerminalTextWiredConfigurator()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		InitializeComponent();
		TextBox.IPopupParent = this;
		((UIElement)this).MouseEnter += SpecialTerminalTextWiredConfigurator_MouseEnter;
	}

	private void SpecialTerminalTextWiredConfigurator_MouseEnter(object sender, MouseEventArgs e)
	{
		ToolTipHelper.ResetToolTip((DependencyObject)(object)this);
	}

	private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count == 1 && e.AddedItems[0] == ((PresentationFrameworkCollection<object>)(object)((ItemsControl)ListBox).Items)[0])
		{
			ControlValue = "Wired_1FAC2752-7229-46A0-AA06-E0731CAB9CAF";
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
		TextBox.SetInfoForPopup(point, creator);
	}

}
