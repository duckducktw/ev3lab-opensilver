using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.X3VI.Design.View.Lobby;

public partial class WhatsNew : UserControl, IToolChildWindowContent
{
	private ToolChildWindow _parentChildWindow;

	private string _whatsNewUri = string.Empty;







	private string WhatsNewUri
	{
		get
		{
			return _whatsNewUri;
		}
		set
		{
			if (_whatsNewUri != value)
			{
				_whatsNewUri = value;
				WhatsNewView.Navigate(new Uri(_whatsNewUri));
			}
		}
	}

	private string WhatsNewTitle { get; set; }

	public ModalityState ModalityState => ModalityState.Modal;

	public WhatsNew(string uri, string dialogTitle, string doNotShowAgainText, double viewWidth, double viewHeight, bool checkBoxChecked)
	{
		InitializeComponent();
		WhatsNewUri = uri;
		WhatsNewTitle = dialogTitle;
		((ContentControl)DoNotShowWhatsNewAgainBox).Content = doNotShowAgainText;
		((ToggleButton)DoNotShowWhatsNewAgainBox).IsChecked = checkBoxChecked;
		((FrameworkElement)WhatsNewView).Width = viewWidth;
		((FrameworkElement)WhatsNewView).Height = viewHeight;
		((ContentControl)CloseButton).Content = GeneralEditor.CloseButton;
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		_parentChildWindow.Title = WhatsNewTitle;
		_parentChildWindow.Closing += _parentChildWindow_Closing;
	}

	public void Connect(int connectionId, object target)
	{
	}

	private void _parentChildWindow_Closing(object sender, CancelEventArgs e)
	{
		if (!e.Cancel && ((ToggleButton)DoNotShowWhatsNewAgainBox).IsChecked.HasValue)
		{
			PreferencesManager.WhatsNewCheckBoxChecked = ((ToggleButton)DoNotShowWhatsNewAgainBox).IsChecked.Value;
		}
	}

	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		_parentChildWindow.Close();
	}

}
