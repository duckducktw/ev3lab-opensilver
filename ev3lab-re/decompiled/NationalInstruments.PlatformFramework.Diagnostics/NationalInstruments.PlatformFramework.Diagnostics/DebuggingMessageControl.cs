using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace NationalInstruments.PlatformFramework.Diagnostics;

public partial class DebuggingMessageControl : UserControl, IPartImportsSatisfiedNotification
{
	public const string ContractName = "NationalInstruments.PlatformFramework.Diagnostics.Debugging.ToolWindow";





	[ImportMany("NationalInstruments.PlatformFramework.Diagnostics.Debugging.ToolWindow")]
	public IEnumerable<UIElement> DebuggingMessageProviders { get; set; }

	public DebuggingMessageControl()
	{
		InitializeComponent();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void Grid_MouseEnter(object sender, MouseEventArgs e)
	{
		object obj = ((FrameworkElement)_rootElement).Resources[(object)"_showAnimation"];
		Storyboard val = (Storyboard)((obj is Storyboard) ? obj : null);
		val.Begin();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void Grid_MouseLeave(object sender, MouseEventArgs e)
	{
		object obj = ((FrameworkElement)_rootElement).Resources[(object)"_hideAnimation"];
		Storyboard val = (Storyboard)((obj is Storyboard) ? obj : null);
		val.Begin();
	}

	public void OnImportsSatisfied()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		_generalOperation.DebuggingMessageLogger.Clear();
		foreach (UIElement debuggingMessageProvider in DebuggingMessageProviders)
		{
			UIElementCollection children = ((Panel)_content).Children;
			Grid val = new Grid();
			((FrameworkElement)val).Height = 1.0;
			((Panel)val).Background = (Brush)(object)Brushes.Black;
			((PresentationFrameworkCollection<UIElement>)(object)children).Add((UIElement)(object)val);
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)_content).Children).Add(debuggingMessageProvider);
			if (debuggingMessageProvider is IProvideDebuggingMessage item)
			{
				_generalOperation.DebuggingMessageLogger.Add(item);
			}
		}
	}

}
