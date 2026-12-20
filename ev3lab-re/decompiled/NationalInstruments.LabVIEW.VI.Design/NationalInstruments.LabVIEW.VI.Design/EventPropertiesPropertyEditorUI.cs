using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.Core.Platform;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class EventPropertiesPropertyEditorUI : UserControl
{
	public static readonly DependencyProperty IsMixedProperty = DependencyProperty.Register("IsMixed", typeof(bool), typeof(EventPropertiesPropertyEditorUI), new PropertyMetadata((object)false, (PropertyChangedCallback)OnIsMixedChanged));

	public static readonly DependencyProperty EventPropertiesProperty = DependencyProperty.Register("EventProperties", typeof(EventContainer), typeof(EventPropertiesPropertyEditorUI), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		EventPropertiesPropertyEditorUI eventPropertiesPropertyEditorUI = (EventPropertiesPropertyEditorUI)(object)sender;
		eventPropertiesPropertyEditorUI.OnEventPropertiesChanged();
	})));





	public bool IsMixed
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsMixedProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsMixedProperty, (object)value);
		}
	}

	public EventContainer EventProperties
	{
		get
		{
			return (EventContainer)((DependencyObject)this).GetValue(EventPropertiesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(EventPropertiesProperty, (object)value);
		}
	}

	public static void OnIsMixedChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		EventPropertiesPropertyEditorUI eventPropertiesPropertyEditorUI = (EventPropertiesPropertyEditorUI)sender;
		eventPropertiesPropertyEditorUI.IsMixedChanged();
	}

	public void IsMixedChanged()
	{
		if (IsMixed)
		{
			((UIElement)_addButton).Visibility = (Visibility)1;
			((UIElement)_mixedMessage).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_addButton).Visibility = (Visibility)0;
			((UIElement)_mixedMessage).Visibility = (Visibility)1;
		}
	}

	private void OnEventPropertiesChanged()
	{
		if (EventProperties != null)
		{
			_propertyListing.ItemsSource = EventProperties.Events;
		}
		else
		{
			_propertyListing.ItemsSource = null;
		}
	}

	internal void HandleOK(EventInfo newInfo, EventInfo info)
	{
		List<EventInfo> list = CreateCollectionForEditing();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].EventName == info.EventName)
			{
				list[i] = newInfo;
				break;
			}
		}
		EventContainer eventContainer = new EventContainer();
		eventContainer.Events = list;
		EventProperties = eventContainer;
		UpdateModel(list);
	}

	internal void CloseHandler(BaseWindow who, object userState)
	{
		EventPropertyDialog eventPropertyDialog = (EventPropertyDialog)who;
		EventInfo eventInfo = (EventInfo)userState;
		if (eventPropertyDialog.DialogOK && !eventPropertyDialog.GetNewEventInfo().Equals(eventInfo))
		{
			HandleOK(eventPropertyDialog.GetNewEventInfo(), eventInfo);
		}
	}

	internal void AddCloseHandler(BaseWindow who, object userState)
	{
		EventPropertyDialog eventPropertyDialog = (EventPropertyDialog)who;
		EventInfo eventInfo = (EventInfo)userState;
		if (eventPropertyDialog.DialogOK && !eventPropertyDialog.GetNewEventInfo().Equals(eventInfo))
		{
			HandleOK(eventPropertyDialog.GetNewEventInfo(), eventInfo);
			return;
		}
		List<EventInfo> list = CreateCollectionForEditing();
		RemoveEventInfo(list, eventInfo);
		EventContainer eventContainer = new EventContainer();
		eventContainer.Events = list;
		EventProperties = eventContainer;
		UpdateModel(list);
	}

	private static void RemoveEventInfo(IList<EventInfo> collection, EventInfo info)
	{
		int num = 0;
		bool flag = false;
		foreach (EventInfo item in collection)
		{
			if (item.EventName == info.EventName)
			{
				flag = true;
				break;
			}
			num++;
		}
		if (flag)
		{
			collection.RemoveAt(num);
		}
	}

	private void OnAddClick(object sender, RoutedEventArgs e)
	{
		HandleAddClick(isTest: false);
	}

	internal EventPropertyDialog HandleAddClick(bool isTest)
	{
		int num = 1;
		EventPropertyDialog eventPropertyDialog = null;
		string text = "Event";
		if (EventProperties != null && EventProperties.Events.Count > 0)
		{
			bool flag = true;
			while (flag)
			{
				flag = false;
				for (int i = 0; i < EventProperties.Events.Count; i++)
				{
					if (EventProperties.Events[i].EventName == text + num)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					num++;
				}
			}
		}
		FrameworkElement referencedElement = GetReferencedElement();
		if (referencedElement != null)
		{
			List<EventInfo> list = CreateCollectionForEditing();
			EventInfo eventInfo = new EventInfo();
			eventInfo.FilterEventList(((object)referencedElement).GetType());
			eventInfo.EventType = EventInfoEventType.Loaded;
			eventInfo.EventActionType = EventInfoActionType.RunAnimation;
			eventInfo.PanelEventHelpers = new PanelEventHelpers();
			eventInfo.EventName = text + num;
			list.Add(eventInfo);
			EventContainer eventContainer = new EventContainer();
			eventContainer.Events = list;
			EventProperties = eventContainer;
			UpdateModel(list);
			eventPropertyDialog = new EventPropertyDialog(eventInfo, GetReferencedElement());
			eventPropertyDialog.ShowModal((DependencyObject)(object)this, AddCloseHandler, eventInfo);
		}
		return eventPropertyDialog;
	}

	internal void UpdateModel(List<EventInfo> newCollection)
	{
		FrameworkElement referencedElement = GetReferencedElement();
		if (referencedElement == null)
		{
			return;
		}
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)referencedElement);
		ListModelElement listModelElement = xamlElement.Host.GetExportedValue<XamlElementFactory>().FromType(typeof(List<EventInfo>), new object[0]) as ListModelElement;
		foreach (EventInfo item2 in newCollection)
		{
			XamlElement item = CreateModelForEventInfo(item2, xamlElement.Host);
			listModelElement.Add(item);
		}
		XamlElement referenceProperty = xamlElement.GetReferenceProperty(EventPropertiesWrapper.EventsIdentifier);
		using IActiveTransaction activeTransaction = xamlElement.TransactionManager.BeginTransaction("Update events", TransactionPurpose.User);
		referenceProperty.SetValueProperty(new PropertyIdentifier("Events"), listModelElement);
		activeTransaction.Commit();
	}

	private FrameworkElement GetReferencedElement()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Expected Obj, but got Unknown
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IEnumerable<FrameworkElement> source = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
		FrameworkElement val = null;
		val = source.FirstOrDefault();
		if (val is Grid)
		{
			Grid val2 = (Grid)(object)((val is Grid) ? val : null);
			if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children).Count == 1)
			{
				val = (FrameworkElement)((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[0];
			}
		}
		return val;
	}

	private void OnEditClick(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)sender;
		EventInfo info = (EventInfo)val.DataContext;
		HandleEditClick(info);
	}

	internal void HandleEditClick(EventInfo info)
	{
		FrameworkElement referencedElement = GetReferencedElement();
		info.FilterEventList(((object)referencedElement).GetType());
		EventPropertyDialog eventPropertyDialog = new EventPropertyDialog(info, referencedElement);
		eventPropertyDialog.ShowModal((DependencyObject)(object)this, CloseHandler, info);
	}

	private void OnDeleteClick(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		FrameworkElement val = (FrameworkElement)sender;
		EventInfo info = (EventInfo)val.DataContext;
		HandleDeleteClick(info);
	}

	internal void HandleDeleteClick(EventInfo info)
	{
		List<EventInfo> list = CreateCollectionForEditing();
		list.Remove(info);
		EventContainer eventContainer = new EventContainer();
		eventContainer.Events = list;
		EventProperties = eventContainer;
		UpdateModel(list);
	}

	private List<EventInfo> CreateCollectionForEditing()
	{
		List<EventInfo> list = new List<EventInfo>();
		if (EventProperties != null)
		{
			foreach (EventInfo @event in EventProperties.Events)
			{
				list.Add(@event);
			}
		}
		return list;
	}

	private XamlElement CreateModelForEventInfo(EventInfo info, ICompositionHost host)
	{
		XamlElementFactory exportedValue = host.GetExportedValue<XamlElementFactory>();
		XamlElement xamlElement = exportedValue.FromType(typeof(EventInfo), new object[0]);
		xamlElement.SetValueProperty(new PropertyIdentifier("EventName"), info.EventName);
		if (info.EventData != null)
		{
			xamlElement.SetValueProperty(new PropertyIdentifier("EventData"), info.EventData);
		}
		xamlElement.SetValueProperty(new PropertyIdentifier("EventType"), info.EventType);
		xamlElement.SetValueProperty(new PropertyIdentifier("EventActionType"), info.EventActionType);
		xamlElement.SetValueProperty(new PropertyIdentifier("HiddenEvent"), info.HiddenEvent);
		if (info.EventAnimationActionInfo != null)
		{
			XamlElement xamlElement2 = exportedValue.FromType(typeof(EventAnimationActionInfo), new object[0]);
			xamlElement2.SetValueProperty(new PropertyIdentifier("ControlName"), info.EventAnimationActionInfo.ControlName);
			if (!string.IsNullOrEmpty(info.EventAnimationActionInfo.AnimationName))
			{
				xamlElement2.SetValueProperty(new PropertyIdentifier("AnimationName"), info.EventAnimationActionInfo.AnimationName);
			}
			xamlElement2.SetValueProperty(new PropertyIdentifier("AnimOp"), info.EventAnimationActionInfo.AnimOp);
			xamlElement.SetValueProperty(new PropertyIdentifier("EventAnimationActionInfo"), xamlElement2);
		}
		if (info.EventSetPropertyActionInfo != null)
		{
			XamlElement xamlElement3 = exportedValue.FromType(typeof(EventSetPropertyActionInfo), new object[0]);
			xamlElement3.SetValueProperty(new PropertyIdentifier("ControlName"), info.EventSetPropertyActionInfo.ControlName);
			xamlElement3.SetValueProperty(new PropertyIdentifier("PropertyName"), info.EventSetPropertyActionInfo.PropertyName);
			xamlElement3.SetValueProperty(new PropertyIdentifier("PropertyValueBehavior"), info.EventSetPropertyActionInfo.PropertyValueBehavior);
			if (!string.IsNullOrEmpty(info.EventSetPropertyActionInfo.PropertyValue))
			{
				xamlElement3.SetValueProperty(new PropertyIdentifier("PropertyValue"), info.EventSetPropertyActionInfo.PropertyValue);
			}
			xamlElement.SetValueProperty(new PropertyIdentifier("EventSetPropertyActionInfo"), xamlElement3);
		}
		if (info.EventScriptActionInfo != null)
		{
			XamlElement xamlElement4 = exportedValue.FromType(typeof(EventScriptActionInfo), new object[0]);
			if (!string.IsNullOrEmpty(info.EventScriptActionInfo.Script))
			{
				xamlElement4.SetValueProperty(new PropertyIdentifier("Script"), info.EventScriptActionInfo.Script);
			}
			xamlElement.SetValueProperty(new PropertyIdentifier("EventScriptActionInfo"), xamlElement4);
		}
		return xamlElement;
	}

	public EventPropertiesPropertyEditorUI()
	{
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	static EventPropertiesPropertyEditorUI()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
	}
}
