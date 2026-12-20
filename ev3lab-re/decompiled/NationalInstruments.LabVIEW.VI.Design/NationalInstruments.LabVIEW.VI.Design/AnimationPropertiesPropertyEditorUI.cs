using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.Designer.Internal;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class AnimationPropertiesPropertyEditorUI : UserControl, IAnimationPropertiesPropertyUIInteractorTarget
{
	private FrameworkElement _selectedItem;

	private AnimationsContainer _animationsForEdit;

	internal AnimationPropertiesPropertyEditorUIInteractor Interactor;

	public static readonly DependencyProperty IsMixedProperty = DependencyProperty.Register("IsMixed", typeof(bool), typeof(AnimationPropertiesPropertyEditorUI), new PropertyMetadata((object)false, (PropertyChangedCallback)OnIsMixedChanged));

	public static readonly DependencyProperty AnimationPropertiesProperty = DependencyProperty.Register("AnimationProperties", typeof(AnimationsContainer), typeof(AnimationPropertiesPropertyEditorUI), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		AnimationPropertiesPropertyEditorUI animationPropertiesPropertyEditorUI = (AnimationPropertiesPropertyEditorUI)(object)sender;
		animationPropertiesPropertyEditorUI.OnAnimationPropertiesChanged();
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

	public AnimationsContainer AnimationProperties
	{
		get
		{
			return (AnimationsContainer)((DependencyObject)this).GetValue(AnimationPropertiesProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(AnimationPropertiesProperty, (object)value);
		}
	}

	internal FrameworkElement SelectedItem
	{
		get
		{
			if (_selectedItem == null)
			{
				DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
				if (editSite != null)
				{
					IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
					IEnumerable<FrameworkElement> source = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
					_selectedItem = source.FirstOrDefault();
					if (_selectedItem == null)
					{
						DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner((DependencyObject)(object)this);
						if (activeDesigner != null && activeDesigner.EditPanel != null && !activeDesigner.IsReadOnly)
						{
							_selectedItem = (FrameworkElement)(object)activeDesigner.EditPanel;
						}
					}
				}
			}
			return _selectedItem;
		}
	}

	FrameworkElement IAnimationPropertiesPropertyUIInteractorTarget.SelectedItem => SelectedItem;

	public static void OnIsMixedChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		AnimationPropertiesPropertyEditorUI animationPropertiesPropertyEditorUI = (AnimationPropertiesPropertyEditorUI)sender;
		animationPropertiesPropertyEditorUI.IsMixedChanged();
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

	private void OnAnimationPropertiesChanged()
	{
		if (AnimationProperties != null)
		{
			_animationsForEdit = new AnimationsContainer();
			List<GenericAnimation> animations = CreateCollectionForEditing(AnimationProperties);
			_animationsForEdit.Animations = animations;
			_propertyListing.ItemsSource = _animationsForEdit.Animations;
			{
				foreach (GenericAnimation animation in _animationsForEdit.Animations)
				{
					if (animation.SelectedElement == null)
					{
						animation.PropertyChanged += AnimationChanged;
						animation.SelectedElement = SelectedItem;
					}
				}
				return;
			}
		}
		_propertyListing.ItemsSource = null;
	}

	public void AnimationChanged(object sender, PropertyChangedEventArgs e)
	{
		GenericAnimation genericAnimation = (GenericAnimation)sender;
		if (genericAnimation.Storyboard == null)
		{
			return;
		}
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)SelectedItem);
		using IActiveTransaction activeTransaction = xamlElement.TransactionManager.BeginTransaction("Update animation", TransactionPurpose.User);
		using (IActiveTransaction activeTransaction2 = xamlElement.TransactionManager.BeginTransaction("Update animation", TransactionPurpose.User))
		{
			UpdateAnimation((GenericAnimation)sender);
			activeTransaction2.Commit();
		}
		List<GenericAnimation> animations = CreateCollectionForEditing(_animationsForEdit);
		AnimationsContainer animationsContainer = new AnimationsContainer();
		animationsContainer.Animations = animations;
		AnimationProperties = animationsContainer;
		activeTransaction.Commit();
	}

	internal DictionaryModelElement GetResourceDictionary()
	{
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)SelectedItem);
		return (DictionaryModelElement)xamlElement.GetReferenceProperty(new PropertyIdentifier("Resources"), createIfNotExists: true);
	}

	private void UpdateAnimation(GenericAnimation animation)
	{
		DictionaryModelElement resourceDictionary = GetResourceDictionary();
		if (resourceDictionary != null)
		{
			resourceDictionary.Remove(animation.Name);
			GenericAnimation genericAnimation = new GenericAnimation(animation);
			XamlElement value = genericAnimation.Storyboard.CreateModelForStoryboard(resourceDictionary.Host);
			resourceDictionary.Add(animation.Name, value);
		}
		UpdateTrigger(animation.Trigger, animation.PropertyTrigger, animation.Name);
	}

	internal void AddAnimation(GenericAnimation animation)
	{
		DictionaryModelElement resourceDictionary = GetResourceDictionary();
		if (resourceDictionary != null)
		{
			GenericAnimation genericAnimation = new GenericAnimation(animation);
			XamlElement value = genericAnimation.Storyboard.CreateModelForStoryboard(resourceDictionary.Host);
			resourceDictionary.Add(animation.Name, value);
		}
	}

	internal void RemoveAnimation(GenericAnimation animation)
	{
		GetResourceDictionary()?.Remove(animation.Name);
		RemoveTrigger(animation.Trigger, animation.Name);
	}

	private string UniqueEventName(ListModelElement events)
	{
		string text = "Event";
		int num = 1;
		bool flag = true;
		while (flag)
		{
			flag = false;
			for (int i = 0; i < events.Count; i++)
			{
				if ((string)events[i].GetValueProperty(new PropertyIdentifier("EventName")) == text + num)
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
		return text + num;
	}

	private void UpdateTrigger(EventInfoEventType trigger, string propertyTrigger, string name)
	{
		XamlElement xamlElement = null;
		XamlElement xamlElement2 = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)SelectedItem);
		XamlElement referenceProperty = xamlElement2.GetReferenceProperty(EventPropertiesWrapper.EventsIdentifier, createIfNotExists: true);
		if (referenceProperty == null)
		{
			return;
		}
		ListModelElement listModelElement = referenceProperty.GetReferenceProperty(new PropertyIdentifier("Events"), createIfNotExists: true) as ListModelElement;
		foreach (XamlElement item in listModelElement)
		{
			if ((bool)item.GetValueProperty(new PropertyIdentifier("HiddenEvent")) && (EventInfoActionType)item.GetValueProperty(new PropertyIdentifier("EventActionType")) == EventInfoActionType.RunAnimation && ((EventAnimationActionInfo)item.GetValueProperty(new PropertyIdentifier("EventAnimationActionInfo"))).AnimationName == name)
			{
				xamlElement = item;
				break;
			}
		}
		if (xamlElement == null && trigger != EventInfoEventType.NoEvent)
		{
			XamlElement xamlElement3 = xamlElement2.Host.GetExportedValue<XamlElementFactory>().FromType(typeof(EventInfo), new object[0]);
			xamlElement3.SetValueProperty(new PropertyIdentifier("HiddenEvent"), true);
			xamlElement3.SetValueProperty(new PropertyIdentifier("EventActionType"), EventInfoActionType.RunAnimation);
			xamlElement3.SetValueProperty(new PropertyIdentifier("EventType"), trigger);
			xamlElement3.SetValueProperty(new PropertyIdentifier("EventData"), propertyTrigger);
			xamlElement3.SetValueProperty(new PropertyIdentifier("ControlName"), xamlElement2.XamlName);
			xamlElement3.SetValueProperty(new PropertyIdentifier("EventName"), UniqueEventName(listModelElement));
			EventAnimationActionInfo eventAnimationActionInfo = new EventAnimationActionInfo();
			eventAnimationActionInfo.AnimationName = name;
			eventAnimationActionInfo.AnimOp = AnimationOperation.Start;
			eventAnimationActionInfo.ControlName = xamlElement2.XamlName;
			xamlElement3.SetValueProperty(new PropertyIdentifier("EventAnimationActionInfo"), eventAnimationActionInfo);
			listModelElement.Add(xamlElement3);
		}
		else if (trigger == EventInfoEventType.NoEvent)
		{
			listModelElement.Remove(xamlElement);
		}
		else
		{
			xamlElement.SetValueProperty(new PropertyIdentifier("EventType"), trigger);
			xamlElement.SetValueProperty(new PropertyIdentifier("EventData"), propertyTrigger);
		}
	}

	private void RemoveTrigger(EventInfoEventType trigger, string name)
	{
		EventInfo eventInfo = null;
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)SelectedItem);
		EventContainer eventContainer = (EventContainer)xamlElement.GetValueProperty(EventPropertiesWrapper.EventsIdentifier);
		foreach (EventInfo @event in eventContainer.Events)
		{
			if (@event.HiddenEvent && @event.EventActionType == EventInfoActionType.RunAnimation && @event.EventAnimationActionInfo.AnimationName == name)
			{
				eventInfo = @event;
				break;
			}
		}
		if (eventInfo != null)
		{
			eventContainer.Events.Remove(eventInfo);
		}
		xamlElement.SetValueProperty(EventPropertiesWrapper.EventsIdentifier, eventContainer, useTransactions: false);
	}

	private void OnAddClick(object sender, RoutedEventArgs e)
	{
		Interactor.AddClick();
	}

	private void OnDeleteClick(object sender, RoutedEventArgs e)
	{
		Interactor.DeleteClick(((FrameworkElement)this).DataContext as GenericAnimation);
	}

	internal List<GenericAnimation> CreateCollectionForEditing(AnimationsContainer animationProperties)
	{
		List<GenericAnimation> list = new List<GenericAnimation>();
		if (animationProperties != null)
		{
			foreach (GenericAnimation animation in animationProperties.Animations)
			{
				GenericAnimation item = new GenericAnimation(animation);
				list.Add(item);
			}
		}
		return list;
	}

	void IAnimationPropertiesPropertyUIInteractorTarget.AddAnimation(GenericAnimation animation)
	{
		AddAnimation(animation);
	}

	DictionaryModelElement IAnimationPropertiesPropertyUIInteractorTarget.GetResourceDictionary()
	{
		return GetResourceDictionary();
	}

	void IAnimationPropertiesPropertyUIInteractorTarget.RemoveAnimation(GenericAnimation animation)
	{
		RemoveAnimation(animation);
	}

	List<GenericAnimation> IAnimationPropertiesPropertyUIInteractorTarget.CreateCollectionForEditing(AnimationsContainer animationProperties)
	{
		return CreateCollectionForEditing(animationProperties);
	}

	public AnimationPropertiesPropertyEditorUI()
	{
		InitializeComponent();
		Interactor = new AnimationPropertiesPropertyEditorUIInteractor(this);
	}

	[DebuggerNonUserCode]
	static AnimationPropertiesPropertyEditorUI()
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
