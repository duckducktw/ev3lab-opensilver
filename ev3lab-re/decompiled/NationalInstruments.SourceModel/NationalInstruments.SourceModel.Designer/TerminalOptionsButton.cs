using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public partial class TerminalOptionsButton : UserControl
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private WireableTerminal _terminal;





	public TerminalOptionsButton()
	{
		InitializeComponent();
	}

	public void SetTerminal(WireableTerminal terminal, TerminalVisualPositioning positioning)
	{
		_terminal = terminal;
		switch (positioning)
		{
		case TerminalVisualPositioning.Above:
			((FrameworkElement)this).Width = 16.0;
			((FrameworkElement)this).Height = 22.0;
			((FrameworkElement)_buttonRegion).VerticalAlignment = (VerticalAlignment)0;
			break;
		case TerminalVisualPositioning.Below:
			((FrameworkElement)this).Width = 16.0;
			((FrameworkElement)this).Height = 22.0;
			((FrameworkElement)_buttonRegion).VerticalAlignment = (VerticalAlignment)2;
			break;
		case TerminalVisualPositioning.LeftOf:
			((FrameworkElement)_buttonRegion).HorizontalAlignment = (HorizontalAlignment)0;
			break;
		case TerminalVisualPositioning.RightOf:
			((FrameworkElement)_buttonRegion).HorizontalAlignment = (HorizontalAlignment)2;
			break;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void HandleButtonRegionMouseEnter(object sender, MouseEventArgs e)
	{
		((Shape)_buttonArrow).Fill = (Brush)(object)Brushes.Orange;
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void HandleButtonRegionMouseLeave(object sender, MouseEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		((Shape)_buttonArrow).Fill = (Brush)new SolidColorBrush(Color.FromArgb(byte.MaxValue, (byte)170, (byte)170, (byte)170));
	}

}
