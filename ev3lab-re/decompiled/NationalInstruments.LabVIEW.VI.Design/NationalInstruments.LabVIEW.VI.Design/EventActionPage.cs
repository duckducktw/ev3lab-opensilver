using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.SourceModel;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class EventActionPage : UserControl
{
	private FrameworkElement _lastPage;

	public static readonly DependencyProperty EventInfoProperty = DependencyProperty.Register("EventInfo", typeof(EventInfo), typeof(EventActionPage), (PropertyMetadata)null);






	public EventInfo EventInfo
	{
		get
		{
			return (EventInfo)((DependencyObject)this).GetValue(EventInfoProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(EventInfoProperty, (object)value);
		}
	}

	private void InitData()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		EventInfo = new EventInfo();
		EventInfo.PanelEventHelpers = new PanelEventHelpers();
		((FrameworkElement)_layoutRoot).DataContext = EventInfo;
		_lastPage = (FrameworkElement)(object)_eventAnimationActionPage;
		((FrameworkElement)this).Loaded += OnLoaded;
	}

	public void OnLoaded(object sender, RoutedEventArgs args)
	{
		HandleLoaded(sender);
	}

	internal void HandleLoaded(object sender)
	{
		EventActionPage eventActionPage = (EventActionPage)sender;
		((FrameworkElement)eventActionPage).Width = ((FrameworkElement)eventActionPage).MinWidth;
		((FrameworkElement)eventActionPage).Height = ((FrameworkElement)eventActionPage).MinHeight;
	}

	public void UpdateEventInfo(EventInfo newInfo)
	{
		EventInfo = new EventInfo(newInfo);
		EventInfo.PanelEventHelpers = new PanelEventHelpers();
		((FrameworkElement)_layoutRoot).DataContext = EventInfo;
	}

	private void OnSelChanged(object sender, RoutedEventArgs e)
	{
		object selectedItem = ((Selector)((sender is ComboBox) ? sender : null)).SelectedItem;
		string s = (string)((ContentControl)((selectedItem is System.Windows.Controls.ComboBoxItem) ? selectedItem : null)).Content;
		HandleSelChanged(s);
	}

	internal void HandleSelChanged(string s)
	{
		if (_eventAnimationActionPage != null && _eventSetPropertyActionPage != null && _eventScriptActionPage != null)
		{
			if (_lastPage != null)
			{
				((UIElement)_lastPage).Visibility = (Visibility)1;
			}
			switch (s)
			{
			case "Animation":
				((UIElement)_eventAnimationActionPage).Visibility = (Visibility)0;
				_lastPage = (FrameworkElement)(object)_eventAnimationActionPage;
				break;
			case "Set property":
				((UIElement)_eventSetPropertyActionPage).Visibility = (Visibility)0;
				_lastPage = (FrameworkElement)(object)_eventSetPropertyActionPage;
				break;
			case "Script":
				((UIElement)_eventScriptActionPage).Visibility = (Visibility)0;
				_lastPage = (FrameworkElement)(object)_eventScriptActionPage;
				break;
			}
		}
	}

	public void UpdatePropertyNameList(List<string> propertyNameList)
	{
		object eventData = EventInfo.EventData;
		EventInfo.PropertyNameList = propertyNameList;
		EventInfo.EventData = eventData;
		if (EventInfo.EventData == null)
		{
			EventInfo.EventData = propertyNameList[0];
			return;
		}
		eventData = EventInfo.EventData;
		EventInfo.EventData = null;
		EventInfo.EventData = eventData;
	}

	public EventActionPage()
	{
		InitializeComponent();
		InitData();
	}

}
