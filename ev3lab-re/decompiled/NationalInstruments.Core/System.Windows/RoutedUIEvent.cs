namespace System.Windows;

public class RoutedUIEvent
{
	private RoutingStrategy _strategy;

	private string _name;

	private Type _delegateType;

	private Type _ownerType;

	public RoutingStrategy RoutingStrategy => _strategy;

	public string Name => _name;

	public RoutedUIEvent(string name, RoutingStrategy strategy, Type delegateType, Type ownerType)
	{
		_name = name;
		_strategy = strategy;
		_delegateType = delegateType;
		_ownerType = ownerType;
	}
}
