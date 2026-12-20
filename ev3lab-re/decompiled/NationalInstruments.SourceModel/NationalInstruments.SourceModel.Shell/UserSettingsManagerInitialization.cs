using System.ComponentModel.Composition;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Shell;

[Export(typeof(IProjectServiceInitialization))]
[ProvidedInterface("NationalInstruments.SourceModel.Envoys.IUserSettingsManager")]
[ImmediateBind(true)]
public class UserSettingsManagerInitialization : ProjectServiceInitialization<UserSettingsManager>
{
}
