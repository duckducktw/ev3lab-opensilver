using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.ILBackEndCompiler;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class MemoryAssemblyGenerator : AssemblyGenerator
{
	public MemoryAssemblyGenerator(AssemblyName assemblyName, IXamlGenerator xamlGenerator)
		: base(assemblyName, xamlGenerator)
	{
		AssemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
		ModuleBuilder = AssemblyBuilder.DefineDynamicModule(assemblyName.Name);
	}
}
