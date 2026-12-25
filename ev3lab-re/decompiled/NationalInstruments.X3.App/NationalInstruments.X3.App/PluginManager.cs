using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.App;

[Export]
[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
public class PluginManager : IPartImportsSatisfiedNotification, INotifyPropertyChanged
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
	public const string InstancedPluginTypesName = "InstancedPluginTypes";

	private readonly Dictionary<object, PluginCreationTaskData> _userStateToTaskData = new Dictionary<object, PluginCreationTaskData>();

	private ObservableCollection<Lazy<IInstancedPluginType, IInstancedPluginTypeInfo>> _instancedPluginTypes;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany(AllowRecomposition = true)]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public ObservableCollection<Lazy<IInstancedPluginType, IInstancedPluginTypeInfo>> InstancedPluginTypes
	{
		get
		{
			return _instancedPluginTypes;
		}
		set
		{
			if (value != _instancedPluginTypes)
			{
				_instancedPluginTypes = value;
				NotifyPropertyChanged("InstancedPluginTypes");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
	public object CreateInstancedPluginAsync(string uniqueID, EventHandler<PluginComposedEventArgs> handler)
	{
		object obj = new object();
		CreateInstancedPluginAsync(uniqueID, handler, obj);
		return obj;
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
	public void CreateInstancedPluginAsync(string uniqueID, EventHandler<PluginComposedEventArgs> handler, object userState)
	{
		IInstancedPluginType instancedPluginType = FindInstancedPluginType(uniqueID);
		if (instancedPluginType == null)
		{
			System.Console.WriteLine("[PLUGIN] Not found: " + uniqueID + " (available: " + string.Join(", ", InstancedPluginTypes.Select(t => t.Metadata.UniqueID)) + ")");
		}
		if (instancedPluginType == null || handler == null)
		{
			lock (((ICollection)_userStateToTaskData).SyncRoot)
			{
				if (_userStateToTaskData.ContainsKey(userState))
				{
					throw new ArgumentException("userState parameter must be unique", "userState");
				}
				_userStateToTaskData[userState] = new PluginCreationTaskData
				{
					UniqueID = uniqueID,
					PluginComposedEventHandler = handler
				};
				return;
			}
		}
		handler(this, new PluginComposedEventArgs(null, cancelled: false, userState, instancedPluginType.Create(), instancedPluginType.UserVisibleName));
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Plugin", Justification = "TODO")]
	public void CancelCreateInstancedPluginAsync(object userState)
	{
		PluginCreationTaskData pluginCreationTaskData = null;
		lock (((ICollection)_userStateToTaskData).SyncRoot)
		{
			if (!_userStateToTaskData.TryGetValue(userState, out pluginCreationTaskData) || pluginCreationTaskData == null)
			{
				return;
			}
			_userStateToTaskData.Remove(userState);
		}
		if (pluginCreationTaskData.PluginComposedEventHandler != null)
		{
			pluginCreationTaskData.PluginComposedEventHandler(this, new PluginComposedEventArgs(null, cancelled: true, userState, null, null));
		}
	}

	private IInstancedPluginType FindInstancedPluginType(string uniqueID)
	{
		return InstancedPluginTypes.FirstOrDefault((Lazy<IInstancedPluginType, IInstancedPluginTypeInfo> type) => type.Metadata.UniqueID == uniqueID)?.Value;
	}

	public void OnImportsSatisfied()
	{
		lock (((ICollection)_userStateToTaskData).SyncRoot)
		{
			List<object> list = new List<object>();
			foreach (KeyValuePair<object, PluginCreationTaskData> userStateToTaskDatum in _userStateToTaskData)
			{
				IInstancedPluginType instancedPluginType = FindInstancedPluginType(userStateToTaskDatum.Value.UniqueID);
				if (instancedPluginType != null)
				{
					if (userStateToTaskDatum.Value.PluginComposedEventHandler != null)
					{
						userStateToTaskDatum.Value.PluginComposedEventHandler(this, new PluginComposedEventArgs(null, cancelled: false, userStateToTaskDatum.Key, instancedPluginType.Create(), instancedPluginType.UserVisibleName));
					}
					list.Add(userStateToTaskDatum.Key);
				}
			}
			foreach (object item in list)
			{
				_userStateToTaskData.Remove(item);
			}
		}
	}

	private void NotifyPropertyChanged(string property)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(property));
		}
	}
}
