using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ShowHideRibbonGroupDataModel
{
	private PropertyIdentifierDataModel _dataModel;

	private string _displayName;

	public PropertyIdentifierDataModel DataModel => _dataModel;

	public string DisplayName => _displayName;

	public ShowHideRibbonGroupDataModel(PropertyIdentifierDataModel dataModel, string displayName)
	{
		_displayName = displayName;
		_dataModel = dataModel;
	}
}
