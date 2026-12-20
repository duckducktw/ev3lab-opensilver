using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Controls;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public class EventAnimationActionInfo : INotifyPropertyChanged, IEquatable<EventAnimationActionInfo>
{
	private Canvas _topLevelCanvas;

	private List<string> _controlList;

	private string _indentedControlName;

	private string _controlName;

	private List<string> _animationList;

	private string _animationName;

	private AnimationOperation _animOp;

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

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "TODO")]
	public List<string> AnimationList
	{
		get
		{
			return _animationList;
		}
		set
		{
			_animationList = value;
			NotifyPropertyChanged("AnimationList");
		}
	}

	public string AnimationName
	{
		get
		{
			return _animationName;
		}
		set
		{
			if (_animationName != value)
			{
				_animationName = value;
				NotifyPropertyChanged("AnimationName");
			}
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
			if (_controlList != null && TopLevelCanvas != null)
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
					AnimationList = PanelEventHelpers.PopulateAnimationList(TopLevelCanvas, _controlName);
					string animationName = AnimationName;
					AnimationName = null;
					AnimationName = animationName;
				}
				else
				{
					_controlName = _indentedControlName.TrimStart(trimChars);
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
				NotifyPropertyChanged("ControlName");
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Anim", Justification = "TODO")]
	public AnimationOperation AnimOp
	{
		get
		{
			return _animOp;
		}
		set
		{
			if (!Enum.IsDefined(typeof(AnimationOperation), value))
			{
				throw new ArgumentException("Bad value for enum AnimationOperation");
			}
			if (_animOp != value)
			{
				_animOp = value;
				NotifyPropertyChanged("AnimOp");
			}
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public EventAnimationActionInfo()
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "orig", Justification = "TODO")]
	public EventAnimationActionInfo(EventAnimationActionInfo orig)
	{
		PanelEventHelpers = orig.PanelEventHelpers;
		TopLevelCanvas = orig.TopLevelCanvas;
		AnimationName = orig.AnimationName;
		AnimOp = orig.AnimOp;
		ControlName = orig.ControlName;
	}

	private void NotifyPropertyChanged(string propname)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propname));
		}
	}

	public bool Equals(EventAnimationActionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (AnimationName != other.AnimationName)
		{
			return false;
		}
		if (AnimOp != other.AnimOp)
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
