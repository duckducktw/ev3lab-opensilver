namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

public interface IDebugTarget
{
	IDebugVI GetDebugVI(IDeployedPackage deployedPackage);

	IDebugVI GetDebugVI(IExecutionVI vi);
}
