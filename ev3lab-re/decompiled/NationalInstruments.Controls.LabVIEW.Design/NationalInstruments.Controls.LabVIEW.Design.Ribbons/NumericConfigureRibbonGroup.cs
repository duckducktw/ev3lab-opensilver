using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Divelements.SandRibbon;
using NationalInstruments.Controls.Primitives;
using NationalInstruments.Data.Descriptors;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class NumericConfigureRibbonGroup : NationalInstruments.ShellControls.Ribbon.RibbonGroup
{
	private abstract class ValueIntervalHelper
	{
		public abstract void UpdateRibbonDisplay();

		public abstract void ClearEvents();
	}

	private static class DescriptorHelper<TData> where TData : struct
	{
		private static IDataTypeDescriptor<TData> _descriptor;

		public static IDataTypeDescriptor<TData> Descriptor
		{
			get
			{
				if (_descriptor == null)
				{
					_descriptor = DataTypeDescriptors.GetDescriptorInstance<TData>();
				}
				return _descriptor;
			}
		}
	}

	private sealed class ValueIntervalHelper<TData> : ValueIntervalHelper where TData : struct
	{
		private readonly IList<XamlElement> _selectedXamlElements;

		private readonly NullableNumericTextBox<TData> _textBox;

		private readonly PropertyIdentifierDataModel _dataModel;

		private bool _handlingPropertyRefresh;

		public ValueIntervalHelper(IList<XamlElement> selectedXamlElements, NullableNumericTextBox<TData> textBox, PropertyIdentifierDataModel dataModel, bool isEnabled)
		{
			_selectedXamlElements = selectedXamlElements;
			_textBox = textBox;
			_dataModel = dataModel;
			((Control)_textBox).IsEnabled = isEnabled;
			UpdateRibbonDisplay();
			if (_dataModel != null)
			{
				_textBox.ValueChanged += TextBoxChanged;
			}
		}

		public override void ClearEvents()
		{
			if (_textBox != null)
			{
				_textBox.ValueChanged -= TextBoxChanged;
			}
		}

		public override void UpdateRibbonDisplay()
		{
			SetNumericTextBoxToCommonValue();
		}

		private void SetNumericTextBoxToCommonValue()
		{
			_handlingPropertyRefresh = true;
			IOpComparison<TData> opComparison = DescriptorHelper<TData>.Descriptor as IOpComparison<TData>;
			TData? value = null;
			foreach (XamlElement selectedXamlElement in _selectedXamlElements)
			{
				selectedXamlElement.TryGetValueProperty<TData>(_dataModel.Identifier, out var value2);
				if (!value.HasValue)
				{
					value = value2;
				}
				else if (opComparison.Compare(value.Value, value2) != 0)
				{
					value = null;
					break;
				}
			}
			_textBox.Value = value;
			_handlingPropertyRefresh = false;
		}

		private void TextBoxChanged(object sender, ValueChangedEventArgs<TData?> e)
		{
			if (!_handlingPropertyRefresh && e.NewValue.HasValue)
			{
				_dataModel.Value = e.NewValue;
			}
		}
	}

	private static readonly PropertyIdentifier _fractionDigitCountIdentifier = new PropertyIdentifier("FractionDigitCount");

	private static readonly PropertyIdentifier _integerDigitCountIdentifier = new PropertyIdentifier("IntegerDigitCount");

	private static readonly PropertyIdentifier _rowCountIdentifier = new PropertyIdentifier("RowCount");

	private static readonly PropertyIdentifier _intervalIdentifier = new PropertyIdentifier("Interval");

	private static readonly PropertyIdentifier _mechanicalActionIdentifier = new PropertyIdentifier("MechanicalAction");

	private static readonly PropertyIdentifier _pointerInteractionModeIdentifier = new PropertyIdentifier("InteractionMode");

	private static readonly PropertyIdentifier _minimumIdentifier = new PropertyIdentifier("Minimum");

	private static readonly PropertyIdentifier _maximumIdentifier = new PropertyIdentifier("Maximum");

	private static readonly PropertyIdentifier _maximumValueIdentifier = new PropertyIdentifier("MaximumValue");

	private static readonly PropertyIdentifier _radixBaseIdentifier = new PropertyIdentifier("RadixBase");

	private static readonly PropertyIdentifier _rollIdentifier = new PropertyIdentifier("Roll");

	private static readonly PropertyIdentifier _scaleTypeIdentifier = new PropertyIdentifier("ScaleType");

	private static readonly PropertyIdentifier _valueIdentifier = new PropertyIdentifier("Value");

	private PropertyIdentifierDataModel _fractionCountDataModel;

	private PropertyIdentifierDataModel _integerCountDataModel;

	private PropertyIdentifierDataModel _bitSwitchRowCountDataModel;

	private PropertyIdentifierDataModel _intervalDataModel;

	private PropertyIdentifierDataModel _minimumDataModel;

	private PropertyIdentifierDataModel _maximumDataModel;

	private PropertyIdentifierDataModel _maximumValueDataModel;

	private PropertyIdentifierDataModel _pitchDataModel;

	private PropertyIdentifierDataModel _pointerMechanicalActionDataModel;

	private PropertyIdentifierDataModel _pointerInteractionModeDataModel;

	private PropertyIdentifierDataModel _radixBaseDataModel;

	private PropertyIdentifierDataModel _rollDataModel;

	private PropertyIdentifierDataModel _scaleArcDataModel;

	private PropertyIdentifierDataModel _speedometerScaleTypeDataModel;

	private PropertyIdentifierDataModel _valueDataModel;

	private List<FrameworkElement> _selectedElements;

	private List<XamlElement> _selectedElementModels;

	private ValueIntervalHelper _valueHelper;

	private ValueIntervalHelper _intervalHelper;

	private ValueIntervalHelper _minimumHelper;

	private ValueIntervalHelper _maximumHelper;

	private List<Element> _controlsToSelect;

	private SelectionTool _selectionTool;

	private Dictionary<FrameworkElement, TypeArrayToTDictionary<Type>> _coreAdaptableTypes;

	private static ImageSource _smallMultipleTypes = null;

	private static ImageSource _largeMultipleTypes = null;

	private static readonly PropertyIdentifier _pitchIdentifier = new PropertyIdentifier("Pitch");

	private static readonly PropertyIdentifier _scaleArcIdentifier = new PropertyIdentifier("ScaleArc");

























































































	private object Value { get; set; }

	private object Interval { get; set; }

	[Import]
	public IAdaptableControlsRegistry Registry { get; set; }

	public NumericConfigureRibbonGroup(IEnumerable<FrameworkElement> elements)
	{
		RibbonPlacementProperties.SetContextualTabName((DependencyObject)(object)this, "NumericSelectionContext");
		_selectedElements = elements.ToList();
		_selectedElementModels = elements.GetModelsForVisuals().OfType<XamlElement>().ToList();
		InitializeComponent();
	}

	public void InitializeFromElements(IEnumerable<FrameworkElement> elements)
	{
		_selectedElements = elements.ToList();
		_selectedElementModels = elements.GetModelsForVisuals().OfType<XamlElement>().ToList();
		InitializeControls();
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		InitializeControls();
	}

	private void InitializeControls()
	{
		InitializeValueAndInterval();
		InitializeRange();
		InitializePositiveNumericsMaximum();
		InitializeDigitCounts();
		InitializeBitSwitchSettings();
		InitializePitchAndRoll();
		InitializeRadix();
		InitializePointerMechanicalAction();
		InitializeStartAndSweepAngles();
		InitializeNumericRepresentation();
		InitializeSpeedeomterScaleType();
	}

	private void PropertyDataModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (string.Equals(e.PropertyName, "Value", StringComparison.CurrentCulture))
		{
			if (sender == _radixBaseDataModel)
			{
				UpdateRadixVisual();
			}
			else if (sender == _pointerMechanicalActionDataModel || sender == _pointerInteractionModeDataModel)
			{
				UpdatePointerMechanicalActionVisual();
			}
			else if (sender == _minimumDataModel || sender == _maximumDataModel)
			{
				UpdateRangeVisuals();
			}
			else if (sender == _intervalDataModel)
			{
				UpdateIntervalVisuals();
			}
			else if (sender == _valueDataModel)
			{
				UpdateValueVisuals();
			}
		}
	}

	private List<XamlElement> AdjustVisibilityAndIsEnabledForControls(Func<FrameworkElement, bool> elementMeetsRequirements, UIElement settingsContainer, params Control[] setters)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		List<XamlElement> list = new List<XamlElement>();
		bool isEnabled = true;
		Visibility visibility = (Visibility)1;
		for (int i = 0; i < _selectedElements.Count; i++)
		{
			FrameworkElement arg = _selectedElements[i];
			XamlElement xamlElement = _selectedElementModels[i];
			if (xamlElement != null && elementMeetsRequirements(arg))
			{
				list.Add(xamlElement);
				visibility = (Visibility)0;
			}
			else
			{
				isEnabled = false;
			}
		}
		settingsContainer.Visibility = visibility;
		foreach (Control val in setters)
		{
			val.IsEnabled = isEnabled;
		}
		return list;
	}

	private void InitializePitchAndRoll()
	{
		Func<FrameworkElement, bool> elementMeetsRequirements = (FrameworkElement control) => control is AttitudeIndicator;
		List<XamlElement> list = AdjustVisibilityAndIsEnabledForControls(elementMeetsRequirements, (UIElement)(object)_attitudeIndicatorSettings, _rollInput, _pitchInput);
		if (list.Count > 0)
		{
			_rollDataModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_rollInput, list, _rollIdentifier);
			_pitchDataModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_pitchInput, list, _pitchIdentifier);
		}
	}

	private void InitializeBitSwitchSettings()
	{
		Func<FrameworkElement, bool> elementMeetsRequirements = (FrameworkElement element) => NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(((object)element).GetType(), typeof(BitSwitchNumeric<>));
		List<XamlElement> list = AdjustVisibilityAndIsEnabledForControls(elementMeetsRequirements, (UIElement)(object)_bitSwitchSettings, _bitSwitchRowCount);
		if (list.Count > 0)
		{
			_bitSwitchRowCountDataModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_bitSwitchRowCount, list, _rowCountIdentifier);
		}
	}

	private void InitializePositiveNumericsMaximum()
	{
		Func<FrameworkElement, bool> elementMeetsRequirements = (FrameworkElement control) => control is VehicleNumericControl;
		List<XamlElement> list = AdjustVisibilityAndIsEnabledForControls(elementMeetsRequirements, (UIElement)(object)_maximumValueSettings, _maximumValueBox);
		if (list.Count > 0)
		{
			_maximumValueDataModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_maximumValueBox, list, _maximumValueIdentifier);
		}
	}

	private void InitializeDigitCounts()
	{
		Func<FrameworkElement, bool> elementMeetsRequirements = (FrameworkElement control) => control is Odometer;
		List<XamlElement> list = AdjustVisibilityAndIsEnabledForControls(elementMeetsRequirements, (UIElement)(object)_odometerSettings, _integerCountInput, _fractionCountInput);
		if (list.Count > 0)
		{
			_integerCountDataModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_integerCountInput, list, _integerDigitCountIdentifier);
			_fractionCountDataModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_fractionCountInput, list, _fractionDigitCountIdentifier);
		}
	}

	private void InitializeRadix()
	{
		Func<FrameworkElement, bool> elementMeetsRequirements = (FrameworkElement element) => NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(((object)element).GetType(), typeof(RadixNumericTextBox<>));
		List<XamlElement> list = AdjustVisibilityAndIsEnabledForControls(elementMeetsRequirements, (UIElement)(object)_radixButton, (Control)_radixButton);
		if (list.Count > 0)
		{
			_radixBaseDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(list, _radixBaseIdentifier, PropertyDataModelPropertyChanged);
			UpdateRadixVisual();
		}
	}

	private void InitializeSpeedeomterScaleType()
	{
		Func<FrameworkElement, bool> elementMeetsRequirements = (FrameworkElement element) => element is Speedometer;
		List<XamlElement> list = AdjustVisibilityAndIsEnabledForControls(elementMeetsRequirements, (UIElement)(object)_speedometerSettings, (Control)_speedometerScaleType);
		if (list.Count > 0)
		{
			if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)_speedometerScaleType).Items).Count == 0)
			{
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)_speedometerScaleType).Items).Add((object)SpeedometerScaleType.Mph);
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)_speedometerScaleType).Items).Add((object)SpeedometerScaleType.Kph);
			}
			_speedometerScaleTypeDataModel = RibbonGroupHelper.AttemptToGetDataModel((FrameworkElement)(object)_speedometerScaleType, list, _scaleTypeIdentifier);
		}
	}

	private void InitializePointerMechanicalAction()
	{
		Func<FrameworkElement, bool> elementMeetsRequirements = (FrameworkElement element) => NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(((object)element).GetType(), typeof(NumericPointer<, >));
		List<XamlElement> list = AdjustVisibilityAndIsEnabledForControls(elementMeetsRequirements, (UIElement)(object)_pointerMechanicalAction, (Control)_pointerMechanicalAction);
		if (list.Count > 0 && list.Count == _selectedElementModels.Count)
		{
			_pointerInteractionModeDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(list, _pointerInteractionModeIdentifier, PropertyDataModelPropertyChanged);
			_pointerMechanicalActionDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(list, _mechanicalActionIdentifier, PropertyDataModelPropertyChanged);
			UpdatePointerMechanicalActionVisual();
		}
		else
		{
			_pointerInteractionModeDataModel = null;
			_pointerMechanicalActionDataModel = null;
		}
	}

	private void InitializeStartAndSweepAngles()
	{
		Func<FrameworkElement, bool> elementMeetsRequirements = (FrameworkElement element) => NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(((object)element).GetType(), typeof(Gauge<>), typeof(Knob<>));
		List<XamlElement> list = AdjustVisibilityAndIsEnabledForControls(elementMeetsRequirements, (UIElement)(object)_scaleArcSettings, _angleStart, _angleSweep);
		if (list.Count > 0)
		{
			_scaleArcDataModel = ArcSweepDataModel.GetCreator().AttemptToCreate(list, _scaleArcIdentifier);
			((FrameworkElement)_angleStart).DataContext = _scaleArcDataModel;
			((FrameworkElement)_angleSweep).DataContext = _scaleArcDataModel;
		}
	}

	private void InitializeRange()
	{
		_minimumDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(_selectedElementModels, _minimumIdentifier, PropertyDataModelPropertyChanged);
		_maximumDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(_selectedElementModels, _maximumIdentifier, PropertyDataModelPropertyChanged);
		if (_minimumHelper != null)
		{
			_minimumHelper.ClearEvents();
		}
		if (_maximumHelper != null)
		{
			_maximumHelper.ClearEvents();
		}
		int num = 0;
		HashSet<Type> hashSet = new HashSet<Type>();
		Type type = null;
		bool flag = true;
		for (int i = 0; i < _selectedElements.Count; i++)
		{
			Type type2 = ((object)_selectedElements[i]).GetType();
			bool flag2 = NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(type2, typeof(NumericTextBase<, >));
			bool flag3 = !flag2 && NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(type2, typeof(FiniteNumericControl<, >));
			if (flag2 || flag3)
			{
				num++;
				flag &= !flag3;
				if (hashSet.Count < 2)
				{
					type = Registry.GetGenericArgsUsedToConstructType(type2)[0];
					hashSet.Add(type);
				}
			}
		}
		if (num == 0)
		{
			((UIElement)_rangeSettings).Visibility = (Visibility)1;
			return;
		}
		((UIElement)_rangeDouble).Visibility = (Visibility)1;
		((UIElement)_rangeSingle).Visibility = (Visibility)1;
		((UIElement)_rangeInt64).Visibility = (Visibility)1;
		((UIElement)_rangeInt32).Visibility = (Visibility)1;
		((UIElement)_rangeInt16).Visibility = (Visibility)1;
		((UIElement)_rangeInt8).Visibility = (Visibility)1;
		((UIElement)_rangeUInt64).Visibility = (Visibility)1;
		((UIElement)_rangeUInt32).Visibility = (Visibility)1;
		((UIElement)_rangeUInt16).Visibility = (Visibility)1;
		((UIElement)_rangeUInt8).Visibility = (Visibility)1;
		((UIElement)_rangeSettings).Visibility = (Visibility)0;
		if (num < _selectedElements.Count || hashSet.Count != 1)
		{
			((UIElement)_rangeDouble).Visibility = (Visibility)0;
			((Control)_minimumBoxDouble).IsEnabled = false;
			((Control)_maximumBoxDouble).IsEnabled = false;
			_minimumBoxDouble.Value = null;
			_maximumBoxDouble.Value = null;
		}
		else if ((object)type == typeof(double))
		{
			((UIElement)_rangeDouble).Visibility = (Visibility)0;
			_minimumHelper = new ValueIntervalHelper<double>(_selectedElementModels, _minimumBoxDouble, _minimumDataModel, isEnabled: true);
			_maximumHelper = new ValueIntervalHelper<double>(_selectedElementModels, _maximumBoxDouble, _maximumDataModel, isEnabled: true);
		}
		else if ((object)type == typeof(float))
		{
			((UIElement)_rangeSingle).Visibility = (Visibility)0;
			_minimumHelper = new ValueIntervalHelper<float>(_selectedElementModels, _minimumBoxSingle, _minimumDataModel, isEnabled: true);
			_maximumHelper = new ValueIntervalHelper<float>(_selectedElementModels, _maximumBoxSingle, _maximumDataModel, isEnabled: true);
		}
		else if ((object)type == typeof(long))
		{
			((UIElement)_rangeInt64).Visibility = (Visibility)0;
			_minimumHelper = new ValueIntervalHelper<long>(_selectedElementModels, _minimumBoxInt64, _minimumDataModel, isEnabled: true);
			_maximumHelper = new ValueIntervalHelper<long>(_selectedElementModels, _maximumBoxInt64, _maximumDataModel, isEnabled: true);
		}
		else if ((object)type == typeof(int))
		{
			((UIElement)_rangeInt32).Visibility = (Visibility)0;
			_minimumHelper = new ValueIntervalHelper<int>(_selectedElementModels, _minimumBoxInt32, _minimumDataModel, isEnabled: true);
			_maximumHelper = new ValueIntervalHelper<int>(_selectedElementModels, _maximumBoxInt32, _maximumDataModel, isEnabled: true);
		}
		else if ((object)type == typeof(short))
		{
			((UIElement)_rangeInt16).Visibility = (Visibility)0;
			_minimumHelper = new ValueIntervalHelper<short>(_selectedElementModels, _minimumBoxInt16, _minimumDataModel, isEnabled: true);
			_maximumHelper = new ValueIntervalHelper<short>(_selectedElementModels, _maximumBoxInt16, _maximumDataModel, isEnabled: true);
		}
		else if ((object)type == typeof(sbyte))
		{
			((UIElement)_rangeInt8).Visibility = (Visibility)0;
			_minimumHelper = new ValueIntervalHelper<sbyte>(_selectedElementModels, _minimumBoxInt8, _minimumDataModel, isEnabled: true);
			_maximumHelper = new ValueIntervalHelper<sbyte>(_selectedElementModels, _maximumBoxInt8, _maximumDataModel, isEnabled: true);
		}
		else if ((object)type == typeof(ulong))
		{
			((UIElement)_rangeUInt64).Visibility = (Visibility)0;
			_minimumHelper = new ValueIntervalHelper<ulong>(_selectedElementModels, _minimumBoxUInt64, _minimumDataModel, isEnabled: true);
			_maximumHelper = new ValueIntervalHelper<ulong>(_selectedElementModels, _maximumBoxUInt64, _maximumDataModel, isEnabled: true);
		}
		else if ((object)type == typeof(uint))
		{
			((UIElement)_rangeUInt32).Visibility = (Visibility)0;
			_minimumHelper = new ValueIntervalHelper<uint>(_selectedElementModels, _minimumBoxUInt32, _minimumDataModel, isEnabled: true);
			_maximumHelper = new ValueIntervalHelper<uint>(_selectedElementModels, _maximumBoxUInt32, _maximumDataModel, isEnabled: true);
		}
		else if ((object)type == typeof(ushort))
		{
			((UIElement)_rangeUInt16).Visibility = (Visibility)0;
			_minimumHelper = new ValueIntervalHelper<ushort>(_selectedElementModels, _minimumBoxUInt16, _minimumDataModel, isEnabled: true);
			_maximumHelper = new ValueIntervalHelper<ushort>(_selectedElementModels, _maximumBoxUInt16, _maximumDataModel, isEnabled: true);
		}
		else if ((object)type == typeof(byte))
		{
			((UIElement)_rangeUInt8).Visibility = (Visibility)0;
			_minimumHelper = new ValueIntervalHelper<byte>(_selectedElementModels, _minimumBoxUInt8, _minimumDataModel, isEnabled: true);
			_maximumHelper = new ValueIntervalHelper<byte>(_selectedElementModels, _maximumBoxUInt8, _maximumDataModel, isEnabled: true);
		}
		UpdateRangeVisuals();
	}

	private void UpdateRangeVisuals()
	{
		if (_minimumHelper != null)
		{
			_minimumHelper.UpdateRibbonDisplay();
		}
		if (_maximumHelper != null)
		{
			_maximumHelper.UpdateRibbonDisplay();
		}
	}

	private void InitializeValueAndInterval()
	{
		_valueDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(_selectedElementModels, _valueIdentifier, PropertyDataModelPropertyChanged);
		_intervalDataModel = PropertyIdentifierDataModel.GetCreator().AttemptToCreate(_selectedElementModels, _intervalIdentifier, PropertyDataModelPropertyChanged);
		if (_valueHelper != null)
		{
			_valueHelper.ClearEvents();
		}
		if (_intervalHelper != null)
		{
			_intervalHelper.ClearEvents();
		}
		int num = 0;
		HashSet<Type> hashSet = new HashSet<Type>();
		Type type = null;
		for (int i = 0; i < _selectedElements.Count; i++)
		{
			Type type2 = ((object)_selectedElements[i]).GetType();
			if (NumericRibbonHelpers.TypeInheritsFromAnyGenericDefinition(type2, typeof(NumericControl<, >)))
			{
				num++;
				if (hashSet.Count < 2)
				{
					type = Registry.GetGenericArgsUsedToConstructType(type2)[0];
					hashSet.Add(type);
				}
			}
		}
		if (num == 0)
		{
			((UIElement)_valueIntervalSettings).Visibility = (Visibility)1;
			return;
		}
		((UIElement)_valueIntervalSettings).Visibility = (Visibility)0;
		((UIElement)_coreDouble).Visibility = (Visibility)1;
		((UIElement)_coreSingle).Visibility = (Visibility)1;
		((UIElement)_coreInt64).Visibility = (Visibility)1;
		((UIElement)_coreInt32).Visibility = (Visibility)1;
		((UIElement)_coreInt16).Visibility = (Visibility)1;
		((UIElement)_coreInt8).Visibility = (Visibility)1;
		((UIElement)_coreUInt64).Visibility = (Visibility)1;
		((UIElement)_coreUInt32).Visibility = (Visibility)1;
		((UIElement)_coreUInt16).Visibility = (Visibility)1;
		((UIElement)_coreUInt8).Visibility = (Visibility)1;
		if (num < _selectedElements.Count || hashSet.Count != 1)
		{
			((UIElement)_coreDouble).Visibility = (Visibility)0;
			((Control)_intervalBoxDouble).IsEnabled = false;
			((Control)_valueBoxDouble).IsEnabled = false;
			_intervalBoxDouble.Value = null;
			_valueBoxDouble.Value = null;
		}
		else
		{
			bool isEnabled = !_selectedElementModels.Any((XamlElement x) => x.Parent is DataTemplateProxy);
			if ((object)type == typeof(double))
			{
				((UIElement)_coreDouble).Visibility = (Visibility)0;
				_valueHelper = new ValueIntervalHelper<double>(_selectedElementModels, _valueBoxDouble, _valueDataModel, isEnabled);
				_intervalHelper = new ValueIntervalHelper<double>(_selectedElementModels, _intervalBoxDouble, _intervalDataModel, isEnabled: true);
			}
			else if ((object)type == typeof(float))
			{
				((UIElement)_coreSingle).Visibility = (Visibility)0;
				_valueHelper = new ValueIntervalHelper<float>(_selectedElementModels, _valueBoxSingle, _valueDataModel, isEnabled);
				_intervalHelper = new ValueIntervalHelper<float>(_selectedElementModels, _intervalBoxSingle, _intervalDataModel, isEnabled: true);
			}
			else if ((object)type == typeof(long))
			{
				((UIElement)_coreInt64).Visibility = (Visibility)0;
				_valueHelper = new ValueIntervalHelper<long>(_selectedElementModels, _valueBoxInt64, _valueDataModel, isEnabled);
				_intervalHelper = new ValueIntervalHelper<long>(_selectedElementModels, _intervalBoxInt64, _intervalDataModel, isEnabled: true);
			}
			else if ((object)type == typeof(int))
			{
				((UIElement)_coreInt32).Visibility = (Visibility)0;
				_valueHelper = new ValueIntervalHelper<int>(_selectedElementModels, _valueBoxInt32, _valueDataModel, isEnabled);
				_intervalHelper = new ValueIntervalHelper<int>(_selectedElementModels, _intervalBoxInt32, _intervalDataModel, isEnabled: true);
			}
			else if ((object)type == typeof(short))
			{
				((UIElement)_coreInt16).Visibility = (Visibility)0;
				_valueHelper = new ValueIntervalHelper<short>(_selectedElementModels, _valueBoxInt16, _valueDataModel, isEnabled);
				_intervalHelper = new ValueIntervalHelper<short>(_selectedElementModels, _intervalBoxInt16, _intervalDataModel, isEnabled: true);
			}
			else if ((object)type == typeof(sbyte))
			{
				((UIElement)_coreInt8).Visibility = (Visibility)0;
				_valueHelper = new ValueIntervalHelper<sbyte>(_selectedElementModels, _valueBoxInt8, _valueDataModel, isEnabled);
				_intervalHelper = new ValueIntervalHelper<sbyte>(_selectedElementModels, _intervalBoxInt8, _intervalDataModel, isEnabled: true);
			}
			else if ((object)type == typeof(ulong))
			{
				((UIElement)_coreUInt64).Visibility = (Visibility)0;
				_valueHelper = new ValueIntervalHelper<ulong>(_selectedElementModels, _valueBoxUInt64, _valueDataModel, isEnabled);
				_intervalHelper = new ValueIntervalHelper<ulong>(_selectedElementModels, _intervalBoxUInt64, _intervalDataModel, isEnabled: true);
			}
			else if ((object)type == typeof(uint))
			{
				((UIElement)_coreUInt32).Visibility = (Visibility)0;
				_valueHelper = new ValueIntervalHelper<uint>(_selectedElementModels, _valueBoxUInt32, _valueDataModel, isEnabled);
				_intervalHelper = new ValueIntervalHelper<uint>(_selectedElementModels, _intervalBoxUInt32, _intervalDataModel, isEnabled: true);
			}
			else if ((object)type == typeof(ushort))
			{
				((UIElement)_coreUInt16).Visibility = (Visibility)0;
				_valueHelper = new ValueIntervalHelper<ushort>(_selectedElementModels, _valueBoxUInt16, _valueDataModel, isEnabled);
				_intervalHelper = new ValueIntervalHelper<ushort>(_selectedElementModels, _intervalBoxUInt16, _intervalDataModel, isEnabled: true);
			}
			else if ((object)type == typeof(byte))
			{
				((UIElement)_coreUInt8).Visibility = (Visibility)0;
				_valueHelper = new ValueIntervalHelper<byte>(_selectedElementModels, _valueBoxUInt8, _valueDataModel, isEnabled);
				_intervalHelper = new ValueIntervalHelper<byte>(_selectedElementModels, _intervalBoxUInt8, _intervalDataModel, isEnabled: true);
			}
		}
		UpdateValueVisuals();
		UpdateIntervalVisuals();
	}

	private void UpdateValueVisuals()
	{
		if (_valueHelper != null)
		{
			_valueHelper.UpdateRibbonDisplay();
		}
	}

	private void UpdateIntervalVisuals()
	{
		if (_intervalHelper != null)
		{
			_intervalHelper.UpdateRibbonDisplay();
		}
	}

	private void GetAdaptations(out Dictionary<FrameworkElement, TypeArrayToTDictionary<Type>> coreAdaptableTypes, out TypeArrayToTDictionary<bool> commonTypesSet)
	{
		if (Registry == null)
		{
			coreAdaptableTypes = null;
			commonTypesSet = null;
			return;
		}
		coreAdaptableTypes = new Dictionary<FrameworkElement, TypeArrayToTDictionary<Type>>();
		commonTypesSet = new TypeArrayToTDictionary<bool>();
		bool flag = true;
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			TypeArrayToTDictionary<Type> typeArrayToTDictionary = new TypeArrayToTDictionary<Type>();
			Collection<Type> adaptableTypes = Registry.GetAdaptableTypes(((object)selectedElement).GetType());
			if (adaptableTypes != null)
			{
				foreach (Type item in adaptableTypes)
				{
					Type[] genericArgsUsedToConstructType = Registry.GetGenericArgsUsedToConstructType(item);
					typeArrayToTDictionary[genericArgsUsedToConstructType] = item;
				}
			}
			coreAdaptableTypes[selectedElement] = typeArrayToTDictionary;
			if (flag)
			{
				foreach (KeyValuePair<Type[], Type> item2 in typeArrayToTDictionary)
				{
					commonTypesSet[item2.Key] = true;
				}
				flag = false;
				continue;
			}
			Collection<Type[]> collection = new Collection<Type[]>();
			foreach (KeyValuePair<Type[], bool> item3 in commonTypesSet)
			{
				if (!typeArrayToTDictionary.ContainsKey(item3.Key))
				{
					collection.Add(item3.Key);
				}
			}
			foreach (Type[] item4 in collection)
			{
				commonTypesSet[item4] = false;
			}
			foreach (KeyValuePair<Type[], Type> item5 in typeArrayToTDictionary)
			{
				if (!commonTypesSet.ContainsKey(item5.Key))
				{
					commonTypesSet[item5.Key] = false;
				}
			}
		}
		if (Enumerable.Count(commonTypesSet) <= 1 || commonTypesSet.Values.Where((bool a) => a).Count() == 0)
		{
			coreAdaptableTypes = null;
			commonTypesSet = null;
		}
	}

	private static string TypeMenuOrder(Type[] genericArgs)
	{
		string text = string.Empty;
		foreach (Type type in genericArgs)
		{
			text += TypeToUserDisplayableStringConverter.TypeMenuOrder(type);
		}
		return text;
	}

	private static string PrettyPrintGenericArgs(Type[] genericArgs)
	{
		string text = string.Empty;
		foreach (Type type in genericArgs)
		{
			if (!string.IsNullOrEmpty(text))
			{
				text += ", ";
			}
			text += TypeToUserDisplayableStringConverter.ToDisplayString(type, TypeStringFormat.Long);
		}
		if (genericArgs.Count() > 1)
		{
			return "[" + text + "]";
		}
		return text;
	}

	private ImageSource ImageForGenericArgs(Type[] genericArgs, bool smallImage)
	{
		switch (genericArgs.Count())
		{
		case 1:
			if (!smallImage)
			{
				return DataTypeImages.GetLargeImage(genericArgs[0]);
			}
			return DataTypeImages.GetSmallImage(genericArgs[0]);
		case 0:
			return null;
		default:
			if (smallImage)
			{
				if (_smallMultipleTypes == null)
				{
					_smallMultipleTypes = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Resources/datatype.multipletypes_16.png");
				}
				return _smallMultipleTypes;
			}
			if (_largeMultipleTypes == null)
			{
				_largeMultipleTypes = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Resources/datatype.multipletypes_32.png");
			}
			return _largeMultipleTypes;
		}
	}

	private void InitializeNumericRepresentation()
	{
		GetAdaptations(out _coreAdaptableTypes, out var commonTypesSet);
		((Control)_numericTypeButton).IsEnabled = _coreAdaptableTypes != null;
		List<Type[]> list = new List<Type[]>();
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			Type[] genericArgsUsedToConstructTypeForNumericRepresentation = GetGenericArgsUsedToConstructTypeForNumericRepresentation(selectedElement);
			if (!RepresentationsIncludesGenericArgs(list, genericArgsUsedToConstructTypeForNumericRepresentation))
			{
				list.Add(genericArgsUsedToConstructTypeForNumericRepresentation);
			}
		}
		if (((Control)_numericTypeButton).IsEnabled)
		{
			NationalInstruments.ShellControls.Ribbon.RibbonPopup ribbonPopup = new NationalInstruments.ShellControls.Ribbon.RibbonPopup();
			foreach (KeyValuePair<Type[], bool> item in commonTypesSet.OrderBy((KeyValuePair<Type[], bool> t) => TypeMenuOrder(t.Key)))
			{
				RibbonButton ribbonButton = new RibbonButton();
				ribbonButton.Text = PrettyPrintGenericArgs(item.Key);
				ribbonButton.IsChecked = RepresentationsIncludesGenericArgs(list, item.Key);
				((FrameworkElement)ribbonButton).Tag = item.Key;
				ribbonButton.Size = RibbonItemSize.Medium;
				((Control)ribbonButton).HorizontalContentAlignment = (HorizontalAlignment)0;
				((Control)ribbonButton).IsEnabled = item.Value;
				ribbonButton.Activate += ChangeRepresentationMenuActivate;
				ribbonButton.SmallImage = ImageForGenericArgs(item.Key, smallImage: true);
				if (ribbonButton.IsChecked)
				{
					_numericTypeButton.LargeImage = ImageForGenericArgs(item.Key, smallImage: false);
				}
				((PresentationFrameworkCollection<object>)(object)((ItemsControl)ribbonPopup).Items).Add((object)ribbonButton);
			}
			if (Enumerable.Count(list) > 1)
			{
				_numericTypeButton.LargeImage = DataTypeImages.GetLargeMixedTypesImage();
			}
			((ContentControl)_numericTypeButton).Content = ribbonPopup;
		}
		else if (Enumerable.Count(list) > 1)
		{
			_numericTypeButton.LargeImage = DataTypeImages.GetLargeMixedTypesImage();
		}
		else
		{
			_numericTypeButton.LargeImage = ImageForGenericArgs(list[0], smallImage: false);
		}
	}

	private Type[] GetGenericArgsUsedToConstructTypeForNumericRepresentation(FrameworkElement f)
	{
		Type type = ((object)f).GetType();
		if (f is AttitudeIndicator || typeof(VehicleNumericControl).IsAssignableFrom(type))
		{
			return new Type[1] { typeof(double) };
		}
		return Registry.GetGenericArgsUsedToConstructType(type);
	}

	private static bool RepresentationsIncludesGenericArgs(List<Type[]> representations, Type[] findThis)
	{
		bool result = false;
		foreach (Type[] representation in representations)
		{
			if (Enumerable.SequenceEqual(findThis, representation))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private void ChangeRepresentationMenuActivate(object sender, ActivateEventArgs e)
	{
		RibbonButton ribbonButton = sender as RibbonButton;
		ChangeRepresentation(ribbonButton, (Type[])((FrameworkElement)ribbonButton).Tag);
	}

	private void ChangeRepresentation(RibbonButton sender, Type[] selectedType)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Expected Obj, but got Unknown
		FrontPanel firstAncestorOfType = _selectedElementModels[0].GetFirstAncestorOfType<FrontPanel>();
		_selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)_selectedElements[0]);
		if (firstAncestorOfType == null || _selectionTool == null)
		{
			return;
		}
		HashSet<string> hashSet = new HashSet<string>();
		for (int i = 0; i < _selectedElements.Count; i++)
		{
			Type[] genericArgsUsedToConstructTypeForNumericRepresentation = GetGenericArgsUsedToConstructTypeForNumericRepresentation(_selectedElements[i]);
			if (!Enumerable.SequenceEqual(selectedType, genericArgsUsedToConstructTypeForNumericRepresentation))
			{
				hashSet.Add(_selectedElementModels[i].XamlName);
			}
		}
		_controlsToSelect = new List<Element>();
		foreach (XamlElement item in firstAncestorOfType.GetSelfAndDescendantsDepthFirst(null).OfType<XamlElement>())
		{
			if (hashSet.Contains(item.XamlName))
			{
				_controlsToSelect.Add(item);
			}
		}
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)_selectionTool);
		DesignerEditControl.AddModelVisualAddedHandler((DependencyObject)(object)designer, OnModelVisualAdded);
		NumericRibbonHelpers.ChangeNumericRepresentation(_selectedElements, ((FrameworkElement)sender).Tag as Type[], _coreAdaptableTypes);
	}

	private void OnModelVisualAdded(object sender, RoutedEventArgs e)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		if (_controlsToSelect.Count > 0)
		{
			_selectionTool.SelectItem(_controlsToSelect[0], deselectOthers: false);
			_controlsToSelect.RemoveAt(0);
		}
		if (_controlsToSelect.Count == 0)
		{
			_ = (ModelVisualAddedEventArgs)(object)e;
			object originalSource = e.GetOriginalSource();
			FrameworkElement source = (FrameworkElement)((originalSource is FrameworkElement) ? originalSource : null);
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)source);
			DesignerEditControl.RemoveModelVisualAddedHandler((DependencyObject)(object)designer, OnModelVisualAdded);
			_selectionTool = null;
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		((FrameworkElement)this).DataContext = this;
	}

	private void UpdateRadixVisual()
	{
		if (!((Control)_radixButton).IsEnabled || _radixBaseDataModel == null)
		{
			return;
		}
		_numericFormatDecimalCheck.IsChecked = false;
		_numericFormatBinaryCheck.IsChecked = false;
		_numericFormatOctalCheck.IsChecked = false;
		_numericFormatHexadecimalCheck.IsChecked = false;
		foreach (XamlElement selectedElementModel in _selectedElementModels)
		{
			if (selectedElementModel.TryGetValueProperty<RadixBase>(_radixBaseIdentifier, out var value))
			{
				switch (value)
				{
				case RadixBase.Decimal:
					_numericFormatDecimalCheck.IsChecked = true;
					break;
				case RadixBase.Binary:
					_numericFormatBinaryCheck.IsChecked = true;
					break;
				case RadixBase.Hexadecimal:
					_numericFormatHexadecimalCheck.IsChecked = true;
					break;
				case RadixBase.Octal:
					_numericFormatOctalCheck.IsChecked = true;
					break;
				}
			}
		}
	}

	private void MenuItemRadixActivate(object sender, ActivateEventArgs e)
	{
		if (sender == _numericFormatDecimalCheck)
		{
			_radixBaseDataModel.Value = RadixBase.Decimal;
		}
		else if (sender == _numericFormatBinaryCheck)
		{
			_radixBaseDataModel.Value = RadixBase.Binary;
		}
		else if (sender == _numericFormatOctalCheck)
		{
			_radixBaseDataModel.Value = RadixBase.Octal;
		}
		else if (sender == _numericFormatHexadecimalCheck)
		{
			_radixBaseDataModel.Value = RadixBase.Hexadecimal;
		}
	}

	private void UpdatePointerMechanicalActionVisual()
	{
		if (_pointerMechanicalActionDataModel == null || _pointerInteractionModeDataModel == null)
		{
			return;
		}
		bool flag = _pointerInteractionModeDataModel.DistinctValues.Cast<NumericPointerInteractionModes>().All((NumericPointerInteractionModes mode) => mode != NumericPointerInteractionModes.ReadOnly);
		((Control)_pointerMechanicalAction).IsEnabled = flag;
		if (!flag)
		{
			return;
		}
		_changeWhileDragging.IsChecked = false;
		_changeWhenReleased.IsChecked = false;
		_changeUntilReleased.IsChecked = false;
		foreach (XamlElement selectedElementModel in _selectedElementModels)
		{
			if (selectedElementModel.TryGetValueProperty<MechanicalAction>(_mechanicalActionIdentifier, out var value))
			{
				switch (value)
				{
				case MechanicalAction.SwitchWhileDragging:
					_changeWhileDragging.IsChecked = true;
					break;
				case MechanicalAction.SwitchWhenReleased:
					_changeWhenReleased.IsChecked = true;
					break;
				case MechanicalAction.SwitchUntilReleased:
					_changeUntilReleased.IsChecked = true;
					break;
				}
			}
		}
	}

	private void MenuItemMechanicalActionActivate(object sender, ActivateEventArgs e)
	{
		if (sender == _changeWhenReleased)
		{
			_pointerMechanicalActionDataModel.Value = MechanicalAction.SwitchWhenReleased;
		}
		else if (sender == _changeUntilReleased)
		{
			_pointerMechanicalActionDataModel.Value = MechanicalAction.SwitchUntilReleased;
		}
		else if (sender == _changeWhileDragging)
		{
			_pointerMechanicalActionDataModel.Value = MechanicalAction.SwitchWhileDragging;
		}
	}

}
