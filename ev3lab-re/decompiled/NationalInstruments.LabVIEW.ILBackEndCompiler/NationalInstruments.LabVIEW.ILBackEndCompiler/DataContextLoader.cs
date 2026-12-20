using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal abstract class DataContextLoader
{
	internal abstract void LoadDataContextOntoStack(ILGeneratorWrapper ilGenerator);
}
