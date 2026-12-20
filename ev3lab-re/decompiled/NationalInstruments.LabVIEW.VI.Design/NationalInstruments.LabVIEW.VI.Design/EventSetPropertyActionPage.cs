using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class EventSetPropertyActionPage : UserControl
{
	private ObservableCollection<string> _otherPropertyNameList = new ObservableCollection<string>();

	private bool _inUpdate;










	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		HandleLoaded();
	}

	internal void HandleLoaded()
	{
		EventSetPropertyActionInfo eventSetPropertyActionInfo = (EventSetPropertyActionInfo)((FrameworkElement)this).DataContext;
		if (eventSetPropertyActionInfo == null)
		{
			return;
		}
		UpdateVisibility();
		((Selector)_propertyNameCombo).SelectedItem = eventSetPropertyActionInfo.PropertyName;
		if (!eventSetPropertyActionInfo.IsProperty)
		{
			return;
		}
		string propertyValue = eventSetPropertyActionInfo.PropertyValue;
		if (Enumerable.Contains(propertyValue, '.'))
		{
			string[] array = propertyValue.Split(new char[1] { '.' });
			AssignControlName(array[0]);
			PanelEventHelpers panelEventHelpers = new PanelEventHelpers();
			_otherPropertyNameList.Clear();
			_otherPropertyNameList.AddRange(panelEventHelpers.PopulatePropertyNameList(eventSetPropertyActionInfo.TopLevelCanvas, array[0], null));
			((ItemsControl)_otherPropertyNameCombo).ItemsSource = _otherPropertyNameList;
			((Selector)_otherPropertyNameCombo).SelectedItem = array[1];
			if (array.Length > 2)
			{
				((Selector)_otherPropertyNameCombo).SelectedItem = array[1] + "." + array[2];
			}
		}
		else
		{
			((Selector)_otherControlNameCombo).SelectedItem = eventSetPropertyActionInfo.ControlName;
			((Selector)_otherPropertyNameCombo).SelectedItem = propertyValue;
		}
	}

	private void AssignControlName(string name)
	{
		string strB = FrontPanelRunTimeSupport.XamlUnescapeChars(name).Trim();
		string selectedItem = string.Empty;
		foreach (string item in (PresentationFrameworkCollection<object>)(object)((ItemsControl)_otherControlNameCombo).Items)
		{
			if (string.CompareOrdinal(item.Trim(), strB) == 0)
			{
				selectedItem = item;
				break;
			}
		}
		((Selector)_otherControlNameCombo).SelectedItem = selectedItem;
	}

	internal void UpdateVisibility()
	{
		EventSetPropertyActionInfo eventSetPropertyActionInfo = (EventSetPropertyActionInfo)((FrameworkElement)this).DataContext;
		if (eventSetPropertyActionInfo.IsConstant)
		{
			((UIElement)_otherControlNameLabel).Visibility = (Visibility)1;
			((UIElement)_otherControlNameCombo).Visibility = (Visibility)1;
			((UIElement)_otherPropertyNameLabel).Visibility = (Visibility)1;
			((UIElement)_otherPropertyNameCombo).Visibility = (Visibility)1;
			((UIElement)_propertyValueLabel).Visibility = (Visibility)0;
			((UIElement)_propertyValue).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_otherControlNameLabel).Visibility = (Visibility)0;
			((UIElement)_otherControlNameCombo).Visibility = (Visibility)0;
			((UIElement)_otherPropertyNameLabel).Visibility = (Visibility)0;
			((UIElement)_otherPropertyNameCombo).Visibility = (Visibility)0;
			((UIElement)_propertyValueLabel).Visibility = (Visibility)1;
			((UIElement)_propertyValue).Visibility = (Visibility)1;
		}
	}

	private void OtherControlNameSelected(object sender, SelectionChangedEventArgs args)
	{
		UpdatePropertyInfo();
	}

	private void OtherPropertyNameSelected(object sender, SelectionChangedEventArgs args)
	{
		UpdatePropertyInfo();
	}

	private void ConstantChecked(object sender, RoutedEventArgs args)
	{
		UpdateVisibility();
	}

	private void PropertyChecked(object sender, RoutedEventArgs args)
	{
		UpdateVisibility();
	}

	internal void UpdatePropertyInfo()
	{
		if (!_inUpdate)
		{
			_inUpdate = true;
			EventSetPropertyActionInfo eventSetPropertyActionInfo = (EventSetPropertyActionInfo)((FrameworkElement)this).DataContext;
			string text = string.Empty;
			string text2 = string.Empty;
			string item = (string)((Selector)_otherPropertyNameCombo).SelectedItem;
			if (!string.IsNullOrEmpty((string)((Selector)_otherControlNameCombo).SelectedItem))
			{
				text = ((string)((Selector)_otherControlNameCombo).SelectedItem).Trim();
				text2 = text + ".";
			}
			string text3 = (string)((Selector)_otherPropertyNameCombo).SelectedItem;
			eventSetPropertyActionInfo.PropertyValue = text2 + text3;
			if (!string.IsNullOrEmpty(text))
			{
				PanelEventHelpers panelEventHelpers = new PanelEventHelpers();
				_otherPropertyNameList.Clear();
				_otherPropertyNameList.AddRange(panelEventHelpers.PopulatePropertyNameList(eventSetPropertyActionInfo.TopLevelCanvas, text, null));
				((ItemsControl)_otherPropertyNameCombo).ItemsSource = null;
				((ItemsControl)_otherPropertyNameCombo).ItemsSource = _otherPropertyNameList;
				((Selector)_otherPropertyNameCombo).SelectedIndex = _otherPropertyNameList.IndexOf(item);
			}
			_inUpdate = false;
		}
	}

	public EventSetPropertyActionPage()
	{
		InitializeComponent();
	}

}
