using Expression.Samples.Interactivity.DataHelpers;

namespace Expression.Samples.Interactivity;

public class DataStateSwitchCase
{
	public object Value { get; set; }

	public string State { get; set; }

	public bool IsValid(object targetValue)
	{
		if (targetValue == null || Value == null)
		{
			return object.Equals(targetValue, Value);
		}
		ConverterHelper.ConvertToType(Value, targetValue.GetType());
		return object.Equals(targetValue, ConverterHelper.ConvertToType(Value, targetValue.GetType()));
	}
}
