using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Shapes;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.X3VI.Design.View.DeviceManager;

public partial class HWPageConnectionIndicator : UserControl
{
	public static readonly DependencyProperty TargetDeviceProperty = DependencyProperty.Register("TargetDevice", typeof(string), typeof(HWPageConnectionIndicator), new PropertyMetadata((PropertyChangedCallback)OnTargetDeviceChange));

	public static readonly DependencyProperty IsDeviceConnectedProperty = DependencyProperty.Register("IsDeviceConnected", typeof(bool), typeof(HWPageConnectionIndicator), new PropertyMetadata((PropertyChangedCallback)OnIsDeviceConnectedChange));








	public string TargetDevice
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(TargetDeviceProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TargetDeviceProperty, (object)value);
		}
	}

	public bool IsDeviceConnected
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsDeviceConnectedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsDeviceConnectedProperty, (object)value);
		}
	}

	private static void OnTargetDeviceChange(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		HWPageConnectionIndicator hWPageConnectionIndicator = (HWPageConnectionIndicator)(object)sender;
		hWPageConnectionIndicator.UpdateLogoVisibilities();
	}

	private static void OnIsDeviceConnectedChange(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		HWPageConnectionIndicator hWPageConnectionIndicator = (HWPageConnectionIndicator)(object)sender;
		if (args.NewValue != null)
		{
			hWPageConnectionIndicator.UpdateLogoVisibilities();
		}
	}

	private void UpdateLogoVisibilities()
	{
		((UIElement)EV3Logo_Connected).Visibility = (Visibility)1;
		((UIElement)NXTLogo_Connected).Visibility = (Visibility)1;
		((UIElement)EV3Logo_NotConnected).Visibility = (Visibility)1;
		((UIElement)NXTLogo_NotConnected).Visibility = (Visibility)1;
		if (IsDeviceConnected)
		{
			switch (TargetDevice)
			{
			case "NXT":
				((UIElement)NXTLogo_Connected).Visibility = (Visibility)0;
				ToolTipService.SetToolTip((DependencyObject)(object)_background, (object)MessagesWarningsErrors.TooltipDeviceManagerNXTBrick);
				break;
			default:
				((UIElement)EV3Logo_Connected).Visibility = (Visibility)0;
				ToolTipService.SetToolTip((DependencyObject)(object)_background, (object)MessagesWarningsErrors.TooltipDeviceManagerEV3Brick);
				break;
			}
		}
		else
		{
			ToolTipService.SetToolTip((DependencyObject)(object)_background, (object)MessagesWarningsErrors.TooltipDeviceManagerNoBrick);
			switch (TargetDevice)
			{
			case "NXT":
				((UIElement)NXTLogo_NotConnected).Visibility = (Visibility)0;
				break;
			default:
				((UIElement)EV3Logo_NotConnected).Visibility = (Visibility)0;
				break;
			}
		}
	}

	public HWPageConnectionIndicator()
	{
		InitializeComponent();
		TargetDevice = "EV3";
		IsDeviceConnected = false;
	}

	[DebuggerNonUserCode]
	static HWPageConnectionIndicator()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
	}
}
