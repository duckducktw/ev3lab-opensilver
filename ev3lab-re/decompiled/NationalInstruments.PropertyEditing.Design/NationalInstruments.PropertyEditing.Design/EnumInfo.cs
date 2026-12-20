namespace NationalInstruments.PropertyEditing.Design;

public class EnumInfo
{
	private string _name;

	private object _value;

	public object Value => _value;

	public string Name => _name;

	public EnumInfo(string name, object value)
	{
		_name = name;
		_value = value;
	}
}
