namespace NationalInstruments.Controls.Internal;

internal interface INumericControlInteractorTarget
{
	bool IsReadOnly { get; }

	NumericControlInteractor Interactor { get; }

	void CommitValueChange();

	void CancelValueChange();

	void DoMultipleIncrement(int multiple);
}
