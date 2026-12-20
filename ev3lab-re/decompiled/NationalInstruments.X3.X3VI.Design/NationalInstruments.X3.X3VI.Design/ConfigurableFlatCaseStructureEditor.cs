using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.X3.X3VI.Design;

public class ConfigurableFlatCaseStructureEditor : StructureEditor
{
	private NestedDiagram _selectedDiagram;

	public ConfigurableFlatCaseStructure ConfigurableFlatCaseStructure => (ConfigurableFlatCaseStructure)Element;

	public NestedDiagram SelectedDiagram
	{
		get
		{
			return _selectedDiagram;
		}
		set
		{
			if (_selectedDiagram != value)
			{
				_selectedDiagram = value;
				NotifyPropertyChanged("SelectedDiagram");
			}
		}
	}

	public ConfigurableFlatCaseStructureEditor(ConfigurableFlatCaseStructure model)
		: base(model)
	{
	}
}
