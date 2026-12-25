using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.Plugins;

public partial class ConfirmOverwriteDialog : ChildWindow
{
	public static readonly DependencyProperty ResponseProperty = DependencyProperty.Register("Response", typeof(string), typeof(ConfirmOverwriteDialog), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(ConfirmOverwriteDialog), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty OkTextProperty = DependencyProperty.Register("OkText", typeof(string), typeof(ConfirmOverwriteDialog), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty CancelTextProperty = DependencyProperty.Register("CancelText", typeof(string), typeof(ConfirmOverwriteDialog), new PropertyMetadata((object)string.Empty));

	public string Response
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(ResponseProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ResponseProperty, (object)value);
		}
	}

	public string Message
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(MessageProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(MessageProperty, (object)value);
		}
	}

	public string OkText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(OkTextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(OkTextProperty, (object)value);
		}
	}

	public string CancelText
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(CancelTextProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CancelTextProperty, (object)value);
		}
	}

	public ConfirmOverwriteDialog(string localizationResource)
	{
		InitializeComponent();
		((ChildWindow)this).Title = PluginHost.Environment.GetLocalizedString(localizationResource, "ConfirmFileOverwriteDialogTitle");
		Message = PluginHost.Environment.GetLocalizedString(localizationResource, "ConfirmFileOverwriteDialogPrompt");
		OkText = PluginHost.Environment.GetLocalizedString(localizationResource, "ConfirmFileOverwriteDialogOk");
		CancelText = PluginHost.Environment.GetLocalizedString(localizationResource, "ConfirmFileOverwriteDialogCancel");
	}

	public void ShowDialog(Action<bool> complete)
	{
		((ChildWindow)this).Closed += (object param0, EventArgs param1) =>
		{
			complete(((ChildWindow)this).DialogResult ?? false);
		};
		((ChildWindow)this).Show();
	}

	private void OKButton_Click(object sender, RoutedEventArgs e)
	{
		((ChildWindow)this).DialogResult = true;
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e)
	{
		((ChildWindow)this).DialogResult = false;
	}

	static ConfirmOverwriteDialog()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
	}
}
