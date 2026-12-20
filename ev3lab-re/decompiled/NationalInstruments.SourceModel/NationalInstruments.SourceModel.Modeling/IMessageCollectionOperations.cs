namespace NationalInstruments.SourceModel.Modeling;

public interface IMessageCollectionOperations
{
	void ClearByCode(int code);

	void ClearByCategory(string category);
}
