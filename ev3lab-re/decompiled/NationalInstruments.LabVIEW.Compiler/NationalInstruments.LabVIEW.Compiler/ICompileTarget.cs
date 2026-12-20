using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.Compiler.Interfaces;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.SemanticAnalysis;

namespace NationalInstruments.LabVIEW.Compiler;

public interface ICompileTarget : IAnalyzerTarget, IDisposable
{
	IBuiltPackage Compile(ICompileSpec compileSpec);

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIR", Justification = "TODO")]
	IEnumerable<IDFIRTransform> GetDFIRTransformSchedule(ICompileCache compileCache);
}
