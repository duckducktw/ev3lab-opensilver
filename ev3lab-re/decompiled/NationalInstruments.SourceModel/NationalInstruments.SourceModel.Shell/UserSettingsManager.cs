using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Shell;

public class UserSettingsManager : ProjectService, IUserSettingsManager
{
	private readonly Dictionary<Element, Dictionary<string, IUserSetting>> _settingsDictionary = new Dictionary<Element, Dictionary<string, IUserSetting>>();

	private readonly ObservableCollection<IUserSetting> _settings = new ObservableCollection<IUserSetting>();

	private string _encodedName;

	[Import]
	public UserSettingsSerializer UserSettingsSerializer { get; set; }

	internal string EncodedName
	{
		get
		{
			if (AssociatedItem != null)
			{
				return AssociatedItem.Name.ToEncodedString();
			}
			return _encodedName;
		}
		private set
		{
			_encodedName = value;
		}
	}

	public IEnumerable<IUserSetting> Settings => _settings;

	public override void Attach(Envoy associatedItem)
	{
		base.Attach(associatedItem);
		UserSettingsSerializer.AddUserSettingManager(this);
		Definition definition = associatedItem.Definition;
		if (definition != null)
		{
			associatedItem.Definition.TransactionManager.OutermostTransactionEnding += HandleTransactionManager_OutermostTransactionEnding;
		}
	}

	public override void Detach()
	{
		if (AssociatedItem.IsDeleted)
		{
			UserSettingsSerializer.RemoveUserSettingManager(this);
		}
		EncodedName = AssociatedItem.Name.ToEncodedString();
		base.Detach();
	}

	public void SetUserSetting(IUserSetting setting)
	{
		SetSetting(setting, notify: true);
	}

	public IUserSetting GetUserSetting(Element element, string name)
	{
		IUserSetting value = null;
		Dictionary<string, IUserSetting> value2 = null;
		if (_settingsDictionary.TryGetValue(element, out value2))
		{
			value2.TryGetValue(name, out value);
		}
		return value;
	}

	public void ClearUserSetting(Element element, string key)
	{
		ClearSetting(element, key, notify: true);
	}

	private void SetSetting(IUserSetting setting, bool notify)
	{
		if (setting == null)
		{
			throw new ArgumentException("Can't set null setting. Call ClearSetting if that is your intention.");
		}
		Dictionary<string, IUserSetting> value = null;
		if (!_settingsDictionary.TryGetValue(setting.Element, out value))
		{
			value = new Dictionary<string, IUserSetting>();
			_settingsDictionary.Add(setting.Element, value);
		}
		IUserSetting value2 = null;
		if (value.TryGetValue(setting.Key, out value2))
		{
			_settings.Remove(value2);
		}
		value[setting.Key] = setting;
		_settings.Add(setting);
		if (notify)
		{
			setting.Element.OnPropertyChanged(setting.Key);
		}
	}

	private void ClearSetting(Element element, string name, bool notify)
	{
		Dictionary<string, IUserSetting> value = null;
		if (!_settingsDictionary.TryGetValue(element, out value))
		{
			return;
		}
		IUserSetting value2 = null;
		value.TryGetValue(name, out value2);
		if (value2 != null)
		{
			value.Remove(name);
			_settings.Remove(value2);
			if (notify)
			{
				element.OnPropertyChanged(name);
			}
		}
	}

	private void HandleTransactionManager_OutermostTransactionEnding(object sender, TransactionEventArgs e)
	{
		IEnumerable<Element> enumerable = (from content in _settingsDictionary.Keys.OfType<Content>()
			where content.State != ContentState.Attached
			select content).ToArray();
		foreach (Element item in enumerable)
		{
			Dictionary<string, IUserSetting> value = null;
			if (_settingsDictionary.TryGetValue(item, out value))
			{
				value.Values.ForEach((IUserSetting setting) =>
				{
					_settings.Remove(setting);
				});
			}
			_settingsDictionary.Remove(item);
		}
	}
}
