namespace NationalInstruments.SourceModel.PropertyEditing;

public interface IPropertyFilterTarget
{
	bool MatchesFilter { get; }

	void ApplyFilter(IPropertyFilter filter);
}
