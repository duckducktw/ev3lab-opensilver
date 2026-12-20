using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "RunTime", Justification = "TODO")]
public interface IFrontPanelRunTimePanel
{
	void AddContent(Panel content, IExecutionVI vi);
}
