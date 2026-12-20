using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.Base.View;

public partial class MessageDialog : UserControl, IToolChildWindowContent
{
	private ToolChildWindow _parentChildWindow;

	private DialogType _dialogType;

	private string _dialogTitle;

	private Action _action0;

	private Action _action1;

	private Action _action2;

	private Action _closeAction;

	private bool _callbackAlreadyChosen;

	private Action<string> _action0String;

	private string _filterRegexPattern;

	private int _stringMaxLength;












	public ModalityState ModalityState => ModalityState.SuperModal;

	public MessageDialog()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += MessageDialog_Loaded;
	}

	private void MessageDialog_Loaded(object sender, RoutedEventArgs e)
	{
		if (_dialogType == DialogType.StringPrompt)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				((Control)_inputTextBox).Focus();
			}));
		}
	}

	public void SetupContent(ToolChildWindow toolChildWindow)
	{
		_parentChildWindow = toolChildWindow;
		_parentChildWindow.Title = _dialogTitle ?? string.Empty;
	}

	public void OnImportsSatisfied()
	{
	}

	public static void ShowMessage(string message)
	{
		ShowMessage(message, GeneralEditor.OkButton, null, null, null, null, null, null);
	}

	public static void ShowMessage(string message, string button0Text, Action action0)
	{
		ShowMessage(message, button0Text, action0, null, null, null, null, action0);
	}

	public static void ShowMessage(string message, string button0Text, Action action0, string button1Text, Action action1, Action closeAction)
	{
		ShowMessage(message, button0Text, action0, button1Text, action1, null, null, closeAction);
	}

	public static void ShowMessage(string message, string button0Text, Action action0, string button1Text, Action action1, string button2Text, Action action2, Action closeAction)
	{
		SetupAndShowError(DialogType.Message, message, null, button0Text, action0, button1Text, action1, button2Text, action2, closeAction, null, null, null, -1, null, null, null);
	}

	public static void ShowMessage(UIElement content)
	{
		SetupAndShowError(DialogType.Message, null, content, GeneralEditor.OkButton, null, null, null, null, null, null, null, null, null, -1, null, null, null);
	}

	public static void ShowWarning(string message)
	{
		ShowWarning(message, GeneralEditor.OkButton, null, null, null, null, null, null);
	}

	public static void ShowWarning(string message, string button0Text, Action action0)
	{
		ShowWarning(message, button0Text, action0, null, null, null, null, action0);
	}

	public static void ShowWarning(string message, string button0Text, Action action0, string button1Text, Action action1, Action closeAction)
	{
		ShowWarning(message, button0Text, action0, button1Text, action1, null, null, closeAction);
	}

	public static void ShowWarning(string message, string button0Text, Action action0, string button1Text, Action action1, string button2Text, Action action2, Action closeAction)
	{
		SetupAndShowError(DialogType.Warning, message, null, button0Text, action0, button1Text, action1, button2Text, action2, closeAction, null, null, null, -1, null, null, null);
	}

	public static void ShowWarning(UIElement content)
	{
		SetupAndShowError(DialogType.Warning, null, content, GeneralEditor.OkButton, null, null, null, null, null, null, null, null, null, -1, null, null, null);
	}

	public static void ShowError(string message)
	{
		ShowError(message, GeneralEditor.OkButton, null, null, null, null, null, null);
	}

	public static void ShowError(string message, string button0Text, Action action0)
	{
		ShowError(message, button0Text, action0, null, null, null, null, action0);
	}

	public static void ShowError(string message, string button0Text, Action action0, string button1Text, Action action1, Action closeAction)
	{
		ShowError(message, button0Text, action0, button1Text, action1, null, null, closeAction);
	}

	public static void ShowError(UIElement content)
	{
		SetupAndShowError(DialogType.Error, null, content, GeneralEditor.OkButton, null, null, null, null, null, null, null, null, null, -1, null, null, null);
	}

	public static void ShowError(string message, string button0Text, Action action0, string button1Text, Action action1, string button2Text, Action action2, Action closeAction)
	{
		SetupAndShowError(DialogType.Error, message, null, button0Text, action0, button1Text, action1, button2Text, action2, closeAction, null, null, null, -1, null, null, null);
	}

	public static void ShowStringPrompt(string message, string button0Text, Action<string> action0String, Action closeAndCancelAction, string filterRegexPattern, string regexValidationErrorMessage, int stringMaxLength, string dialogTitle, string watermarkText, DialogType? overrideIconType)
	{
		SetupAndShowError(DialogType.StringPrompt, message, null, button0Text, null, GeneralEditor.CancelButton, closeAndCancelAction, null, null, closeAndCancelAction, action0String, filterRegexPattern, regexValidationErrorMessage, stringMaxLength, dialogTitle, watermarkText, overrideIconType);
	}

	private static void SetupAndShowError(DialogType dialogType, string message, UIElement content, string button0Text, Action action0, string button1Text, Action action1, string button2Text, Action action2, Action closeAction, Action<string> action0String, string filterRegexPattern, string regexValidationErrorMessage, int stringMaxLength, string dialogTitle, string watermarkText, DialogType? overrideIconType)
	{
		ToolChildWindow toolChildWindow = new ToolChildWindow();
		MessageDialog messageDialog = new MessageDialog();
		toolChildWindow.OnClosedAction = () =>
		{
			messageDialog.OnClosed();
		};
		messageDialog.ShowErrorInternal(dialogType, message, content, button0Text, action0, button1Text, action1, button2Text, action2, closeAction, action0String, filterRegexPattern, regexValidationErrorMessage, stringMaxLength, dialogTitle, watermarkText, overrideIconType);
		toolChildWindow.ShowAndInitWindow(messageDialog);
	}

	private void ShowErrorInternal(DialogType dialogType, string message, UIElement content, string button0Text, Action action0, string button1Text, Action action1, string button2Text, Action action2, Action closeAction, Action<string> action0String, string filterRegexPattern, string regexValidationErrorMessage, int stringMaxLength, string dialogTitle, string watermarkText, DialogType? overrideIconType)
	{
		_dialogType = dialogType;
		if (dialogType == DialogType.StringPrompt)
		{
			if (overrideIconType.HasValue)
			{
				_statusImage.Source = (ImageSource)(object)GetIcon(overrideIconType.Value);
			}
			else
			{
				_statusImage.Source = (ImageSource)(object)GetIcon(DialogType.StringPrompt);
			}
			((UIElement)_inputTextBoxGrid).Visibility = (Visibility)0;
			((Control)_status0Button).IsEnabled = false;
		}
		else
		{
			_statusImage.Source = (ImageSource)(object)GetIcon(dialogType);
		}
		((UIElement)_status0Button).Visibility = (Visibility)1;
		((UIElement)_status1Button).Visibility = (Visibility)1;
		((UIElement)_status2Button).Visibility = (Visibility)1;
		if (message != null)
		{
			_messageTextBox.Text = "MD:" + message;
		}
		else
		{
			// DEBUG: show where an empty-message dialog comes from
			_messageTextBox.Text = "NULLMESSAGE STACK: " + Environment.StackTrace;
		}
		if (message != null && message.Length == 0)
		{
			string[] frames = Environment.StackTrace.Split(new char[1] { '\n' });
			string callers = "";
			int count = 0;
			foreach (string frame in frames)
			{
				if (frame.Contains("NationalInstruments") && !frame.Contains("MessageDialog"))
				{
					callers = frame.Trim() + " <= " + callers;
					count++;
					if (count >= 5)
					{
						break;
					}
				}
			}
			_messageTextBox.Text = "EMPTYMSG CALLERS: " + callers + " || " + Environment.StackTrace;
		}
		if (content != null)
		{
			((UIElement)_messageTextBox).Visibility = (Visibility)1;
			((UIElement)_wrappingGrid).Visibility = (Visibility)0;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_wrappingGrid).Children).Add(content);
		}
		if (!string.IsNullOrEmpty(button0Text))
		{
			((ContentControl)_status0Button).Content = button0Text;
			((UIElement)_status0Button).Visibility = (Visibility)0;
		}
		if (!string.IsNullOrEmpty(button1Text))
		{
			((ContentControl)_status1Button).Content = button1Text;
			((UIElement)_status1Button).Visibility = (Visibility)0;
		}
		if (!string.IsNullOrEmpty(button2Text))
		{
			((ContentControl)_status2Button).Content = button2Text;
			((UIElement)_status2Button).Visibility = (Visibility)0;
		}
		_action0 = action0;
		_action1 = action1;
		_action2 = action2;
		_closeAction = closeAction;
		_action0String = action0String;
		_filterRegexPattern = filterRegexPattern;
		_inputTextBox.ValidationMessage = regexValidationErrorMessage;
		_stringMaxLength = stringMaxLength;
		if (stringMaxLength > 0)
		{
			((TextBox)_inputTextBox).MaxLength = stringMaxLength;
		}
		_dialogTitle = dialogTitle;
		_inputTextBox.WatermarkText = watermarkText;
	}

	private BitmapImage GetIcon(DialogType dialogType)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Expected Obj, but got Unknown
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		BitmapImage result = null;
		switch (dialogType)
		{
		case DialogType.Message:
			result = new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/Resources/info-icon.png", UriKind.Relative));
			break;
		case DialogType.Warning:
			result = new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/Resources/warning-icon.png", UriKind.Relative));
			break;
		case DialogType.Error:
			result = new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/Resources/error-icon.png", UriKind.Relative));
			break;
		case DialogType.StringPrompt:
			result = new BitmapImage(new Uri("/NationalInstruments.X3.X3VI.Design;component/Resources/question-icon.png", UriKind.Relative));
			break;
		}
		return result;
	}

	private void CollapseAll()
	{
		((UIElement)_statusGrid).Visibility = (Visibility)1;
	}

	private void Button0_Click(object sender, RoutedEventArgs e)
	{
		Button0();
	}

	private void Button0()
	{
		if (!_callbackAlreadyChosen)
		{
			_callbackAlreadyChosen = true;
			Close();
			if (_action0 != null)
			{
				_action0();
			}
			if (_action0String != null)
			{
				_action0String(((TextBox)_inputTextBox).Text);
			}
		}
	}

	private void Button1_Click(object sender, RoutedEventArgs e)
	{
		if (!_callbackAlreadyChosen)
		{
			_callbackAlreadyChosen = true;
			Close();
			if (_action1 != null)
			{
				_action1();
			}
		}
	}

	private void Button2_Click(object sender, RoutedEventArgs e)
	{
		if (!_callbackAlreadyChosen)
		{
			_callbackAlreadyChosen = true;
			Close();
			if (_action2 != null)
			{
				_action2();
			}
		}
	}

	private void OnClosed()
	{
		if (!_callbackAlreadyChosen)
		{
			_callbackAlreadyChosen = true;
			Close();
			if (_closeAction != null)
			{
				_closeAction();
			}
		}
	}

	private void Close()
	{
		_parentChildWindow.Close();
	}

	private void _inputTextBox_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (_stringMaxLength > 0 && ((TextBox)_inputTextBox).Text.Length > _stringMaxLength)
		{
			int selectionStart = ((TextBox)_inputTextBox).SelectionStart;
			((TextBox)_inputTextBox).Text = ((TextBox)_inputTextBox).Text.Substring(0, _stringMaxLength);
			((TextBox)_inputTextBox).SelectionStart = selectionStart;
		}
		string text = ((((TextBox)_inputTextBox).Text == null) ? null : ((TextBox)_inputTextBox).Text.Trim());
		if (string.IsNullOrEmpty(text))
		{
			((Control)_status0Button).IsEnabled = false;
		}
		else if (Regex.IsMatch(text, _filterRegexPattern))
		{
			_inputTextBox.ShowValidationMessage();
			((Control)_status0Button).IsEnabled = false;
		}
		else
		{
			_inputTextBox.HideValidationMessage();
			((Control)_status0Button).IsEnabled = true;
		}
	}

	private void _inputTextBox_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (e.Key == System.Windows.Input.Key.Enter && ((Control)_status0Button).IsEnabled)
		{
			Button0();
		}
	}

}
