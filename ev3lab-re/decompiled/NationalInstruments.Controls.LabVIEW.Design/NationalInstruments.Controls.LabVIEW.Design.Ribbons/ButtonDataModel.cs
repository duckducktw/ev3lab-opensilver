using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public class ButtonDataModel : INotifyPropertyChanged, IWeakEventListener
{
	private static readonly PropertyIdentifier _isMomentaryIdentifier = new PropertyIdentifier("IsMomentary");

	private static readonly PropertyIdentifier _clickModeIdentifier = new PropertyIdentifier("ClickMode");

	private static readonly PropertyIdentifier _directionIdentifier = new PropertyIdentifier("Direction");

	private static readonly PropertyIdentifier _contentIdentifier = new PropertyIdentifier("Content");

	private static readonly PropertyIdentifier _trueContentIdentifier = new PropertyIdentifier("TrueContent");

	private static readonly PropertyIdentifier _falseContentIdentifier = new PropertyIdentifier("FalseContent");

	private ButtonMechanicalAction? _mechanicalAction;

	private readonly PropertyIdentifierDataModel _isMomentaryDataModel;

	private readonly PropertyIdentifierDataModel _clickModeDataModel;

	private readonly PropertyIdentifierDataModel _directionDataModel;

	private readonly PropertyIdentifierDataModel _contentDataModel;

	private readonly PropertyIdentifierDataModel _trueContentDataModel;

	private readonly PropertyIdentifierDataModel _falseContentDataModel;

	private readonly Dictionary<XamlElement, DataItem> _dataItems = new Dictionary<XamlElement, DataItem>();

	private XamlElement[] _sources;

	private bool _inUpdate;

	private bool _valuesDirty = true;

	private SimpleCommand _setMechanicalAction;

	private Visibility _directionVisibility;

	private ArrowDirection? _buttonArrowDirection;

	private Visibility _buttonContentVisibility;

	private object _buttonContent;

	private Visibility _buttonTrueContentVisibility;

	private object _buttonTrueContent;

	private Visibility _buttonFalseContentVisibility;

	private object _buttonFalseContent;

	public ButtonMechanicalAction? MechanicalAction
	{
		get
		{
			EnsureMechanicalActionUpdated();
			return _mechanicalAction;
		}
		set
		{
			if (value == MechanicalAction)
			{
				return;
			}
			_inUpdate = true;
			try
			{
				using IActiveTransaction activeTransaction = _sources.First().TransactionManager.BeginTransaction("update mechanical action", TransactionPurpose.User);
				SetMechanicalActionCore(value.Value);
				activeTransaction.Commit();
			}
			catch (ArgumentException)
			{
			}
			finally
			{
				_inUpdate = false;
			}
			_valuesDirty = true;
			RaiseAllPropertiesChanged();
		}
	}

	public bool IsSwitchWhenPressed
	{
		get
		{
			EnsureMechanicalActionUpdated();
			return MechanicalAction == ButtonMechanicalAction.SwitchWhenPressed;
		}
	}

	public bool IsSwitchWhenReleased
	{
		get
		{
			EnsureMechanicalActionUpdated();
			return MechanicalAction == ButtonMechanicalAction.SwitchWhenReleased;
		}
	}

	public bool IsSwitchUntilReleased
	{
		get
		{
			EnsureMechanicalActionUpdated();
			return MechanicalAction == ButtonMechanicalAction.SwitchUntilReleased;
		}
	}

	public bool IsLatchWhenPressed
	{
		get
		{
			EnsureMechanicalActionUpdated();
			return MechanicalAction == ButtonMechanicalAction.LatchWhenPressed;
		}
	}

	public bool IsLatchWhenReleased
	{
		get
		{
			EnsureMechanicalActionUpdated();
			return MechanicalAction == ButtonMechanicalAction.LatchWhenReleased;
		}
	}

	public ICommand SetMechanicalAction
	{
		get
		{
			if (_setMechanicalAction == null)
			{
				_setMechanicalAction = new SimpleCommand((object parameter) => IsLatchModeAndBound((ButtonMechanicalAction)parameter), (object parameter) =>
				{
					MechanicalAction = (ButtonMechanicalAction)parameter;
				});
			}
			return _setMechanicalAction;
		}
	}

	public Visibility DirectionVisibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _directionVisibility;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_directionVisibility = value;
			RaisePropertyChanged("DirectionVisibility");
		}
	}

	public ArrowDirection? ButtonArrowDirection
	{
		get
		{
			EnsureDirectionUpdated();
			return _buttonArrowDirection;
		}
		set
		{
			if (value != _buttonArrowDirection && _directionDataModel != null)
			{
				_buttonArrowDirection = value;
				_inUpdate = true;
				using (IActiveTransaction activeTransaction = _sources.First().TransactionManager.BeginTransaction("update direction", TransactionPurpose.User))
				{
					_directionDataModel.Value = value;
					activeTransaction.Commit();
				}
				_inUpdate = false;
				_valuesDirty = true;
				RaiseAllPropertiesChanged();
			}
		}
	}

	public Visibility ButtonContentVisibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _buttonContentVisibility;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_buttonContentVisibility = value;
			RaisePropertyChanged("ButtonContentVisibility");
		}
	}

	public object ButtonContent
	{
		get
		{
			EnsureButtonContentUpdated();
			return _buttonContent;
		}
		set
		{
			if (value != _buttonContent && _contentDataModel != null)
			{
				_buttonContent = value;
				_inUpdate = true;
				using (IActiveTransaction activeTransaction = _sources.First().TransactionManager.BeginTransaction("update Content", TransactionPurpose.User))
				{
					_contentDataModel.Value = value;
					activeTransaction.Commit();
				}
				_inUpdate = false;
				_valuesDirty = true;
				RaiseAllPropertiesChanged();
			}
		}
	}

	public Visibility ButtonTrueContentVisibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _buttonTrueContentVisibility;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_buttonTrueContentVisibility = value;
			RaisePropertyChanged("ButtonTrueContentVisibility");
		}
	}

	public object ButtonTrueContent
	{
		get
		{
			EnsureButtonTrueContentUpdated();
			return _buttonTrueContent;
		}
		set
		{
			if (value != _buttonTrueContent && _trueContentDataModel != null)
			{
				_buttonTrueContent = value;
				_inUpdate = true;
				using (IActiveTransaction activeTransaction = _sources.First().TransactionManager.BeginTransaction("update true Content", TransactionPurpose.User))
				{
					_trueContentDataModel.Value = value;
					activeTransaction.Commit();
				}
				_inUpdate = false;
				_valuesDirty = true;
				RaiseAllPropertiesChanged();
			}
		}
	}

	public Visibility ButtonFalseContentVisibility
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _buttonFalseContentVisibility;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_buttonFalseContentVisibility = value;
			RaisePropertyChanged("ButtonFalseContentVisibility");
		}
	}

	public object ButtonFalseContent
	{
		get
		{
			EnsureButtonFalseContentUpdated();
			return _buttonFalseContent;
		}
		set
		{
			if (value != _buttonFalseContent && _falseContentDataModel != null)
			{
				_buttonFalseContent = value;
				_inUpdate = false;
				using (IActiveTransaction activeTransaction = _sources.First().TransactionManager.BeginTransaction("update false Content", TransactionPurpose.User))
				{
					_falseContentDataModel.Value = value;
					activeTransaction.Commit();
				}
				_inUpdate = false;
				_valuesDirty = false;
				RaiseAllPropertiesChanged();
			}
		}
	}

	public event PropertyChangedEventHandler PropertyChanged;

	public ButtonDataModel(IEnumerable<XamlElement> elements)
	{
		_sources = elements.ToArray();
		if (_sources.Where((XamlElement x) => typeof(NIButton).IsAssignableFrom(x.ReflectedType)).Count() != _sources.Count())
		{
			_mechanicalAction = null;
		}
		_isMomentaryDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _isMomentaryIdentifier, OnSourcePropertyChanged, startTransaction: false);
		_clickModeDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements, _clickModeIdentifier, OnSourcePropertyChanged, startTransaction: false);
		_directionDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements.Where((XamlElement x) => (object)x.ReflectedType == typeof(ArrowButton)), _directionIdentifier, OnSourcePropertyChanged, startTransaction: false);
		IEnumerable<XamlElement> enumerable = elements.Where((XamlElement x) => typeof(NIButton).IsAssignableFrom(x.ReflectedType) && !typeof(RoundLED).IsAssignableFrom(x.ReflectedType) && x.Properties.Where((PropertyEntry p) => p.PropertyName == "Content").FirstOrDefault() != null);
		_contentDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(enumerable, _contentIdentifier, OnSourcePropertyChanged, startTransaction: false);
		_trueContentDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements.Where((XamlElement x) => typeof(RoundLED).IsAssignableFrom(x.ReflectedType)), _trueContentIdentifier, OnSourcePropertyChanged, startTransaction: false);
		_falseContentDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(elements.Where((XamlElement x) => typeof(RoundLED).IsAssignableFrom(x.ReflectedType)), _falseContentIdentifier, OnSourcePropertyChanged, startTransaction: false);
		elements.ForEach((XamlElement element) =>
		{
			PropertyChangedEventManager.AddListener(element, this, "Bindings");
		});
		elements.ForEach((XamlElement element) =>
		{
			RegisterElementDataItem(element);
		});
		if (elements.Any((XamlElement e) => (object)e.ReflectedType == typeof(ArrowButton)))
		{
			DirectionVisibility = (Visibility)0;
		}
		else
		{
			DirectionVisibility = (Visibility)1;
		}
		if (enumerable.Count() > 0)
		{
			ButtonContentVisibility = (Visibility)0;
		}
		else
		{
			ButtonContentVisibility = (Visibility)1;
		}
		if (elements.Any((XamlElement e) => (object)e.ReflectedType == typeof(RoundLED) || (object)e.ReflectedType == typeof(SquareLED) || (object)e.ReflectedType == typeof(RoundSwitch) || (object)e.ReflectedType == typeof(SliderSwitch)))
		{
			ButtonTrueContentVisibility = (Visibility)0;
			ButtonFalseContentVisibility = (Visibility)0;
		}
		else
		{
			ButtonTrueContentVisibility = (Visibility)1;
			ButtonFalseContentVisibility = (Visibility)1;
		}
	}

	private void RegisterElementDataItem(XamlElement element)
	{
		UnregisterElementDataItem(element);
		DataItem defaultPropertyDataItem = element.GetDefaultPropertyDataItem();
		if (defaultPropertyDataItem != null)
		{
			_dataItems.Add(element, defaultPropertyDataItem);
			if (defaultPropertyDataItem != null)
			{
				PropertyChangedEventManager.AddListener(defaultPropertyDataItem, this, "IsLatched");
			}
		}
	}

	private void UnregisterElementDataItem(XamlElement element)
	{
		if (_dataItems.TryGetValue(element, out var value))
		{
			PropertyChangedEventManager.RemoveListener(value, this, "IsLatched");
			_dataItems.Remove(element);
		}
	}

	private void OnSourcePropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		_valuesDirty = true;
		if (!_inUpdate)
		{
			RaiseAllPropertiesChanged();
		}
	}

	private void SetMechanicalActionCore(ButtonMechanicalAction action)
	{
		switch (action)
		{
		case ButtonMechanicalAction.SwitchWhenPressed:
			SetLatchMode(isLatched: false);
			_clickModeDataModel.Value = (object)(ClickMode)1;
			_isMomentaryDataModel.Value = false;
			break;
		case ButtonMechanicalAction.SwitchWhenReleased:
			SetLatchMode(isLatched: false);
			_clickModeDataModel.Value = (object)(ClickMode)0;
			_isMomentaryDataModel.Value = false;
			break;
		case ButtonMechanicalAction.SwitchUntilReleased:
			SetLatchMode(isLatched: false);
			_clickModeDataModel.Value = (object)(ClickMode)0;
			_isMomentaryDataModel.Value = true;
			break;
		case ButtonMechanicalAction.LatchWhenPressed:
			SetLatchMode(isLatched: true);
			_clickModeDataModel.Value = (object)(ClickMode)1;
			_isMomentaryDataModel.Value = false;
			break;
		case ButtonMechanicalAction.LatchWhenReleased:
			SetLatchMode(isLatched: true);
			_clickModeDataModel.Value = (object)(ClickMode)0;
			_isMomentaryDataModel.Value = false;
			break;
		}
	}

	private void SetLatchMode(bool isLatched)
	{
		foreach (DataItem value in _dataItems.Values)
		{
			using IActiveTransaction activeTransaction = value.TransactionManager.BeginTransaction("setting latched", TransactionPurpose.User);
			value.IsLatched = isLatched;
			activeTransaction.Commit();
		}
	}

	private bool? ComputeLatched()
	{
		int num = Enumerable.Count(_dataItems.Values, (DataItem di) => di.IsLatched);
		if (num == 0)
		{
			return false;
		}
		if (num == _sources.Length)
		{
			return true;
		}
		return null;
	}

	private void EnsureMechanicalActionUpdated()
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Invalid comparison between Unknown and I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (!_valuesDirty)
		{
			return;
		}
		bool? flag = ComputeLatched();
		ButtonMechanicalAction? buttonMechanicalAction;
		if (_isMomentaryDataModel.IsMixed || _clickModeDataModel.IsMixed || !flag.HasValue)
		{
			buttonMechanicalAction = null;
		}
		else
		{
			bool flag2 = (bool)_isMomentaryDataModel.Value;
			bool value = flag.Value;
			if (flag2)
			{
				buttonMechanicalAction = ButtonMechanicalAction.SwitchUntilReleased;
			}
			else
			{
				ClickMode val = (ClickMode)_clickModeDataModel.Value;
				if ((int)val == 1)
				{
					buttonMechanicalAction = ((!value) ? new ButtonMechanicalAction?(ButtonMechanicalAction.SwitchWhenPressed) : new ButtonMechanicalAction?(ButtonMechanicalAction.LatchWhenPressed));
				}
				else if ((int)val != 0)
				{
					buttonMechanicalAction = null;
				}
				else
				{
					buttonMechanicalAction = ((!value) ? new ButtonMechanicalAction?(ButtonMechanicalAction.SwitchWhenReleased) : new ButtonMechanicalAction?(ButtonMechanicalAction.LatchWhenReleased));
				}
			}
		}
		if (_mechanicalAction != buttonMechanicalAction)
		{
			_mechanicalAction = buttonMechanicalAction;
		}
		_valuesDirty = false;
	}

	private void RaiseAllPropertiesChanged()
	{
		RaisePropertyChanged("IsSwitchWhenReleased");
		RaisePropertyChanged("IsSwitchWhenPressed");
		RaisePropertyChanged("IsSwitchUntilReleased");
		RaisePropertyChanged("IsLatchWhenReleased");
		RaisePropertyChanged("IsLatchWhenPressed");
		RaisePropertyChanged("MechanicalAction");
		RaisePropertyChanged("ButtonArrowDirection");
		RaisePropertyChanged("ButtonContent");
		RaisePropertyChanged("ButtonTrueContent");
		RaisePropertyChanged("ButtonFalseContent");
	}

	private bool IsLatchModeAndBound(ButtonMechanicalAction action)
	{
		bool result = true;
		switch (action)
		{
		case ButtonMechanicalAction.LatchWhenPressed:
		case ButtonMechanicalAction.LatchWhenReleased:
		{
			if (_dataItems.Keys.Count == 0)
			{
				result = false;
			}
			XamlElement[] sources = _sources;
			foreach (XamlElement key in sources)
			{
				if (!_dataItems.ContainsKey(key))
				{
					result = false;
					break;
				}
			}
			break;
		}
		}
		return result;
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "Bindings")
			{
				RegisterElementDataItem((XamlElement)sender);
			}
			_valuesDirty = true;
			if (!_inUpdate)
			{
				RaiseAllPropertiesChanged();
			}
			return true;
		}
		return false;
	}

	private void EnsureDirectionUpdated()
	{
		if (_directionDataModel != null)
		{
			_buttonArrowDirection = (ArrowDirection?)_directionDataModel.Value;
		}
	}

	private void EnsureButtonContentUpdated()
	{
		if (_contentDataModel != null)
		{
			if (_contentDataModel.Value is string)
			{
				_buttonContent = _contentDataModel.Value;
			}
			else
			{
				_buttonContent = "{object}";
			}
		}
	}

	private void EnsureButtonTrueContentUpdated()
	{
		if (_trueContentDataModel != null)
		{
			_buttonTrueContent = _trueContentDataModel.Value;
		}
	}

	private void EnsureButtonFalseContentUpdated()
	{
		if (_falseContentDataModel != null)
		{
			_buttonFalseContent = _falseContentDataModel.Value;
		}
	}

	private void RaisePropertyChanged(string property)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
	}
}
