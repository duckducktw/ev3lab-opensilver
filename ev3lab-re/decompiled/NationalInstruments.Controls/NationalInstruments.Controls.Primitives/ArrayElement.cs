using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives;

[TemplateVisualState(Name = "Allocated", GroupName = "AllocationStates")]
[TemplateVisualState(Name = "UnallocatedActive", GroupName = "AllocationStates")]
[TemplateVisualState(Name = "UnallocatedInactive", GroupName = "AllocationStates")]
public class ArrayElement : Control
{
	private const string AllocatedStateName = "Allocated";

	private const string UnallocatedInactiveStateName = "UnallocatedInactive";

	private const string UnallocatedActiveStateName = "UnallocatedActive";

	private const string AllocatedGroupName = "AllocationStates";

	private bool _editMode;

	public static readonly DependencyProperty ElementDataProperty;

	public static readonly DependencyProperty ElementTemplateProperty;

	private static readonly DependencyProperty IsAllocatedPropertyKey;

	internal static readonly DependencyProperty IsAllocatedProperty;

	internal bool IsEditing => _editMode;

	public ArrayElementDataWrapper ElementData
	{
		get
		{
			return (ArrayElementDataWrapper)((DependencyObject)this).GetValue(ElementDataProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ElementDataProperty, (object)value);
		}
	}

	public bool IsAllocated
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsAllocatedProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(IsAllocatedPropertyKey, (object)value);
		}
	}

	public DataTemplate ElementTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(ElementTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ElementTemplateProperty, (object)value);
		}
	}

	private void InitializeInstance()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		KeyEventHandler val = OnKeyDown;
		((UIElement)this).AddHandler(UIElement.KeyDownEvent, (Delegate)(object)val, true);
	}

	private void OnKeyDown(object sender, KeyEventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		object originalSource = ((RoutedEventArgs)e).OriginalSource;
		TextBox val = (TextBox)((originalSource is TextBox) ? originalSource : null);
		if (val != null && !val.IsReadOnly)
		{
			if ((int)e.Key == 8)
			{
				_editMode = false;
			}
			else if (!IgnoreKey(e.Key))
			{
				_editMode = true;
			}
			GoToState(useTransitions: true);
		}
	}

	protected override void OnLostFocus(RoutedEventArgs e)
	{
		if (_editMode && ElementData != null)
		{
			ElementData.IsAllocated = true;
		}
		_editMode = false;
		base.OnLostFocus(e);
		GoToState(useTransitions: true);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "ArrayElement owns ElementData.")]
	private void OnElementDataChanged(ArrayElementDataWrapper oldValue, ArrayElementDataWrapper newValue)
	{
		if (oldValue != null)
		{
			oldValue.PropertyChanged -= OnElementDataPropertyChanged;
		}
		if (newValue != null)
		{
			newValue.PropertyChanged += OnElementDataPropertyChanged;
			IsAllocated = newValue.IsAllocated;
		}
		else
		{
			IsAllocated = false;
		}
	}

	internal void EndEdit()
	{
		if (IsEditing)
		{
			bool isTabStop = ((Control)this).IsTabStop;
			((Control)this).IsTabStop = true;
			((Control)this).Focus();
			((Control)this).IsTabStop = isTabStop;
		}
	}

	private void OnElementDataPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "IsAllocated")
		{
			IsAllocated = ElementData.IsAllocated;
		}
	}

	public override string ToString()
	{
		return "{0}: ElementData={{{1}}}".FormatWithCurrentCulture(((object)this).GetType().Name, ElementData);
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		GoToState(useTransitions: false);
	}

	private void OnIsAllocatedChanged()
	{
		GoToState(useTransitions: true);
	}

	private static bool IgnoreKey(Key key)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected I4, but got Unknown
		switch ((int)key - 2)
		{
		case 0:
		case 8:
		case 9:
		case 10:
		case 11:
		case 12:
		case 13:
		case 14:
		case 15:
			return true;
		default:
			return false;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "useTransitions", Justification = "TODO: update WPF to use VisualStateManager")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO: update WPF to use VisualStateManager")]
	private void GoToState(bool useTransitions)
	{
		if (IsAllocated)
		{
			VisualStateManager.GoToState((Control)(object)this, "Allocated", useTransitions);
		}
		else if (_editMode)
		{
			VisualStateManager.GoToState((Control)(object)this, "UnallocatedActive", useTransitions);
		}
		else
		{
			VisualStateManager.GoToState((Control)(object)this, "UnallocatedInactive", useTransitions);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ArrayElement()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		ElementTemplateProperty = DependencyProperty.Register("ElementTemplate", typeof(DataTemplate), typeof(ArrayElement), new PropertyMetadata((object)null));
		ElementDataProperty = DependencyProperty.Register("ElementData", typeof(ArrayElementDataWrapper), typeof(ArrayElement), new PropertyMetadata((object)null, (PropertyChangedCallback)ElementDataChangedShim));
		IsAllocatedPropertyKey = DependencyProperty.Register("IsAllocated", typeof(bool), typeof(ArrayElement), new PropertyMetadata((object)false, (PropertyChangedCallback)IsAllocatedChangedShim));
		IsAllocatedProperty = IsAllocatedPropertyKey;
	}

	public ArrayElement()
	{
		base.DefaultStyleKey = typeof(ArrayElement);
		((Control)this).IsTabStop = false;
		InitializeInstance();
	}

	private static void ElementDataChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayElement arrayElement = (ArrayElement)(object)d;
		arrayElement.OnElementDataChanged((ArrayElementDataWrapper)e.OldValue, (ArrayElementDataWrapper)e.NewValue);
	}

	private static void IsAllocatedChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ArrayElement arrayElement = (ArrayElement)(object)d;
		arrayElement.OnIsAllocatedChanged();
	}
}
