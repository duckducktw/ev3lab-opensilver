namespace NationalInstruments.Controls.Internal;

internal struct AddDataInfo(int actualStartIndex, int previousIndex, int addCount, int updatedCount)
{
	private readonly int _previousIndex = previousIndex;

	private readonly int _addCount = addCount;

	private readonly int _updatedCount = updatedCount;

	private readonly int _actualStartIndex = actualStartIndex;

	public int ActualStartIndex => _actualStartIndex;

	public int PreviousIndex => _previousIndex;

	public int AddCount => _addCount;

	public int UpdatedCount => _updatedCount;
}
