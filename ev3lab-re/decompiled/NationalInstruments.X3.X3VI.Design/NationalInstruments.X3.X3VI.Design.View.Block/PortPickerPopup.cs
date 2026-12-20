using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public partial class PortPickerPopup : UserControl, IPopupControl<string>, INotifyPropertyChanged, IAcceptTerminalPopupCreationInfo<string>, IProvideDynamicPlacementInfo
{
	public const string Identifier = "Port";

	public const string ControlValuePropertyName = "ControlValue";

	private string _controlValue;

	private bool _setupPortSelection;




	public string ControlValue
	{
		get
		{
			return _controlValue;
		}
		set
		{
			_controlValue = value;
			OnPropertyChanged("ControlValue");
		}
	}

	private ValueDisplayWrapper ValueDisplayWrapper { get; set; }

	private PortPickerPopupKind PortPickerPopupKind { get; set; }

	private BlockNodeViewModel BlockNodeViewModel { get; set; }

	public BlockTerminalViewModel BlockTerminalViewModel { get; private set; }

	public double CustomXOffset { get; private set; }

	public double CustomYOffset { get; private set; }

	public PopupPositionAroundOrigin PopupPositionAroundOrigin { get; private set; }

	public event PropertyChangedEventHandler PropertyChanged;

	public PortPickerPopup()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		PropertyChanged += PortPickerPopup_PropertyChanged;
		((UIElement)this).MouseEnter += PortPickerPopup_MouseEnter;
	}

	private void PortPickerPopup_MouseEnter(object sender, MouseEventArgs e)
	{
		ToolTipHelper.ResetToolTip((DependencyObject)(object)this);
	}

	private void PortPickerPopup_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Expected Obj, but got Unknown
		if (_setupPortSelection)
		{
			return;
		}
		_setupPortSelection = true;
		switch (PortPickerPopupKind)
		{
		case PortPickerPopupKind.Single:
			((Selector)_portPickerListBox).SelectedIndex = ((IList<object>)((ItemsControl)_portPickerListBox).Items).FindIndex((object a) => (string)a == PortClaimerModel.GetPorts(ControlValue));
			break;
		case PortPickerPopupKind.Left:
			((Selector)_portPickerListBox).SelectedIndex = ((IList<object>)((ItemsControl)_portPickerListBox).Items).FindIndex((object a) => (string)a == PortClaimerModel.GetSeparatedPorts(ControlValue)[0]);
			break;
		case PortPickerPopupKind.Right:
			((Selector)_portPickerListBox).SelectedIndex = ((IList<object>)((ItemsControl)_portPickerListBox).Items).FindIndex((object a) => (string)a == PortClaimerModel.GetSeparatedPorts(ControlValue)[1]);
			break;
		case PortPickerPopupKind.DaisyChain:
			((Selector)_portPickerListBox).SelectedIndex = ((IList<object>)((ItemsControl)_portPickerListBox).Items).FindIndex((object a) => (string)a == PortClaimerModel.GetDaisyChain(ControlValue));
			break;
		}
		((Selector)_portPickerListBox).SelectionChanged += _portPickerListBox_SelectionChanged;
	}

	public void SetInfoForPopup(Point point, ICreateTerminalPopup<string> creator)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		ValueDisplayWrapper = (ValueDisplayWrapper)(object)creator.ClickableUIElement;
		BlockTerminalViewModel = (BlockTerminalViewModel)((FrameworkElement)ValueDisplayWrapper).DataContext;
		BlockNodeViewModel = BlockTerminalViewModel.Owner;
		bool flag = BlockNodeViewModel is DatalogSensorViewModel;
		BlockPortIndicator blockPortIndicator = (BlockPortIndicator)(object)((UserControl)ValueDisplayWrapper).Content;
		bool flag2 = (int)((UIElement)blockPortIndicator._daisyChainGrid).Visibility == 0;
		if (flag2 && point.X < blockPortIndicator.DaisyChainWidth)
		{
			List<string> list = new List<string>();
			list.Add("Wired_1FAC2752-7229-46A0-AA06-E0731CAB9CAF");
			list.Add("4");
			list.Add("3");
			list.Add("2");
			list.Add("1");
			List<string> list2 = list;
			if (flag)
			{
				list2.Remove("Wired_1FAC2752-7229-46A0-AA06-E0731CAB9CAF");
			}
			((ItemsControl)_portPickerListBox).ItemsSource = list2;
			((Selector)_portPickerListBox).SelectedIndex = ListHelper.FindIndex(list2, (string a) => a == PortClaimerModel.GetPorts(ControlValue));
			CustomXOffset = 1.0;
			CustomYOffset = 0.0;
			PopupPositionAroundOrigin = PopupPositionAroundOrigin.TopRight;
			PortPickerPopupKind = PortPickerPopupKind.DaisyChain;
			return;
		}
		List<string> itemsSource = BlockTerminalViewModel.GetPortSelectorData().Concat(flag ? new List<string>() : new List<string> { "Wired_1FAC2752-7229-46A0-AA06-E0731CAB9CAF" }).Reverse()
			.ToList();
		((ItemsControl)_portPickerListBox).ItemsSource = itemsSource;
		PortPickerPopupKind = PortPickerPopupKind.None;
		switch (BlockTerminalViewModel.PortType)
		{
		case PortType.InputPort:
		case PortType.OutputPort:
			PortPickerPopupKind = PortPickerPopupKind.Single;
			CustomXOffset = (flag2 ? (blockPortIndicator.DaisyChainWidth + blockPortIndicator.DaisyChainRightMargin) : 0.0) + (double)((blockPortIndicator.PortIndicatorWidth == 36.0) ? 10 : 0);
			CustomYOffset = 0.0;
			PopupPositionAroundOrigin = PopupPositionAroundOrigin.TopRight;
			break;
		case PortType.DualOutputPort:
			if ((flag2 && point.X - 19.0 < (((FrameworkElement)ValueDisplayWrapper).ActualWidth - blockPortIndicator.DaisyChainWidth - blockPortIndicator.DaisyChainRightMargin) / 2.0) || (!flag2 && point.X < ((FrameworkElement)ValueDisplayWrapper).ActualWidth / 2.0))
			{
				PortPickerPopupKind = PortPickerPopupKind.Left;
				CustomXOffset = (flag2 ? (blockPortIndicator.DaisyChainWidth + blockPortIndicator.DaisyChainRightMargin) : 0.0);
				CustomYOffset = 0.0;
				PopupPositionAroundOrigin = PopupPositionAroundOrigin.TopRight;
			}
			else
			{
				PortPickerPopupKind = PortPickerPopupKind.Right;
				CustomXOffset = 21.0 + (flag2 ? (blockPortIndicator.DaisyChainWidth + blockPortIndicator.DaisyChainRightMargin) : 0.0);
				CustomYOffset = 0.0;
				PopupPositionAroundOrigin = PopupPositionAroundOrigin.TopRight;
			}
			break;
		}
	}

	private void _portPickerListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count != 1)
		{
			return;
		}
		string[] separatedPorts = PortClaimerModel.GetSeparatedPorts(BlockTerminalViewModel.ConfiguredValue);
		string ports = PortClaimerModel.GetPorts(BlockTerminalViewModel.ConfiguredValue);
		string text = PortClaimerModel.GetDaisyChain(BlockTerminalViewModel.ConfiguredValue) + '.';
		string text2 = (string)e.AddedItems[0];
		string text3 = null;
		if (PortPickerPopupKind == PortPickerPopupKind.DaisyChain)
		{
			text3 = text2 + '.' + ports;
		}
		else if (PortPickerPopupKind == PortPickerPopupKind.Left)
		{
			if (separatedPorts.Length == 2)
			{
				text3 = ((!(text2 == separatedPorts[1])) ? (text + text2 + '+' + separatedPorts[1]) : (text + text2 + '+' + separatedPorts[0]));
			}
			else
			{
				X3Log.DebugLog.Assert(condition: false, " PortPickerPopupKind.Left. Wrong number of old values in " + BlockTerminalViewModel.ConfiguredValue);
			}
		}
		else if (PortPickerPopupKind == PortPickerPopupKind.Right)
		{
			if (separatedPorts.Length == 2)
			{
				text3 = ((!(text2 == separatedPorts[0])) ? (text + separatedPorts[0] + '+' + text2) : (text + separatedPorts[1] + '+' + text2));
			}
			else
			{
				X3Log.DebugLog.Assert(condition: false, " PortPickerPopupKind.Right. Wrong number of old values in " + text2);
			}
		}
		else
		{
			text3 = text + text2;
		}
		if (!BlockTerminalViewModel.ConfiguredValueIndicatesWireable(text2) && BlockTerminalViewModel.ConfiguredValueIndicatesWireable(text3))
		{
			string[] newValues = PortClaimerModel.GetSeparatedPorts(text3);
			string[] value = newValues.Select((string t) => (!BlockTerminalViewModel.ConfiguredValueIndicatesWireable(t)) ? t : (from u in BlockTerminalViewModel.GetPortSelectorData()
				where !Enumerable.Contains(newValues, u)
				select u).First()).ToArray();
			string text4 = PortClaimerModel.GetDaisyChain(text3);
			if (BlockTerminalViewModel.ConfiguredValueIndicatesWireable(text4))
			{
				text4 = "1";
			}
			text3 = text4 + '.' + string.Join(new string('+', 1), value);
		}
		if (text3 != null)
		{
			ControlValue = text3;
		}
		PopupControlHelpers.ClosePopup((UserControl)(object)this);
	}

	protected virtual void OnPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}

}
