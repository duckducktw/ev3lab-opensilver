namespace NationalInstruments.SourceModel.PropertyEditing;

public interface IPropertyFilterPredicate
{
	bool MatchesPredicate(PropertyEntry entry);
}
