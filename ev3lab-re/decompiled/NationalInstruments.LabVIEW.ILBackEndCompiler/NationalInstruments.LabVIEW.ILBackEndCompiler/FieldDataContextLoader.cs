using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class FieldDataContextLoader : DataContextLoader
{
	internal FieldBuilder FieldBuilder { get; set; }

	internal FieldDataContextLoader(FieldBuilder fieldBuilder)
	{
		FieldBuilder = fieldBuilder;
	}

	internal override void LoadDataContextOntoStack(ILGeneratorWrapper ilGenerator)
	{
		ilGenerator.Emit(OpCodes.Ldsfld, FieldBuilder);
	}
}
