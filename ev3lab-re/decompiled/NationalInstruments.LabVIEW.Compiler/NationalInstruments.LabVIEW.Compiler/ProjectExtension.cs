using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal static class ProjectExtension
{
	internal static TargetEnvoy AddTargetModel(this Project project, ITargetModel targetModel)
	{
		return TargetManager.AddTargetModel(project, targetModel);
	}
}
