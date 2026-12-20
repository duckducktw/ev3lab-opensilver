using System.ComponentModel.Composition;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.LabVIEW.Compiler;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(IProjectCreation))]
public class NonDefaultTarget : IProjectCreation
{
	public void OnProjectCreation(Project project)
	{
		TargetManager.OnProjectCreation(project);
	}
}
