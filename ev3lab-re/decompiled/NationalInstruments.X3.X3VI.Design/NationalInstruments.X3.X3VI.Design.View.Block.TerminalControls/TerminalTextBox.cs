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

public partial class TerminalTextBox : UserControl, IPopupControl<string>, INotifyPropertyChanged, IAcceptTerminalPopupCreationInfo<string>, IWeakEventListener
{
	public const string Identifier = "TextBox";

	public const string ControlValueName = "ControlValue";

	private FrameworkElement _positioningUIElement;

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

	public TerminalTextBox()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		InitializeComponent();
		TextBox.IPopupParent = this;
		((UIElement)this).MouseEnter += TerminalTextBox_MouseEnter;
	}

	private void TerminalTextBox_MouseEnter(object sender, MouseEventArgs e)
	{
		ToolTipHelper.ResetToolTip((DependencyObject)(object)this);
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
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		_blockTerminalViewModel = creator.BlockTerminalViewModel;
		SetInfoForTerminalPopupCore(point, creator);
	}

	public void SetInfoForTerminalPopupCore(Point point, ICreatePopup<string> createPopup)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		TextBox.SetInfoForPopup(point, createPopup);
		_positioningUIElement = createPopup.PositioningUIElement;
		((FrameworkElement)LayoutRoot).Width = _positioningUIElement.ActualWidth;
		WeakEventManagerBase<FrameworkElement, SizeChangedEventManager>.AddListener(_positioningUIElement, this);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(SizeChangedEventManager))
		{
			((FrameworkElement)LayoutRoot).Width = _positioningUIElement.ActualWidth;
		}
		return true;
	}

}
