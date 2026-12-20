using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.Compiler.Interfaces;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal interface IVivmCompileTargetHelper
{
	IEnumerable<IDFIRTransform> GetDFIRTransformSchedule(ICompileCache compileCache);

	CodeGenVisitor GetCodeGenVisitor(ModuleBuilder builder);

	BuiltPackage BuildPackage(ModuleBuilder builder, string name);

	string RootPath(string projectName);
}
