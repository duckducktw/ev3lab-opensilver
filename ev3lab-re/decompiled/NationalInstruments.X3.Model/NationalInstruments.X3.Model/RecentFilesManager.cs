using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using NationalInstruments.Core;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.Model;

[Export]
[PartMetadata("ForRootCatalog", null)]
public class RecentFilesManager : INotifyPropertyChanged
{
	private const string RecentFilesPreferenceName = "RecentFiles";

	private const int MaximumRecentFilesCount = 10;

	public const string RecentFilesPropertyName = "RecentFiles";

	[Import]
	public IClient Client { get; set; }

	public IEnumerable<string> RecentFiles
	{
		get
		{
			UpdateRecentFiles(GetRecentFilesFromPreferences());
			return GetRecentFilesFromPreferences();
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public void Add(string path)
	{
		List<string> recentFilesFromPreferences = GetRecentFilesFromPreferences();
		recentFilesFromPreferences.DeleteWhere((string t) => t.Equals(path, StringComparison.OrdinalIgnoreCase));
		recentFilesFromPreferences.Insert(0, path);
		if (recentFilesFromPreferences.Count > 10)
		{
			recentFilesFromPreferences.RemoveAt(recentFilesFromPreferences.Count - 1);
		}
		UpdateRecentFiles(recentFilesFromPreferences);
	}

	private void UpdateRecentFiles(List<string> list)
	{
		List<string> list2 = list.Where((string t) => File.Exists(t)).ToList();
		if (!list2.SequenceEqual(GetRecentFilesFromPreferences()))
		{
			PreferencesHelper.SetPreference(GetType(), "RecentFiles", list2);
			NotifyPropertyChanged("RecentFiles");
		}
	}

	public void Remove(string path)
	{
		List<string> recentFilesFromPreferences = GetRecentFilesFromPreferences();
		recentFilesFromPreferences.DeleteWhere((string t) => t.Equals(path, StringComparison.OrdinalIgnoreCase));
		UpdateRecentFiles(recentFilesFromPreferences);
	}

	public void Clear()
	{
		UpdateRecentFiles(new List<string>());
	}

	private List<string> GetRecentFilesFromPreferences()
	{
		return new List<string>(PreferencesHelper.GetPreference(GetType(), "RecentFiles", new List<string>()));
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
