using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.LabVIEW.Compiler;

[ProvidedInterface("NationalInstruments.LabVIEW.Design.IVICompilerService")]
[Export(typeof(IProjectServiceInitialization))]
[ImmediateBind(true)]
[BindsToModelDefinitionType("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
public class VICompilerServiceInitialization : ProjectServiceInitialization<VICompilerService>
{
}
