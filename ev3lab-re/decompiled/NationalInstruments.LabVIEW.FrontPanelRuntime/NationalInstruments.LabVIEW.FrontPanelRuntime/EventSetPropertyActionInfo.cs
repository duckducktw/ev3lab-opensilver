using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public class EventSetPropertyActionInfo : INotifyPropertyChanged, IEquatable<EventSetPropertyActionInfo>
{
	private Canvas _topLevelCanvas;

	private List<string> _controlList;

	private string _controlName;

	private string _indentedControlName;

	private List<string> _propertyList;

	private string _propertyName;

	private string _propertyValue;

	private PropertyValueBehaviors _propertyValueBehavior;

	public IPanelEventHelpers PanelEventHelpers { get; set; }

	public Canvas TopLevelCanvas
	{
		get
		{
			return _topLevelCanvas;
		}
		set
		{
			if (value == _topLevelCanvas)
			{
				return;
			}
			_topLevelCanvas = value;
			if (_topLevelCanvas == null)
			{
				return;
			}
			if (PanelEventHelpers != null)
			{
				ControlList = PanelEventHelpers.PopulateControlList(TopLevelCanvas);
			}
			_indentedControlName = null;
			if (string.IsNullOrEmpty(ControlName) && ControlList != null && ControlList.Count > 0)
			{
				if (ControlList.Count == 1)
				{
					ControlName = ControlList[0];
				}
				else
				{
					ControlName = ControlList[1];
				}
			}
			IndentedControlName = ControlName;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<string> ControlList
	{
		get
		{
			return _controlList;
		}
		set
		{
			_controlList = value;
			NotifyPropertyChanged("ControlList");
		}
	}

	public string IndentedControlName
	{
		get
		{
			return _indentedControlName;
		}
		set
		{
			if (!(_indentedControlName != value) || value == null)
			{
				return;
			}
			char[] trimChars = new char[1] { ' ' };
			_indentedControlName = value;
			if (_controlList != null)
			{
				foreach (string control in _controlList)
				{
					string text = ((PanelEventHelpers != null) ? PanelEventHelpers.ControlNameFromDisplayName((Panel)(object)TopLevelCanvas, control.TrimStart(trimChars)) : control.TrimStart(trimChars));
					if (text == value)
					{
						_indentedControlName = control;
						break;
					}
				}
			}
			if (_indentedControlName != null && TopLevelCanvas != null)
			{
				if (PanelEventHelpers != null)
				{
					_controlName = PanelEventHelpers.ControlNameFromDisplayName((Panel)(object)TopLevelCanvas, _indentedControlName.TrimStart(trimChars));
					PropertyList = PanelEventHelpers.PopulatePropertyNameList(TopLevelCanvas, _controlName, null, mustConvertFromString: true);
				}
				else
				{
					_controlName = _indentedControlName.TrimStart(trimChars);
				}
				if (string.IsNullOrEmpty(PropertyName) && PropertyList != null && PropertyList.Count > 0)
				{
					PropertyName = PropertyList[0];
				}
			}
			NotifyPropertyChanged("IndentedControlName");
		}
	}

	public string ControlName
	{
		get
		{
			return _controlName;
		}
		set
		{
			if (value != null)
			{
				_controlName = value;
				IndentedControlName = value;
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public List<string> PropertyList
	{
		get
		{
			return _propertyList;
		}
		set
		{
			_propertyList = value;
			NotifyPropertyChanged("PropertyList");
		}
	}

	public string PropertyName
	{
		get
		{
			return _propertyName;
		}
		set
		{
			if (_propertyName != value)
			{
				_propertyName = value;
				NotifyPropertyChanged("PropertyName");
			}
		}
	}

	public string PropertyValue
	{
		get
		{
			return _propertyValue;
		}
		set
		{
			if (_propertyValue != value)
			{
				_propertyValue = value;
				NotifyPropertyChanged("PropertyValue");
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	public bool IsConstant
	{
		get
		{
			return _propertyValueBehavior == PropertyValueBehaviors.Constant;
		}
		set
		{
			_propertyValueBehavior = PropertyValueBehaviors.Constant;
			NotifyPropertyChanged("IsConstant");
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "value", Justification = "TODO")]
	public bool IsProperty
	{
		get
		{
			return _propertyValueBehavior == PropertyValueBehaviors.Property;
		}
		set
		{
			_propertyValueBehavior = PropertyValueBehaviors.Property;
			NotifyPropertyChanged("IsProperty");
		}
	}

	public PropertyValueBehaviors PropertyValueBehavior
	{
		get
		{
			return _propertyValueBehavior;
		}
		set
		{
			switch (value)
			{
			case PropertyValueBehaviors.Constant:
				IsConstant = true;
				break;
			case PropertyValueBehaviors.Property:
				IsProperty = true;
				break;
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public EventSetPropertyActionInfo()
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "orig", Justification = "TODO")]
	public EventSetPropertyActionInfo(EventSetPropertyActionInfo orig)
	{
		PanelEventHelpers = orig.PanelEventHelpers;
		TopLevelCanvas = orig.TopLevelCanvas;
		ControlName = orig.ControlName;
		PropertyName = orig.PropertyName;
		PropertyValue = orig.PropertyValue;
		PropertyValueBehavior = orig.PropertyValueBehavior;
	}

	private void NotifyPropertyChanged(string propname)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propname));
		}
	}

	public bool Equals(EventSetPropertyActionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (PropertyName != other.PropertyName)
		{
			return false;
		}
		if (PropertyValue != other.PropertyValue)
		{
			return false;
		}
		if (PropertyValueBehavior != other.PropertyValueBehavior)
		{
			return false;
		}
		if (ControlName != other.ControlName)
		{
			return false;
		}
		return true;
	}
}
