using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class ProjectVariableViewModel : ProjectPropertiesViewModel
{
	private string _name;

	public X3Type Type { get; private set; }

	public override string Name => _name;

	public ProjectVariableViewModel(string variableName, X3Type type)
	{
		_name = variableName;
		Type = type;
	}
}
