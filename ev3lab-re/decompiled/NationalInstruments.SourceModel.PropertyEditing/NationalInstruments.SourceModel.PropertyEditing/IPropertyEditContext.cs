namespace NationalInstruments.SourceModel.PropertyEditing;

public interface IPropertyEditContext
{
	void BeginEdit();

	void Commit();

	void Cancel();

	void Rollback();

	bool CanBatch(IPropertyEdit edit);
}
