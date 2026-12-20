using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using NationalInstruments.Composition;
using NationalInstruments.Shell.Resources;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public class UserPreferencesDialogViewModel : INotifyPropertyChanged
{
	private ChangesRequireRestart _restartInfo;

	private readonly string _appName;

	public ChangesRequireRestart CurrentPageRestartInfo
	{
		get
		{
			return _restartInfo;
		}
		set
		{
			if (_restartInfo != value)
			{
				_restartInfo = value;
				NotifyPropertyChanged("CurrentPageRestartInfo");
				NotifyPropertyChanged("CurrentPageRestartText");
			}
		}
	}

	public string CurrentPageRestartText => CurrentPageRestartInfo switch
	{
		ChangesRequireRestart.SomeRequireRestart => string.Format(CultureInfo.InvariantCulture, NationalInstruments.Shell.Resources.UserPreferencesDialog.SomeRequireRestart, new object[1] { _appName }), 
		ChangesRequireRestart.AllRequireRestart => string.Format(CultureInfo.InvariantCulture, NationalInstruments.Shell.Resources.UserPreferencesDialog.AllRequireRestart, new object[1] { _appName }), 
		_ => string.Empty, 
	};

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public UserPreferencesDialogViewModel(ICompositionHost host)
	{
		IApplicationFeatureSet exportedValueOrDefault = host.GetExportedValueOrDefault<IApplicationFeatureSet>();
		if (exportedValueOrDefault != null)
		{
			_appName = exportedValueOrDefault.ApplicationName;
		}
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
