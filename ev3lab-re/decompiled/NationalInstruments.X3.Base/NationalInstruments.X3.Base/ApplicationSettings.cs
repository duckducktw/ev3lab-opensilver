using System.ComponentModel.Composition;
using System.IO;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.Base;

[Export]
[PartMetadata("ForRootCatalog", null)]
public class ApplicationSettings
{
	private bool? _autoUpdateEnablingResourceExists;

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public PreferencesManager PreferencesManager { get; set; }

	public bool AutoUpdateEnabled
	{
		get
		{
			if (ConfigTokens.AbsolutelyDisableAutoUpdateSystem)
			{
				return false;
			}
			bool? autoUpdate = PreferencesManager.AutoUpdate;
			if (autoUpdate.HasValue)
			{
				return autoUpdate.Value;
			}
			if (!_autoUpdateEnablingResourceExists.HasValue)
			{
				string path = Client.AbsolutizePath(Pseudopaths.AutoUpdateFilePath);
				_autoUpdateEnablingResourceExists = File.Exists(path);
			}
			return _autoUpdateEnablingResourceExists.Value;
		}
		set
		{
			if (value != AutoUpdateEnabled)
			{
				PreferencesManager.AutoUpdate = value;
			}
		}
	}
}
