using System.ComponentModel;

namespace NationalInstruments.SourceModel.Shell;

public interface IUserPreferencesPageInfo
{
	string Name { get; }

	[DefaultValue("")]
	string Image { get; }

	[DefaultValue(ChangesRequireRestart.NoneRequireRestart)]
	ChangesRequireRestart RestartNeeded { get; }
}
