using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Input;

namespace NationalInstruments.ShellControls;

public static class CommandHelpers
{
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO - I don't know why this has to be this way")]
	public static void ConnectToUIElement(UIElement element, CommandBindingCollection commands, InputBindingCollection inputs)
	{
		if (commands != null)
		{
			element.GetCommandBindings().AddRange(commands);
		}
		if (inputs != null)
		{
			element.GetInputBindings().AddRange(inputs);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO - I don't know why this has to be this way")]
	public static void DisconnectFromUIElement(UIElement element, CommandBindingCollection commands, InputBindingCollection inputs)
	{
		if (element == null)
		{
			return;
		}
		if (commands != null && element.GetCommandBindings() != null)
		{
			foreach (CommandBinding command in commands)
			{
				element.GetCommandBindings().Remove(command);
			}
		}
		if (inputs == null || element.GetInputBindings() == null)
		{
			return;
		}
		foreach (InputBinding input in inputs)
		{
			element.GetInputBindings().Remove(input);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Noop", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public static void HandleNoop(object sender, ExecutedRoutedEventArgs e)
	{
	}
}
