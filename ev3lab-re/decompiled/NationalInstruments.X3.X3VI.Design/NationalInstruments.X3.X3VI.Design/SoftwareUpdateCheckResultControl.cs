using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;

namespace NationalInstruments.X3.X3VI.Design;

public partial class SoftwareUpdateCheckResultControl : UserControl
{
	public static readonly DependencyProperty UpdateCheckResultTextProperty = DependencyProperty.Register("UpdateCheckResultText", typeof(string), typeof(SoftwareUpdateCheckResultControl), new PropertyMetadata((object)null, (PropertyChangedCallback)OnUpdateCheckResultTextChanged));

	public static readonly DependencyProperty LinkUriStringProperty = DependencyProperty.Register("SoftwareLinkUriString", typeof(string), typeof(SoftwareUpdateCheckResultControl), new PropertyMetadata((object)null, (PropertyChangedCallback)SoftwareOnLinkUriStringChanged));

	public static readonly DependencyProperty FirmwareLinkUriStringProperty = DependencyProperty.Register("FirmwareLinkUriString", typeof(string), typeof(SoftwareUpdateCheckResultControl), new PropertyMetadata((object)null, (PropertyChangedCallback)FirmwareOnLinkUriStringChanged));







	[Import]
	public ApplicationSettings ApplicationSettings { get; set; }

	public string FirmwareUpdateCheckResultText { get; set; }

	public string UpdateCheckResultText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(UpdateCheckResultTextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(UpdateCheckResultTextProperty, (object)value);
		}
	}

	public string SoftwareLinkUriString
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(LinkUriStringProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LinkUriStringProperty, (object)value);
		}
	}

	public string FirmwareLinkUriString
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(FirmwareLinkUriStringProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FirmwareLinkUriStringProperty, (object)value);
		}
	}

	public SoftwareUpdateCheckResultControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += SoftwareUpdateCheckResultControl_FirstLoaded;
	}

	private void SoftwareUpdateCheckResultControl_FirstLoaded(object sender, RoutedEventArgs e)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded -= SoftwareUpdateCheckResultControl_FirstLoaded;
		if (!RootEditSite.DoNotUseMe((DependencyObject)(object)this))
		{
			RootEditSite.GetEditSite((DependencyObject)(object)this).Host.CompositionContainer.SatisfyImportsOnce(this);
			((ToggleButton)_autoCheckForUpdatesCheckBox).IsChecked = ApplicationSettings.AutoUpdateEnabled;
		}
	}

	private static string EmptyIfNull(string s)
	{
		if (s == null)
		{
			return string.Empty;
		}
		return s;
	}

	private static void OnUpdateCheckResultTextChanged(DependencyObject source, DependencyPropertyChangedEventArgs e)
	{
		SoftwareUpdateCheckResultControl softwareUpdateCheckResultControl = (SoftwareUpdateCheckResultControl)(object)source;
		softwareUpdateCheckResultControl._messageTextBox.Text = EmptyIfNull(softwareUpdateCheckResultControl.UpdateCheckResultText);
	}

	private static void SoftwareOnLinkUriStringChanged(DependencyObject source, DependencyPropertyChangedEventArgs e)
	{
		SoftwareUpdateCheckResultControl softwareUpdateCheckResultControl = (SoftwareUpdateCheckResultControl)(object)source;
		softwareUpdateCheckResultControl._softwareHyperlinkButton.NavigateUri = new Uri(EmptyIfNull(softwareUpdateCheckResultControl.SoftwareLinkUriString));
		((UIElement)softwareUpdateCheckResultControl._softwareHyperlinkButton).Visibility = (string.IsNullOrEmpty(softwareUpdateCheckResultControl.SoftwareLinkUriString) ? Visibility.Collapsed : Visibility.Visible);
	}

	private static void FirmwareOnLinkUriStringChanged(DependencyObject source, DependencyPropertyChangedEventArgs e)
	{
		SoftwareUpdateCheckResultControl softwareUpdateCheckResultControl = (SoftwareUpdateCheckResultControl)(object)source;
		softwareUpdateCheckResultControl._firmwareHyperlinkButton.NavigateUri = new Uri(EmptyIfNull(softwareUpdateCheckResultControl.FirmwareLinkUriString));
		((UIElement)softwareUpdateCheckResultControl._firmwareHyperlinkButton).Visibility = (string.IsNullOrEmpty(softwareUpdateCheckResultControl.FirmwareLinkUriString) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void CheckBox_Click(object sender, RoutedEventArgs e)
	{
		ApplicationSettings.AutoUpdateEnabled = ((ToggleButton)_autoCheckForUpdatesCheckBox).IsChecked ?? false;
	}

	[DebuggerNonUserCode]
	static SoftwareUpdateCheckResultControl()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
	}
}
