using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.App;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.PluginInterfaces;

namespace NationalInstruments.X3.Model;

[Export(typeof(StudioWindowModel))]
[PartCreationPolicy(CreationPolicy.Shared)]
public class StudioWindowModel : IPartImportsSatisfiedNotification, IWeakEventListener, INotifyPropertyChanged
{
	public enum X3DocumentType
	{
		Program,
		Datalog,
		None
	}

	public const string IsLoadingPropertyName = "IsLoading";

	public const string DocumentBorderColorPropertyName = "DocumentBorderColor";

	public const string PluginControlsPropertyName = "PluginControls";

	public const string ActivePluginControlUniqueIDPropertyName = "ActivePluginControlUniqueID";

	public const string ActivityWindowModePropertyName = "ActivityWindowMode";

	public const string RibbonStatePropertyName = "RibbonState";

	public const string CurrentDocumentTypePropertyName = "CurrentDocumentType";

	private static SolidColorBrush _greyBrush;

	private bool _isLoading;

	private Brush _documentBorderColor;

	private IEnumerable<PluginControlInfo> _pluginControls;

	private string _activePluginControlUniqueID;

	private ActivityWindowMode _activityWindowMode;

	private RibbonState _ribbonState;

	private X3DocumentType _currentDocumentType;

	[Import]
	public PluginManager PluginManager { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public IUserInterface UserInterface { get; set; }

	public bool IsLoading
	{
		get
		{
			return _isLoading;
		}
		set
		{
			if (_isLoading != value)
			{
				_isLoading = value;
				NotifyPropertyChanged("IsLoading");
			}
		}
	}

	public Brush DocumentBorderColor
	{
		get
		{
			return _documentBorderColor;
		}
		set
		{
			if (_documentBorderColor != value)
			{
				_documentBorderColor = value;
				NotifyPropertyChanged("DocumentBorderColor");
			}
		}
	}

	public IEnumerable<PluginControlInfo> PluginControls
	{
		get
		{
			return _pluginControls;
		}
		private set
		{
			if (_pluginControls != value)
			{
				_pluginControls = value;
				NotifyPropertyChanged("PluginControls");
			}
		}
	}

	public string ActivePluginControlUniqueID
	{
		get
		{
			return _activePluginControlUniqueID;
		}
		set
		{
			if (!(_activePluginControlUniqueID == value))
			{
				_activePluginControlUniqueID = value;
				NotifyPropertyChanged("ActivePluginControlUniqueID");
			}
		}
	}

	public ActivityWindowMode ActivityWindowMode
	{
		get
		{
			return _activityWindowMode;
		}
		set
		{
			if (_activityWindowMode != value)
			{
				_activityWindowMode = value;
				NotifyPropertyChanged("ActivityWindowMode");
			}
		}
	}

	public RibbonState RibbonState
	{
		get
		{
			return _ribbonState;
		}
		set
		{
			if (_ribbonState != value)
			{
				_ribbonState = value;
				PreferencesHelper.SetPreference(typeof(StudioWindowModel), "ShowRibbon", _ribbonState == RibbonState.RibbonState_Visible);
				NotifyPropertyChanged("RibbonState");
			}
		}
	}

	public X3DocumentType CurrentDocumentType
	{
		get
		{
			return _currentDocumentType;
		}
		set
		{
			if (_currentDocumentType != value)
			{
				_currentDocumentType = value;
				NotifyPropertyChanged("CurrentDocumentType");
			}
		}
	}

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	public bool ShowDiagramCoordinates => false;

	public event PropertyChangedEventHandler PropertyChanged;

	public StudioWindowModel()
	{
		bool preference = PreferencesHelper.GetPreference(typeof(StudioWindowModel), "ShowRibbon", defaultValue: false);
		RibbonState = (preference ? RibbonState.RibbonState_Visible : RibbonState.RibbonState_Hidden);
		IsLoading = true;
		UpdateOnActiveDocumentChange(null);
	}

	public void OnImportsSatisfied()
	{
		PropertyChangedEventManager.AddListener(PluginManager, this, "InstancedPluginTypes");
		WeakEventManagerBase<INotifyCollectionChanged, CollectionChangedEventManager>.AddListener(PluginManager.InstancedPluginTypes, this);
		UserInterface.ActiveDocumentChanged += UserInterface_ActiveDocumentChanged;
		Refresh();
	}

	private void UserInterface_ActiveDocumentChanged(object sender, ActiveDocumentChangedArgs e)
	{
		UpdateOnActiveDocumentChange(UserInterface.ActiveDocument);
	}

	private void UpdateOnActiveDocumentChange(Document activeDocument)
	{
		if (activeDocument == null)
		{
			DocumentBorderColor = (Brush)(object)Brushes.Black;
			CurrentDocumentType = X3DocumentType.None;
			return;
		}
		DocumentBorderColor = (Brush)(object)_greyBrush;
		if (UserInterface.ActiveDocument is VIDocument)
		{
			CurrentDocumentType = X3DocumentType.Program;
		}
		else
		{
			CurrentDocumentType = X3DocumentType.Datalog;
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			if (sender is PluginManager)
			{
				Refresh();
				return true;
			}
		}
		else if ((object)managerType == typeof(CollectionChangedEventManager) && sender is ObservableCollection<Lazy<IInstancedPluginType, IInstancedPluginTypeInfo>>)
		{
			Refresh();
			return true;
		}
		return false;
	}

	private void Refresh()
	{
		PluginControls = from element in PluginManager.InstancedPluginTypes
			where element.Metadata.PluginType == PluginType.Control
			select new PluginControlInfo
			{
				UniqueID = element.Metadata.UniqueID,
				UserVisibleName = element.Value.UserVisibleName
			};
	}

	public void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	static StudioWindowModel()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		Color val = default;
		val.A = byte.MaxValue;
		val.R = 153;
		val.G = 153;
		val.B = 153;
		_greyBrush = new SolidColorBrush(val);
	}
}
