using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public sealed class DataItemBinding
{
	public DataItem DataItem { get; private set; }

	public XamlElement ControlModel { get; private set; }

	public PropertyIdentifier Property { get; private set; }

	public DataItemBinding(DataItem dataItem, XamlElement controlModel, PropertyIdentifier property)
	{
		DataItem = dataItem;
		ControlModel = controlModel;
		Property = property;
	}
}
