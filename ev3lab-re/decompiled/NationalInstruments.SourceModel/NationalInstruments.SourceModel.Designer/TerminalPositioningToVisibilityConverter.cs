using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class TerminalPositioningToVisibilityConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		TerminalVisualPositioning terminalVisualPositioning = TerminalVisualPositioning.LeftOf;
		terminalVisualPositioning = ((!(value is WireableTerminal terminal)) ? ((TerminalVisualPositioning)value) : WiringTerminalAdorner.DeterminePositioning(terminal));
		TerminalVisualPositioning terminalVisualPositioning2 = TerminalVisualPositioning.LeftOf;
		if (parameter != null)
		{
			terminalVisualPositioning2 = (TerminalVisualPositioning)Enum.Parse(typeof(TerminalVisualPositioning), (string)parameter, ignoreCase: true);
		}
		if (terminalVisualPositioning == terminalVisualPositioning2)
		{
			return (object)(Visibility)0;
		}
		return (object)(Visibility)1;
	}

	public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
