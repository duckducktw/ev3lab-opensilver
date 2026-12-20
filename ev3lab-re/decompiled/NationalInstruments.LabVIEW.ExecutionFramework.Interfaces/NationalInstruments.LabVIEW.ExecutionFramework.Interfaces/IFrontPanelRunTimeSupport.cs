using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "RunTime", Justification = "TODO")]
public interface IFrontPanelRunTimeSupport
{
	void SetProperty(string name, object value);

	object GetProperty(string name);

	object Color(string name);

	void StartAnimation(string name);

	void StopAnimation(string name);
}
