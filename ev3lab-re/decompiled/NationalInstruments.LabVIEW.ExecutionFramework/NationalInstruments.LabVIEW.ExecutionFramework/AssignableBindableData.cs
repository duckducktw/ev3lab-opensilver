namespace NationalInstruments.LabVIEW.ExecutionFramework;

public class AssignableBindableData<T> : NonAtomicBindableData<T>
{
	protected override void AssignmentHelper(ref T destination, T source)
	{
		destination = source;
	}
}
