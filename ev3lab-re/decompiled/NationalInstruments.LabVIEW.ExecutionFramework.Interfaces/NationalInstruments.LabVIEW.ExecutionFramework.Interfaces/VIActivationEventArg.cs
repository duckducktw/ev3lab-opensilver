using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

[SuppressMessage("Microsoft.Naming", "CA1710:IdentifiersShouldHaveCorrectSuffix", Justification = "TODO")]
public class VIActivationEventArg : ExecutionEventArgs
{
	public bool Activated { get; private set; }

	public string SourceVIName { get; private set; }

	public VIActivationEventArg(IExecutionTarget target, string viName, bool activated)
		: base(target)
	{
		SourceVIName = viName;
		Activated = activated;
	}
}
