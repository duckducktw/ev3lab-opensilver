using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class LocalDataContextLoader : DataContextLoader
{
	private LocalBuilder LocalBuilder { get; set; }

	internal LocalDataContextLoader(LocalBuilder localBuilder)
	{
		LocalBuilder = localBuilder;
	}

	internal override void LoadDataContextOntoStack(ILGeneratorWrapper ilGenerator)
	{
		ilGenerator.LoadLocal(LocalBuilder, isByReference: false);
	}
}
