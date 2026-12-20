namespace NationalInstruments.SourceModel.Modeling;

public class PropertyChange<T, TValue>
{
	private T _targetElement;

	private TValue _oldValue;

	private TValue _newValue;

	public T TargetElement => _targetElement;

	public TValue OldValue => _oldValue;

	public TValue NewValue => _newValue;

	public PropertyChange(T targetElement, TValue oldValue, TValue newValue)
	{
		_targetElement = targetElement;
		_oldValue = oldValue;
		_newValue = newValue;
	}
}
