using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.X3.Plugins;

public partial class AddToProjectDialog : ChildWindow
{
	public static readonly DependencyProperty ResponseProperty = DependencyProperty.Register("Response", typeof(string), typeof(AddToProjectDialog), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty MessageProperty = DependencyProperty.Register("Message", typeof(string), typeof(AddToProjectDialog), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty OkTextProperty = DependencyProperty.Register("OkText", typeof(string), typeof(AddToProjectDialog), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty CancelTextProperty = DependencyProperty.Register("CancelText", typeof(string), typeof(AddToProjectDialog), new PropertyMetadata((object)string.Empty));

	private readonly string localizationResource;

	private string extension;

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

	public AddToProjectDialog(string localizationResource, string extension)
	{
		this.extension = extension;
		this.localizationResource = localizationResource;
		InitializeComponent();
		((Control)OKButton).IsEnabled = false;
		ResponseBox.MaxLength = PluginHost.Environment.MaxFileNameLength - 4;
		((ChildWindow)this).Title = PluginHost.Environment.GetLocalizedString(localizationResource, "SaveDialogTitle");
		Message = PluginHost.Environment.GetLocalizedString(localizationResource, "SaveDialogPrompt");
		OkText = PluginHost.Environment.GetLocalizedString(localizationResource, "SaveDialogOk");
		CancelText = PluginHost.Environment.GetLocalizedString(localizationResource, "SaveDialogCancel");
		ErrorMessage.Text = string.Format(PluginHost.Environment.GetLocalizedString(localizationResource, "StringValidationFileName"), PluginHost.Environment.FileNameAllowedCharacters);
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
		if (!PluginHost.Environment.IsFileNameForProjectUnique(ResponseBox.Text + extension))
		{
			new ConfirmOverwriteDialog(localizationResource).ShowDialog((bool result) =>
			{
				if (result)
				{
					((ChildWindow)this).DialogResult = true;
				}
			});
		}
		else
		{
			((ChildWindow)this).DialogResult = true;
		}
	}

	private void CancelButton_Click(object sender, RoutedEventArgs e)
	{
		((ChildWindow)this).DialogResult = false;
	}

	private void TextBox_OnTextChanged(object sender, TextChangedEventArgs e)
	{
		Regex regex = new Regex(PluginHost.Environment.FileNameRegexPattern);
		bool flag = regex.IsMatch(ResponseBox.Text + extension);
		bool flag2 = PluginHost.Environment.IsFileNameForProjectValidCharacters(ResponseBox.Text + extension);
		((UIElement)ErrorMessage).Visibility = (Visibility)((flag && flag2) ? 1 : 0);
		((Control)OKButton).IsEnabled = !string.IsNullOrWhiteSpace(ResponseBox.Text) && flag && flag2;
	}

	static AddToProjectDialog()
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
