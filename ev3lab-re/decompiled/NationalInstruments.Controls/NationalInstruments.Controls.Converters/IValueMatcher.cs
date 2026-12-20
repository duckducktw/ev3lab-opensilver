namespace NationalInstruments.Controls.Converters;

public interface IValueMatcher
{
	bool IsMatch(object value, object target);
}
