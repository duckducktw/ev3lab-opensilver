namespace NationalInstruments.LabVIEW.VI.Design;

public enum CreateSubVIFromSelectionResult
{
	Success,
	SuccessButCodeNotReplacedWithMethodCall,
	OperationCanceledByUser,
	EmptySelectionError,
	CommonDiagramNotFoundError
}
