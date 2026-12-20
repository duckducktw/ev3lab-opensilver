using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;
using NationalInstruments.LabVIEW.SemanticAnalysis;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.Compiler;

public interface IBuildTarget : IAnalyzerTarget, IDisposable
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dfir", Justification = "TODO")]
	IExecutionTarget BuildAndLoad(IList<NationalInstruments.LabVIEW.DFIR.VirtualInstrument> dfirVIs, IList<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> vis);

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIR", Justification = "TODO")]
	IEnumerable<IDFIRTransform> GetDFIRTransformSchedule();
}
