namespace NationalInstruments.LabVIEW.VI.Designer;

public abstract class BasePropertyCommandView : IPropertyCommandView
{
	private IPropertyCommand _command;

	public IPropertyCommand Command => _command;

	public abstract string MenuText { get; }

	public abstract bool IsChecked { get; }

	protected BasePropertyCommandView(IPropertyCommand command)
	{
		_command = command;
	}

	public abstract bool AppliesToProperty(PropertyCommandTarget target);

	public virtual void SetTarget(PropertyCommandTarget target)
	{
		_command.SetTarget(target);
	}
}
