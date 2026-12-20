using System.Diagnostics.CodeAnalysis;
using System.Reflection.Emit;

namespace NationalInstruments.LabVIEW.ILBackEndCompiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ParameterDataContextLoader : DataContextLoader
{
	private const int DataContextParameterPosition = 0;

	private TypeBuilder TypeBuilder { get; set; }

	internal ParameterDataContextLoader(TypeBuilder typeBuilder)
	{
		TypeBuilder = typeBuilder;
	}

	internal override void LoadDataContextOntoStack(ILGeneratorWrapper ilGenerator)
	{
		ilGenerator.Emit(OpCodes.Ldarg, 0);
		if ((object)TypeBuilder != null)
		{
			ilGenerator.Emit(OpCodes.Castclass, TypeBuilder);
		}
	}
}
