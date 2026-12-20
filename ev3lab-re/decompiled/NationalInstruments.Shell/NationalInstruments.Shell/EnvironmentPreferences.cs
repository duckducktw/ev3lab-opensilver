using System;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.Composition.Localization.Restricted;
using NationalInstruments.Core.Localization.Restricted;
using NationalInstruments.Shell.Resources;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

[Name(typeof(EnvironmentPreferences))]
[Export(typeof(IUserPreferencesPage))]
[ExportMetadata("Image", "")]
[ExportMetadata("RestartNeeded", ChangesRequireRestart.AllRequireRestart)]
[PartCreationPolicy(CreationPolicy.NonShared)]
public partial class EnvironmentPreferences : UserControl, IUserPreferencesPage
{
	private CultureInfo[] _availableCultures = LocalizationHelpers.GetAvailableCultures();






	public EnvironmentPreferences()
	{
		InitializeComponent();
		_language.Text = NationalInstruments.Shell.Resources.EnvironmentPreferences._language;
		_currentLanguageLabel.Text = NationalInstruments.Shell.Resources.EnvironmentPreferences.CurrentLanguageLabel;
		string[] cultureEnglishDisplayNames = _availableCultures.GetCultureEnglishDisplayNames();
		string[] cultureNativeNames = _availableCultures.GetCultureNativeNames();
		for (int i = 0; i < cultureNativeNames.Length; i++)
		{
			string[] array2;
			string[] array = (array2 = cultureNativeNames);
			int num = i;
			nint num2 = num;
			array[num] = array2[num2] + " [" + cultureEnglishDisplayNames[i] + "]";
		}
		((ItemsControl)_languageList).ItemsSource = cultureNativeNames;
		CultureInfo cultureToFind = null;
		try
		{
			string name = ((!(Application.Current is ShellApplication shellApplication)) ? "en-US" : shellApplication.Language);
			cultureToFind = new CultureInfo(name);
		}
		catch (CultureNotFoundException)
		{
		}
		int selectedIndex = _availableCultures.FindClosestMatchingCulture(cultureToFind);
		((Selector)_languageList).SelectedIndex = selectedIndex;
		_currentEditorLanguage.Text = CultureInfo.CurrentCulture.NativeName + " [" + CultureInfo.CurrentCulture.EnglishName + "]";
	}

	public void CommitChanges()
	{
		if (Application.Current is ShellApplication shellApplication)
		{
			shellApplication.Language = _availableCultures[((Selector)_languageList).SelectedIndex].Name;
		}
	}

	public void CancelChanges()
	{
	}

}
