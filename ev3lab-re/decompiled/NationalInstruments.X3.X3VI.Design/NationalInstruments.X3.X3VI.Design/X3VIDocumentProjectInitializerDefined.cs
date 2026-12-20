using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.X3.X3VI.Design;

[Export(typeof(IProjectServiceInitialization))]
[ProvidedInterface("NationalInstruments.SourceModel.Envoys.IInitializeProjectItem")]
[BindsToModelDefinitionType("X3VIDocument")]
[ImmediateBind(false)]
public class X3VIDocumentProjectInitializerDefined : ProjectServiceInitialization<X3VIDocumentProjectInitializer>
{
}
