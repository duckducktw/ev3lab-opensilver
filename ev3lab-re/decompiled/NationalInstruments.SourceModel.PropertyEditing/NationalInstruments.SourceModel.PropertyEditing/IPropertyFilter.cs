namespace NationalInstruments.SourceModel.PropertyEditing;

public interface IPropertyFilter
{
	bool Match(PropertyEntry target);
}
