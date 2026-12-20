using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using NationalInstruments.LabVIEW.Compiler.Interfaces;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.DFIR.Transforms.Compiler;
using NationalInstruments.LabVIEW.DFIR.Transforms.Decomposition;
using NationalInstruments.LabVIEW.DFIR.Transforms.Optimization;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Emit;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.PBrick;
using NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler.Vivm;

namespace NationalInstruments.LabVIEW.VI.VirtualMachine.Target;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class AbstractDeviceCompileTargetHelper : IVivmCompileTargetHelper
{
	public string RootPath(string projectName)
	{
		return string.Empty;
	}

	public IEnumerable<IDFIRTransform> GetDFIRTransformSchedule(ICompileCache compileCache)
	{
		yield return new PluginNodeDecomposition();
		yield return new PolymorphicDecomposition();
		yield return new ForLoopWireNTransform();
		yield return new ForLoopHandleZeroNTransform();
		yield return new LoopInvariantCodeMotion();
		yield return new PBRTypeConversionTransform();
		yield return new ClumperTransform(new SetNodeClumpStartVisitor());
	}

	public CodeGenVisitor GetCodeGenVisitor(ModuleBuilder builder)
	{
		return new PBRCodeGenVisitor(builder);
	}

	public BuiltPackage BuildPackage(ModuleBuilder builder, string topViName)
	{
		byte[] contents = new LvmStreamBuilder(builder).GenerateBytes();
		string executableName = Path.ChangeExtension(topViName, "vixe");
		Dictionary<string, SymbolInfo> offsetMap = X3CompileTargetHelperCommon.AllocatorDictionaryToSymbolOffsetDictionary(builder.AllocatorDictionary);
		return new BuiltPackage(contents, executableName, topViName, offsetMap);
	}
}
