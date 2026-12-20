using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Security;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;

namespace NationalInstruments.Shell;

public partial class AppErrorReportDialog : BaseWindow
{







	public AppErrorReportDialog(string reportHeader, string reportTitle)
	{
		InitializeComponent();
		Title = reportTitle;
		_reportHeader.Text = reportHeader;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void CloseButton_Click(object sender, RoutedEventArgs e)
	{
		Close();
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Shell.BooleanToVisibilityConverter", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "NationalInstruments.Core.ValueConverters.BooleanToVisibilityConverter", Justification = "TODO")]
	public static void AppErrorReporter(Exception exception)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		AppErrorReportDialog appErrorReportDialog = new AppErrorReportDialog(DebugSupport.GetErrorReportHeader(exception), DebugSupport.GetErrorReportTitle(exception));
		new BooleanToVisibilityConverter();
		Paragraph val = new Paragraph();
		InlineCollection inlines = val.Inlines;
		Run val2 = new Run();
		val2.Text = DebugSupport.GetErrorReportDetail(exception);
		((PresentationFrameworkCollection<Inline>)(object)inlines).Add((Inline)(object)val2);
		appErrorReportDialog.SetErrorDetailText(val);
		appErrorReportDialog.ShowModal(null, null, null);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void CopyButton_Click(object sender, RoutedEventArgs e)
	{
		CopyExceptionTextToClipboard();
	}

	internal void CopyExceptionTextToClipboard()
	{
		TextPointer start = _exceptionText.Selection.Start;
		TextPointer end = _exceptionText.Selection.End;
		bool flag = _exceptionText.Selection.Text.Length == 0;
		if (flag)
		{
			_exceptionText.SelectAll();
		}
		try
		{
			Clipboard.SetText(_exceptionText.Selection.Text);
		}
		catch (SecurityException)
		{
		}
		if (flag)
		{
			_exceptionText.Selection.Select(start, end);
		}
	}

	internal void SetErrorDetailText(Paragraph errorText)
	{
		((PresentationFrameworkCollection<Block>)(object)_exceptionText.Blocks).Add((Block)(object)errorText);
	}

}
