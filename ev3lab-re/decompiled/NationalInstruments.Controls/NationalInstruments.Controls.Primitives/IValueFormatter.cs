namespace NationalInstruments.Controls.Primitives;

public interface IValueFormatter
{
	string Format<TData>(TData value, ValuePresenterArgs args);
}
