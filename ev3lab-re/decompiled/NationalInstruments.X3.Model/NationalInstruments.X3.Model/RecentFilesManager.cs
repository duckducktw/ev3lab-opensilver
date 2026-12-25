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

	private bool _browserRecentBootstrapped;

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
		NotifyPropertyChanged("RecentFiles");
	}

	private void UpdateRecentFiles(List<string> list)
	{
		List<string> list2 = list.Where((string t) => File.Exists(t)).ToList();
		if (!list2.SequenceEqual(GetRecentFilesFromPreferences()))
		{
			PreferencesHelper.SetPreference(GetType(), "RecentFiles", list2);
			if (OperatingSystem.IsBrowser())
			{
				try
				{
					string joined = string.Join("\n", list2);
					OpenSilver.Interop.ExecuteJavaScriptVoid("try { localStorage.setItem('ev3lab_recent_files', $0); } catch(e) {}", joined);
				}
				catch { }
			}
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
		var prefs = new List<string>(PreferencesHelper.GetPreference(GetType(), "RecentFiles", new List<string>()));
		if (OperatingSystem.IsBrowser() && !_browserRecentBootstrapped)
		{
			_browserRecentBootstrapped = true;
			if (prefs.Count == 0)
			{
				try
				{
					string stored = OpenSilver.Interop.ExecuteJavaScriptGetResult<string>("(function(){ try { return localStorage.getItem('ev3lab_recent_files') || ''; } catch(e) { return ''; } })()");
					if (!string.IsNullOrEmpty(stored))
					{
						foreach (string line in stored.Split('\n'))
						{
							string p = line.Trim();
							if (!string.IsNullOrEmpty(p) && File.Exists(p) && !prefs.Contains(p))
							{
								prefs.Add(p);
							}
						}
					}
					if (Directory.Exists("/LEGO/Projects"))
					{
						foreach (string f in Directory.GetFiles("/LEGO/Projects", "*.ev3").OrderBy(x => x))
						{
							if (!prefs.Contains(f))
							{
								prefs.Add(f);
							}
						}
					}
					if (prefs.Count > 0)
					{
						PreferencesHelper.SetPreference(GetType(), "RecentFiles", prefs);
					}
				}
				catch { }
			}
		}
		return prefs;
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
