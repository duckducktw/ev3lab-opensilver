namespace NationalInstruments.ShellControls;

public interface ICheckableCommandParameter
{
	object Parameter { get; set; }

	bool IsChecked { get; set; }
}
