using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Xml;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Shell;

[Export(typeof(UserSettingsSerializer))]
public class UserSettingsSerializer : IPartImportsSatisfiedNotification
{
	private const string UserSettingsFileExtension = ".lvsuo";

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF001:ConstFieldsShouldBePascalCased", Justification = "TODO")]
	private const string XMLElementName = "File";

	private Project _project;

	private List<UserSettingsManager> _projectSettings = new List<UserSettingsManager>();

	private Dictionary<string, string> _serializedSettings = new Dictionary<string, string>();

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	public Project Project
	{
		get
		{
			return _project;
		}
		private set
		{
			if (_project != value)
			{
				SaveProjectSettings();
				_project = value;
				_projectSettings.Clear();
				_serializedSettings.Clear();
				LoadProjectSettings();
			}
		}
	}

	internal void AddUserSettingManager(UserSettingsManager manager)
	{
		_projectSettings.Add(manager);
		DeserializeForManager(manager);
	}

	internal void RemoveUserSettingManager(UserSettingsManager manager)
	{
		_projectSettings.Remove(manager);
	}

	private void SaveProjectSettings()
	{
		IEnumerable<ISerializableUserSetting> source = _projectSettings.SelectMany((UserSettingsManager item) => item.Settings).OfType<ISerializableUserSetting>();
		source.Any();
	}

	private void LoadProjectSettings()
	{
		if (Project != null && Project.StorageManager != null)
		{
			string text = Path.ChangeExtension(Project.StoragePath, ".lvsuo");
			if (!string.IsNullOrEmpty(text))
			{
				Project.StorageManager.OpenReadStream(text, Host.Dispatcher, LoadSettingsComplete);
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2202:Do not dispose objects multiple times", Justification = "I think this is wrong?")]
	private void LoadSettingsComplete(Stream stream, Exception errorInfo)
	{
		if (stream == null)
		{
			return;
		}
		using (Stream input = stream)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			using XmlReader xmlReader = XmlReader.Create(input, xmlReaderSettings);
			xmlReader.Read();
			xmlReader.Read();
			while (xmlReader.LocalName == "File")
			{
				string attribute = xmlReader.GetAttribute(KeyAttribute.XMLAttributeName);
				_serializedSettings[attribute] = xmlReader.ReadOuterXml();
			}
		}
		_projectSettings.ForEach((UserSettingsManager manager) =>
		{
			DeserializeForManager(manager);
		});
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Ilikeit.")]
	private void DeserializeForManager(UserSettingsManager manager)
	{
		string value = null;
		if (!_serializedSettings.TryGetValue(manager.AssociatedItem.Name.ToEncodedString(), out value))
		{
			return;
		}
		using StringReader input = new StringReader(value);
		XmlReader xmlReader = XmlReader.Create(input);
		xmlReader.Read();
		xmlReader.Read();
		while (!xmlReader.EOF && xmlReader.LocalName != "File")
		{
			string settingName = xmlReader.LocalName;
			try
			{
				IEnumerable<Lazy<IUserSetting, IUserSettingInfo>> exports = Host.CompositionContainer.GetExports<IUserSetting, IUserSettingInfo>();
				Lazy<IUserSetting, IUserSettingInfo> lazy = exports.FirstOrDefault((Lazy<IUserSetting, IUserSettingInfo> e) => e.Metadata.Key == settingName);
				if (lazy != null)
				{
					if (lazy.Value is ISerializableUserSetting serializableUserSetting)
					{
						serializableUserSetting.ReadXml(xmlReader);
						serializableUserSetting.BindToItem(manager.AssociatedItem);
					}
					else
					{
						xmlReader.ReadStartElement();
					}
					if (lazy.Value.Element != null)
					{
						manager.SetUserSetting(lazy.Value);
					}
					if (xmlReader.NodeType != XmlNodeType.Element && xmlReader.LocalName != "File")
					{
						throw new InvalidOperationException("User setting parse error - did not end up in correct state after parsing: " + settingName);
					}
				}
				else
				{
					xmlReader.ReadStartElement();
				}
			}
			catch (Exception)
			{
				xmlReader.ReadStartElement();
			}
		}
	}

	public void OnImportsSatisfied()
	{
		DocumentManager.PropertyChanged += HandleDocumentManagerPropertyChanged;
		Project = DocumentManager.ActiveProject;
	}

	private void HandleDocumentManagerPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Project")
		{
			Project = DocumentManager.ActiveProject;
		}
	}
}
