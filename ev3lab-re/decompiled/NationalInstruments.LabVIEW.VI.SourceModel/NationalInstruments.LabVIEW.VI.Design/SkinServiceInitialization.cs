using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.LabVIEW.VI.Design;

[BindsToModelDefinitionType("NationalInstruments.LabVIEW.VI.Modeling.VirtualInstrument")]
[ProvidedInterface("NationalInstruments.LabVIEW.Design.ISkinService")]
[Export(typeof(IProjectServiceInitialization))]
[ImmediateBind(true)]
public class SkinServiceInitialization : ProjectServiceInitialization<SkinService>
{
}
