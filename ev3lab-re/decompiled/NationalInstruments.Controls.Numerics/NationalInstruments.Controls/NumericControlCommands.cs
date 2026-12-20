using System.Collections.ObjectModel;
using System.Windows.Input;

namespace NationalInstruments.Controls;

public static class NumericControlCommands
{
	public const string KeyboardInteractionIdentifier = "Keyboard";

	private static readonly RoutedCommand _commitValueRoutedCommand = new RoutedCommand("CommitValue", typeof(NumericControlCommands));

	private static readonly RoutedCommand _cancelValueRoutedCommand = new RoutedCommand("CancelValue", typeof(NumericControlCommands));

	private static readonly RoutedCommand _incrementRoutedCommand = new RoutedCommand("Increment", typeof(NumericControlCommands));

	private static readonly RoutedCommand _decrementRoutedCommand = new RoutedCommand("Decrement", typeof(NumericControlCommands));

	internal static readonly ReadOnlyCollection<RoutedCommand> AllNumericControlCommands = new ReadOnlyCollection<RoutedCommand>(new RoutedCommand[4] { _commitValueRoutedCommand, _cancelValueRoutedCommand, _incrementRoutedCommand, _decrementRoutedCommand });

	internal static readonly System.Windows.Input.InputGesture DefaultCommitValueGesture = new KeyGesture(Key.Enter);

	internal static readonly System.Windows.Input.InputGesture DefaultCancelValueGesture = new KeyGesture(Key.Escape);

	internal static readonly System.Windows.Input.InputGesture DefaultIncrementGesture = new KeyGesture(Key.Up);

	internal static readonly System.Windows.Input.InputGesture DefaultDecrementGesture = new KeyGesture(Key.Down);

	public static RoutedCommand CommitValueCommand => _commitValueRoutedCommand;

	public static RoutedCommand CancelValueCommand => _cancelValueRoutedCommand;

	public static RoutedCommand IncrementCommand => _incrementRoutedCommand;

	public static RoutedCommand DecrementCommand => _decrementRoutedCommand;
}
