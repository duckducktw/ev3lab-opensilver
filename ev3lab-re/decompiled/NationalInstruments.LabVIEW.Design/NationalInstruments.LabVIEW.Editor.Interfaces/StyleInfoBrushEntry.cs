using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.Editor.Interfaces;

public class StyleInfoBrushEntry
{
	public PropertyIdentifier Id { get; set; }

	public string Name { get; set; }

	public StyleInfoBrushEntry(PropertyIdentifier id, string name)
	{
		Name = name;
		Id = id;
	}
}
