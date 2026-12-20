namespace System.Windows.Input;

public interface IButtonCommandParameter
{
	bool ValueChanged { get; set; }

	bool IsChecked { get; set; }
}
