using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

public class X3DataContext : IDataContext
{
	public string Name => "X3 Fake Panel";

	public void FireDataContextChangedEvents()
	{
	}
}
