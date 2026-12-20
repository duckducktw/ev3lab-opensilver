using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Core.Platform;

namespace NationalInstruments.Shell;

public partial class AssertionFailedDialog : BaseWindow
{
	private Action<DebugAssertResult> _displayComplete;

	private DebugAssertResult _assertResult;




	public AssertionFailedDialog(string message, Action<DebugAssertResult> displayComplete)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected Obj, but got Unknown
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		Paragraph val = new Paragraph();
		InlineCollection inlines = val.Inlines;
		Run val2 = new Run();
		val2.Text = message;
		((PresentationFrameworkCollection<Inline>)(object)inlines).Add((Inline)(object)val2);
		_assertTextBox.TextWrapping = (TextWrapping)2;
		((PresentationFrameworkCollection<Block>)(object)_assertTextBox.Blocks).Add((Block)(object)val);
		_assertResult = DebugAssertResult.Continue;
		_displayComplete = displayComplete;
	}

	public void ShowModal(DependencyObject reference)
	{
		ShowModal(reference, (BaseWindow window, object o) =>
		{
			if (_displayComplete != null)
			{
				_displayComplete(_assertResult);
			}
		}, null);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnContinue(object sender, RoutedEventArgs e)
	{
		_assertResult = DebugAssertResult.Continue;
		Close();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnAbort(object sender, RoutedEventArgs e)
	{
		_assertResult = DebugAssertResult.Abort;
		Close();
	}

}
