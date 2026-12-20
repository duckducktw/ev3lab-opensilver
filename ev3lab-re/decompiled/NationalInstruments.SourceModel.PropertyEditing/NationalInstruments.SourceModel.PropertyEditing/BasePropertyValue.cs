namespace NationalInstruments.SourceModel.PropertyEditing;

public class BasePropertyValue : PropertyValue
{
	private object _value;

	private PropertyValueSource _valueSource;

	public override bool IsMixed => false;

	public override PropertyValueSource PropertyValueSource => _valueSource;

	public override bool IsCollection => false;

	public override PropertyValueCollection Collection => null;

	public BasePropertyValue(PropertyEntry parent, object value, PropertyValueSource valueSource)
		: base(parent)
	{
		_value = value;
		_valueSource = valueSource;
	}

	protected override object GetValueCore()
	{
		return _value;
	}

	protected override void SetValueCore(object value)
	{
		_value = value;
	}
}
