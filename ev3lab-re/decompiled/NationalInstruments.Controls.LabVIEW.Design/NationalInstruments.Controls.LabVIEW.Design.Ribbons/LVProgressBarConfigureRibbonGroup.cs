using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls.Primitives;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class LVProgressBarConfigureRibbonGroup : RibbonGroup, IWeakEventListener
{
	private static PropertyIdentifier _isIndeterminateId = new PropertyIdentifier("IsIndeterminate");

	private static PropertyIdentifier _controlValueId = new PropertyIdentifier("Value");

	private IList<FrameworkElement> _selectedElements;

	private bool _lastValuesInitialized;

	private bool _lastIsIndeterminate;

	private double _lastControlValue;

	private bool _controlValueMixed;

	private bool _isIndeterminateMixed;

	public static readonly DependencyProperty IsIndeterminateProperty = DependencyProperty.Register("IsIndeterminate", typeof(bool), typeof(LVProgressBarConfigureRibbonGroup), new PropertyMetadata((PropertyChangedCallback)IsIndeterminateChanged));

	public static readonly DependencyProperty ControlValueProperty = DependencyProperty.Register("Value", typeof(double), typeof(LVProgressBarConfigureRibbonGroup), new PropertyMetadata((PropertyChangedCallback)ControlValueChanged));




	public bool IsIndeterminate
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsIndeterminateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsIndeterminateProperty, (object)value);
		}
	}

	public double ControlValue
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(ControlValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ControlValueProperty, (object)value);
		}
	}

	public LVProgressBarConfigureRibbonGroup(IEnumerable<FrameworkElement> elements)
	{
		_selectedElements = elements.ToList();
		InitializeComponent();
	}

	public void InitializeFromElements(IEnumerable<FrameworkElement> elements)
	{
		_selectedElements = elements.ToList();
		InitializeAllRibbonControls();
		RegisterForPropertyChanges();
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		InitializeAllRibbonControls();
		RegisterForPropertyChanges();
	}

	private void RegisterForPropertyChanges()
	{
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			XamlElement sender = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
			PropertyChangedEventManager.AddListener(sender, this, string.Empty);
		}
	}

	private void InitializeAllRibbonControls()
	{
		_lastValuesInitialized = false;
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			XamlElement dp = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
			InitializeIsIndeterminate(dp);
			InitializeControlValue(dp);
			_lastValuesInitialized = true;
		}
	}

	private void InitializeIsIndeterminate(XamlElement dp)
	{
		bool flag = (bool)dp.GetValueProperty(_isIndeterminateId);
		if (!_lastValuesInitialized)
		{
			_lastIsIndeterminate = flag;
			IsIndeterminate = flag;
		}
		else if (!_isIndeterminateMixed && flag != _lastIsIndeterminate)
		{
			_isIndeterminateMixed = true;
			((ToggleButton)_isIndeterminate).IsChecked = false;
		}
	}

	private static void IsIndeterminateChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		LVProgressBarConfigureRibbonGroup lVProgressBarConfigureRibbonGroup = (LVProgressBarConfigureRibbonGroup)(object)obj;
		lVProgressBarConfigureRibbonGroup.UpdateIsIndeterminate((bool)e.NewValue);
	}

	public void UpdateIsIndeterminate(bool newValue)
	{
		if (!_lastValuesInitialized)
		{
			return;
		}
		using IActiveTransaction activeTransaction = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_selectedElements[0]).TransactionManager.BeginTransaction("Set 'is indeterminate'", TransactionPurpose.User);
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
			xamlElement.SetValueProperty(_isIndeterminateId, newValue);
		}
		activeTransaction.Commit();
	}

	private void InitializeControlValue(XamlElement dp)
	{
		double num = (double)dp.GetValueProperty(_controlValueId);
		if (!_lastValuesInitialized)
		{
			_lastControlValue = num;
			ControlValue = num;
		}
		else if (!_controlValueMixed && num != _lastControlValue)
		{
			_controlValueMixed = true;
			_valueBox.Value = null;
		}
	}

	private static void ControlValueChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
	{
		LVProgressBarConfigureRibbonGroup lVProgressBarConfigureRibbonGroup = (LVProgressBarConfigureRibbonGroup)(object)obj;
		lVProgressBarConfigureRibbonGroup.UpdateControlValue((double)e.NewValue);
	}

	public void UpdateControlValue(double newControlValue)
	{
		if (!_lastValuesInitialized)
		{
			return;
		}
		using IActiveTransaction activeTransaction = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_selectedElements[0]).TransactionManager.BeginTransaction("Set 'value'", TransactionPurpose.User);
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
			xamlElement.SetValueProperty(_controlValueId, newControlValue);
		}
		activeTransaction.Commit();
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			OnModelPropertyChanged(sender, (PropertyChangedEventArgs)e);
			return true;
		}
		return false;
	}

	private void OnModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsIndeterminate")
		{
			foreach (FrameworkElement selectedElement in _selectedElements)
			{
				XamlElement dp = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
				InitializeIsIndeterminate(dp);
			}
			return;
		}
		if (!(e.PropertyName == "Value"))
		{
			return;
		}
		foreach (FrameworkElement selectedElement2 in _selectedElements)
		{
			XamlElement dp2 = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement2);
			InitializeControlValue(dp2);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		((FrameworkElement)this).DataContext = this;
	}

	[DebuggerNonUserCode]
	static LVProgressBarConfigureRibbonGroup()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
	}
}
