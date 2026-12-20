using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.Core;

public static class NIMessageBox
{
	public static NIMessageBoxModes Mode { get; set; }

	public static string LastMessage { get; set; }

	public static MessageBoxResult Result
	{
		[CompilerGenerated]
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	static NIMessageBox()
	{
		Mode = NIMessageBoxModes.Standard;
		Result = (MessageBoxResult)0;
	}

	public static MessageBoxResult Show(string messageBoxText)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return Show(messageBoxText, string.Empty, (MessageBoxButton)0);
	}

	public static MessageBoxResult Show(string messageBoxText, string caption)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		return Show(messageBoxText, caption, (MessageBoxButton)0);
	}

	public static MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		return Show(messageBoxText, caption, button, justLogTheMessage: false);
	}

	public static MessageBoxResult Show(string messageBoxText, string caption, MessageBoxButton button, bool justLogTheMessage)
	{
		if (justLogTheMessage)
		{
			X3Log.DebugLog.WriteLine("MessageBox: " + messageBoxText);
			return (MessageBoxResult)1;
		}
		LastMessage = messageBoxText;
		if (Application.Current.RootVisual is IShowX3Dialog)
		{
			IShowX3Dialog showX3Dialog = (IShowX3Dialog)Application.Current.RootVisual;
			showX3Dialog.ShowErrorDialog(ErrorType.GenericError);
		}
		if (Application.Current.RootVisual is IDebugAssertLog)
		{
			IDebugAssertLog debugAssertLog = (IDebugAssertLog)Application.Current.RootVisual;
			debugAssertLog.DebugLogAssert(assertion: false, "NIMessageBox: " + messageBoxText + Environment.NewLine + caption);
		}
		return (MessageBoxResult)1;
	}

	private static void ThrowShowInAssertException()
	{
		StackTrace stackTrace = new StackTrace();
		throw new InvalidOperationException("NIMessageBox.Show() called in Assert mode:\n" + stackTrace.ToString());
	}
}
