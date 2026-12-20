using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.Editor.Interfaces;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.PropertyEditing;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[ExportXamlElement("System.Windows.FrameworkElement")]
[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public class FrontPanelModelElement : FrameworkElementModel, IBuddyElement, IMergeSource, ITextEditable, IDesignerFrontPanelControl, IPathHelper, IDropObject, IConditionalPropertyEdit, IPlacementNotify, IResizableItem
{
	public static readonly string LabelBuddy = "Label";

	private Dictionary<string, Element> _buddyReferenceList;

	private Element _owner;

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override IEnumerable<PropertyEntry> Properties
	{
		get
		{
			if (Parent != null && (object)((XamlElement)Parent).ReflectedType == typeof(DataTemplate))
			{
				string defaultPropertyName = (this.TryGetDefaultDependencyProperty(out var info) ? info.PropertyName.Name : null);
				List<PropertyEntry> list = new List<PropertyEntry>();
				list.AddRange(base.Properties.Where((PropertyEntry p) => (object)p.PropertyType != typeof(AnimationsContainer) && (object)p.PropertyType != typeof(EventContainer) && p.PropertyName != defaultPropertyName));
				return list;
			}
			PropertyIdentifier propertyIdentifier = new PropertyIdentifier("Animations", typeof(AnimationProperties));
			AnimationsContainer animationsContainer = null;
			if (IsValuePropertySet(propertyIdentifier))
			{
				animationsContainer = GetValueProperty(propertyIdentifier) as AnimationsContainer;
			}
			if (animationsContainer == null)
			{
				animationsContainer = new AnimationsContainer();
			}
			DictionaryModelElement dictionaryModelElement = (DictionaryModelElement)GetReferenceProperty(new PropertyIdentifier("Resources"));
			if (dictionaryModelElement != null && !dictionaryModelElement.IsPureModel)
			{
				foreach (object key in dictionaryModelElement.Keys)
				{
					dictionaryModelElement.TryGetObjectValue(key, out var value);
					if (value is Storyboard)
					{
						GenericAnimation animation = new GenericAnimation();
						animation.Storyboard = (Storyboard)((value is Storyboard) ? value : null);
						animation.Name = (string)key;
						UpdateTrigger(animation);
						GenericAnimation genericAnimation = ListHelper.Find(animationsContainer.Animations, (GenericAnimation a) => a.Name == animation.Name);
						if (genericAnimation != null)
						{
							animation.IsExpanded = genericAnimation.IsExpanded;
							animation.ScrollOffset = genericAnimation.ScrollOffset;
							animationsContainer.Animations.Remove(genericAnimation);
						}
						animationsContainer.Animations.Add(animation);
					}
				}
				if (animationsContainer.Animations.Count > 0)
				{
					SetValueProperty(propertyIdentifier, animationsContainer, useTransactions: false);
				}
			}
			else
			{
				animationsContainer.Animations.Clear();
			}
			return base.Properties;
		}
	}

	public virtual IEnumerable<Element> ItemsToAddToSelection
	{
		get
		{
			XamlElement xamlElement = (XamlElement)GetBuddyElement("Label");
			if (xamlElement != null)
			{
				List<Element> list = new List<Element>();
				list.Add(xamlElement);
				return list;
			}
			return Enumerable.Empty<Element>();
		}
	}

	public virtual IEnumerable<Element> ItemsToAddToBuilder
	{
		get
		{
			DataItem defaultPropertyDataItem = this.GetDefaultPropertyDataItem();
			if (defaultPropertyDataItem != null)
			{
				List<Element> list = new List<Element>();
				list.Add(defaultPropertyDataItem);
				return list;
			}
			return Enumerable.Empty<Element>();
		}
	}

	public TextBlockModelElement Label => GetBuddyElement("Label") as TextBlockModelElement;

	public virtual bool ShowDefaultBindingEditor => !(Parent is DataTemplateProxy);

	public virtual bool DropDefaultTerminal => true;

	public virtual bool IsCandidatePath => false;

	public bool ShowLabel
	{
		get
		{
			if ((object)ReflectedType != typeof(Ellipse))
			{
				return (object)ReflectedType != typeof(Rectangle);
			}
			return false;
		}
	}

	protected virtual bool CanSelectChild => true;

	public override bool Selectable
	{
		get
		{
			if (GetAncestors().OfType<GrouperModelElement>().Any())
			{
				return false;
			}
			if ((object)ReflectedType == typeof(Canvas))
			{
				if (Parent != null && Parent is FrontPanelModelElement)
				{
					return (Parent as FrontPanelModelElement).CanSelectChild;
				}
				return true;
			}
			if (Parent is DataTemplateProxy)
			{
				return true;
			}
			return base.Selectable;
		}
	}

	public override bool FavorChildSelection
	{
		get
		{
			if (GetAncestors().OfType<GrouperModelElement>().Any())
			{
				return false;
			}
			return base.FavorChildSelection;
		}
	}

	protected virtual bool CanResizeChild => true;

	public override bool Resizable
	{
		get
		{
			if (GetAncestors().OfType<GrouperModelElement>().Any())
			{
				return false;
			}
			if ((object)ReflectedType == typeof(Canvas))
			{
				if (Parent != null && Parent is FrontPanelModelElement)
				{
					return (Parent as FrontPanelModelElement).CanResizeChild;
				}
				return true;
			}
			return base.Resizable;
		}
	}

	public bool IsDropObject => false;

	public new ResizeDirection ResizeDirections
	{
		get
		{
			if (Parent is DataTemplateProxy)
			{
				return ResizeDirection.BottomRight;
			}
			return ResizeDirection.All;
		}
	}

	public FrontPanelModelElement()
	{
		RequiresAncestorDeleting = true;
	}

	protected override void FinishInitializing()
	{
		base.FinishInitializing();
	}

	protected override void OnFirstAttach(ContentState oldState)
	{
		base.OnFirstAttach(oldState);
		if (File != null && File.Envoy != null)
		{
			ISkinUpdater skinUpdater = Host.GetExportedValue<IDocumentManager>().GetAlreadyBoundDocument(File.Envoy) as ISkinUpdater;
			SkinHelpers.SetupSkins(skinUpdater, this);
		}
	}

	protected override void OnDeleting()
	{
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(this);
		if (virtualInstrument != null)
		{
			List<DataItem> source = (from binding in virtualInstrument.BindingManager.GetBoundProperties(this)
				select binding.DataItem).ToList();
			virtualInstrument.BindingManager.ClearBindings(this);
			source.Where((DataItem dataItem) => !dataItem.DPBindings().Any()).ForEach((DataItem d) =>
			{
				d.Delete();
			});
		}
		base.OnDeleting();
	}

	protected override void OnAncestorDeleting(Element ancestor)
	{
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(this);
		if (virtualInstrument != null)
		{
			List<DataItem> source = (from binding in virtualInstrument.BindingManager.GetBoundProperties(this)
				select binding.DataItem).ToList();
			virtualInstrument.BindingManager.ClearBindings(this);
			source.Where((DataItem dataItem) => !dataItem.DPBindings().Any()).ForEach((DataItem d) =>
			{
				d.Delete();
			});
		}
		base.OnAncestorDeleting(ancestor);
	}

	public virtual void OnFrontPanelLoaded(Dictionary<string, FrontPanelModelElement> namesToElements)
	{
		SetupLabels(namesToElements);
	}

	public void SetupLabels(Dictionary<string, FrontPanelModelElement> namesToElements)
	{
		if (Parent == null || _buddyReferenceList != null)
		{
			return;
		}
		_buddyReferenceList = new Dictionary<string, Element>();
		BuddyReferenceDictionaryWrapper buddyReferences = BuddyReferencePropertiesWrapper.GetBuddyReferences(this);
		if (buddyReferences != null)
		{
			foreach (KeyValuePair<string, string> item in buddyReferences.WrappedDictionary)
			{
				if (namesToElements.TryGetValue(item.Value, out var value) && value != this && (value._owner == null || value._owner == this))
				{
					_buddyReferenceList.Add(item.Key, value);
				}
			}
		}
		string buddyOwner = BuddyReferencePropertiesWrapper.GetBuddyOwner(this);
		if (buddyOwner != null && namesToElements.TryGetValue(buddyOwner, out var value2))
		{
			_owner = value2;
		}
	}

	public void SetupLabels()
	{
		if (Parent == null || _buddyReferenceList != null)
		{
			return;
		}
		BuddyReferenceDictionaryWrapper buddyReferences = BuddyReferencePropertiesWrapper.GetBuddyReferences(this);
		_buddyReferenceList = new Dictionary<string, Element>();
		if (buddyReferences != null)
		{
			foreach (KeyValuePair<string, string> item in buddyReferences.WrappedDictionary)
			{
				foreach (IQualifiedObject item2 in from c in Parent.Children
					where c is IQualifiedObject
					select (IQualifiedObject)c)
				{
					if (item2.Name != null && item2.Name.ToString() == item.Value && item2 != this && item2 is FrontPanelModelElement frontPanelModelElement && (frontPanelModelElement._owner == null || frontPanelModelElement._owner == this))
					{
						_buddyReferenceList.Add(item.Key, (Element)item2);
						break;
					}
				}
			}
		}
		string owner = BuddyReferencePropertiesWrapper.GetBuddyOwner(this);
		if (Parent != null && owner != null)
		{
			IEnumerable<XamlElement> source = from c in Parent.Children.OfType<XamlElement>()
				where c.XamlName == owner
				select c;
			if (source.Any())
			{
				_owner = source.FirstOrDefault();
			}
		}
	}

	private void UpdateTrigger(GenericAnimation animation)
	{
		EventContainer eventContainer = (EventContainer)GetValueProperty(new PropertyIdentifier("Events", typeof(EventProperties)));
		if (eventContainer == null || eventContainer.Events.Count <= 0)
		{
			return;
		}
		foreach (EventInfo @event in eventContainer.Events)
		{
			if (@event.HiddenEvent && @event.EventActionType == EventInfoActionType.RunAnimation && @event.EventAnimationActionInfo.AnimationName == animation.Name)
			{
				animation.Trigger = @event.EventType;
				animation.PropertyTrigger = (string)@event.EventData;
				break;
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public IEnumerable<PropertyEntry> GetPropertiesNoAnimations()
	{
		return base.Properties;
	}

	public ICollection<Element> GetBuddyElementList()
	{
		List<Element> list = new List<Element>();
		if (_buddyReferenceList != null)
		{
			foreach (Element value in _buddyReferenceList.Values)
			{
				list.Add(value);
			}
		}
		return list;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "1#", Justification = "TODO")]
	public void AddBuddyElement(Element element, string type)
	{
		BuddyReferenceDictionaryWrapper buddyReferenceDictionaryWrapper = BuddyReferencePropertiesWrapper.GetBuddyReferences(this);
		if (buddyReferenceDictionaryWrapper == null)
		{
			buddyReferenceDictionaryWrapper = new BuddyReferenceDictionaryWrapper();
		}
		buddyReferenceDictionaryWrapper.WrappedDictionary[type] = ((IQualifiedObject)element).Name.ToString();
		BuddyReferencePropertiesWrapper.SetBuddyReferences(this, buddyReferenceDictionaryWrapper);
		if (_buddyReferenceList == null)
		{
			_buddyReferenceList = new Dictionary<string, Element>();
		}
		_buddyReferenceList.Add(type, element);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public bool HasBuddy(string type)
	{
		if (_buddyReferenceList != null)
		{
			return _buddyReferenceList.ContainsKey(type);
		}
		return false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public Element GetBuddyElement(string type)
	{
		if (_buddyReferenceList != null && _buddyReferenceList.ContainsKey(type))
		{
			return _buddyReferenceList[type];
		}
		return null;
	}

	public bool RemoveBuddy(string type)
	{
		if (_buddyReferenceList != null)
		{
			bool result = false;
			if (_buddyReferenceList.ContainsKey(type))
			{
				object oldValue = _buddyReferenceList[type];
				result = _buddyReferenceList.Remove(type);
				TransactionRecruiter.EnlistDictionaryItem(this, _buddyReferenceList, DictionaryChangeTypes.Clear, oldValue, null, type, TransactionHints.Semantic);
			}
			return result;
		}
		return false;
	}

	public Element GetOwnerElement()
	{
		return _owner;
	}

	public void SetOwnerElement(Element owner)
	{
		BuddyReferencePropertiesWrapper.SetBuddyOwner(this, ((XamlElement)owner).XamlName);
		_owner = owner;
	}

	public bool GetBuddyElementVisible()
	{
		return BuddyReferencePropertiesWrapper.GetBuddyVisible(this);
	}

	public void SetBuddyElementVisible(bool visible)
	{
		BuddyReferencePropertiesWrapper.SetBuddyVisible(this, visible);
		SetValueProperty(new PropertyIdentifier("Visibility", null), (object)(!visible ? Visibility.Collapsed : Visibility.Visible));
	}

	public bool GetBuddyElementLocked()
	{
		return BuddyReferencePropertiesWrapper.GetBuddyLocked(this);
	}

	public void SetBuddyElementLocked(bool locked)
	{
		BuddyReferencePropertiesWrapper.SetBuddyLocked(this, locked);
	}

	public Point GetBuddyElementOffset()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return BuddyReferencePropertiesWrapper.GetBuddyOffset(this);
	}

	public void SetBuddyElementOffset(Point offset)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		BuddyReferencePropertiesWrapper.SetBuddyOffset(this, offset);
	}

	public virtual void AddFusedParameters(MergeScriptBuilder builder)
	{
		if (GetOwnerElement() != null)
		{
			return;
		}
		string text = MergeScriptBuilder.CreateParameterReplacementFromString(Name.ToString());
		string text2 = MergeScriptBuilder.CreateParameterReplacementFromString(XamlName);
		bool flag = Name.ToString() != XamlName;
		if (Name != QualifiedName.Empty && !string.IsNullOrEmpty(XamlName))
		{
			DataItem defaultPropertyDataItem = this.GetDefaultPropertyDataItem();
			if (defaultPropertyDataItem != null)
			{
				builder.PropertyContext.PropertyFusions.Add(new PropertyFusion
				{
					Element = defaultPropertyDataItem,
					PropertyName = "Name",
					PropertyValue = text
				});
				if (defaultPropertyDataItem.CurrentValue != null)
				{
					builder.PropertyContext.PropertyFusions.Add(new PropertyFusion
					{
						Element = defaultPropertyDataItem,
						PropertyName = "CurrentValue",
						PropertyValue = defaultPropertyDataItem.CurrentValue.ToString()
					});
				}
			}
			char[] trimChars = new char[10] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
			string dataToEscape = Name.ToString().TrimEnd(trimChars);
			builder.AddParameter(Name.ToString(), "Type=Name;BaseName=" + MergeScriptBuilder.EscapeParameterDataString(dataToEscape));
			if (flag)
			{
				string dataToEscape2 = XamlName.TrimEnd(trimChars);
				builder.AddParameter(XamlName, "Type=xName;BaseName=" + MergeScriptBuilder.EscapeParameterDataString(dataToEscape2));
			}
			builder.PropertyContext.PropertyFusions.Add(new PropertyFusion
			{
				Element = this,
				PropertyName = "Name",
				PropertyValue = text
			});
			if (flag)
			{
				builder.PropertyContext.PropertyFusions.Add(new PropertyFusion
				{
					Element = this,
					PropertyName = "xName",
					PropertyValue = text2
				});
			}
			if (this.GetDefaultPropertyDataItem() != null)
			{
				VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(this);
				PropertyIdentifier property = virtualInstrument.BindingManager.GetBoundProperties(this).FirstOrDefault((DataItemBinding binding) => binding.DataItem == this.GetDefaultPropertyDataItem()).Property;
				builder.PropertyContext.PropertyFusions.Add(new PropertyFusion
				{
					Element = this,
					PropertyName = property.Name,
					PropertyValue = MergeScriptBuilder.CreateBoundPropertyReplacementFromString(Name.ToString())
				});
			}
			XamlElement xamlElement = (XamlElement)GetBuddyElement("Label");
			if (xamlElement != null)
			{
				string text3 = MergeScriptBuilder.CreateParameterReplacementFromString(xamlElement.Name.ToString());
				string dataToEscape3 = xamlElement.Name.ToString().TrimEnd(trimChars);
				builder.AddParameter(xamlElement.Name.ToString(), "Type=Name;BaseName=" + MergeScriptBuilder.EscapeParameterDataString(dataToEscape3));
				XamlElement referenceProperty = GetReferenceProperty(new PropertyIdentifier("BuddyProperties", typeof(BuddyReferenceProperties)));
				XamlElement referenceProperty2 = xamlElement.GetReferenceProperty(new PropertyIdentifier("BuddyProperties", typeof(BuddyReferenceProperties)));
				builder.PropertyContext.PropertyFusions.Add(new PropertyFusion
				{
					Element = referenceProperty,
					PropertyName = "BuddyReferences",
					PropertyValue = "Label," + text3
				});
				builder.PropertyContext.PropertyFusions.Add(new PropertyFusion
				{
					Element = xamlElement,
					PropertyName = "Name",
					PropertyValue = text3
				});
				builder.PropertyContext.PropertyFusions.Add(new PropertyFusion
				{
					Element = referenceProperty2,
					PropertyName = "BuddyOwner",
					PropertyValue = (flag ? text2 : text)
				});
				builder.PropertyContext.PropertyFusions.Add(new PropertyFusion
				{
					Element = xamlElement,
					PropertyName = "Text",
					PropertyValue = text
				});
				(xamlElement as FrontPanelModelElement).ParameterizeAnimationsAndEvents(builder.PropertyContext, text3);
			}
		}
		ParameterizeAnimationsAndEvents(builder.PropertyContext, flag ? text2 : text);
	}

	private void ParameterizeAnimationsAndEvents(PropertyContext propertyContext, string xNamePlaceholder)
	{
		if (GetReferenceProperty(new PropertyIdentifier("Resources")) is ResourceDictionaryModelElement { Values: var values })
		{
			IEnumerable<XamlElement> enumerable = values.Where((XamlElement xe) => (object)xe.ReflectedType == typeof(Storyboard));
			foreach (XamlElement item in enumerable)
			{
				PropertyIdentifier propIdent = new PropertyIdentifier("TargetName", typeof(Storyboard));
				foreach (XamlElement item2 in item.Children.OfType<XamlElement>())
				{
					if ((string)item2.GetValueProperty(propIdent) == XamlName)
					{
						propertyContext.PropertyFusions.Add(new PropertyFusion
						{
							Element = item2,
							PropertyName = "TargetName",
							PropertyValue = xNamePlaceholder
						});
					}
				}
			}
		}
		XamlElement referenceProperty = GetReferenceProperty(new PropertyIdentifier("Events", typeof(EventProperties)));
		if (referenceProperty == null || !(referenceProperty.GetReferenceProperty(new PropertyIdentifier("Events")) is ListModelElement listModelElement))
		{
			return;
		}
		foreach (XamlElement item3 in listModelElement)
		{
			XamlElement referenceProperty2 = item3.GetReferenceProperty(new PropertyIdentifier("EventAnimationActionInfo"));
			if ((string)referenceProperty2.GetValueProperty(new PropertyIdentifier("ControlName")) == XamlName)
			{
				propertyContext.PropertyFusions.Add(new PropertyFusion
				{
					Element = referenceProperty2,
					PropertyName = "ControlName",
					PropertyValue = xNamePlaceholder
				});
			}
			XamlElement referenceProperty3 = item3.GetReferenceProperty(new PropertyIdentifier("EventSetPropertyActionInfo"));
			if ((string)referenceProperty3.GetValueProperty(new PropertyIdentifier("ControlName")) == XamlName)
			{
				propertyContext.PropertyFusions.Add(new PropertyFusion
				{
					Element = referenceProperty3,
					PropertyName = "ControlName",
					PropertyValue = xNamePlaceholder
				});
			}
		}
	}

	public virtual void ProcessItem(MergeScriptResolver resolver, IMergeTarget target)
	{
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(target as Element);
		if (virtualInstrument == null || !SelectionTool.TryGetSerializationReason(resolver.Script.MergeData, out var _))
		{
			return;
		}
		string text = QualifiedName.ToStringOrDefault(Name);
		string text2 = text;
		List<Tuple<PropertyIdentifier, BindingExpression>> list = new List<Tuple<PropertyIdentifier, BindingExpression>>();
		foreach (KeyValuePair<PropertyIdentifier, PropertyExpression> setProperty in SetProperties)
		{
			if (setProperty.Value is BindingExpression bindingExpression && string.IsNullOrEmpty(bindingExpression.ElementName))
			{
				list.Add(new Tuple<PropertyIdentifier, BindingExpression>(setProperty.Key, bindingExpression));
			}
		}
		foreach (Tuple<PropertyIdentifier, BindingExpression> binding in list)
		{
			IEnumerable<ParsedMergeItem> parsedElements = resolver.ParsedElements;
			Func<ParsedMergeItem, bool> predicate = (ParsedMergeItem item) => item.Element is DataItem && ((DataItem)item.Element).Name.ToString() == binding.Item2.Path;
			ParsedMergeItem parsedMergeItem = parsedElements.SingleOrDefault(predicate);
			if (parsedMergeItem == null)
			{
				ClearValueProperty(binding.Item1);
				continue;
			}
			DataItem dataItem = parsedMergeItem.Element as DataItem;
			dataItem.CallDirection = ParameterCallDirection.None;
			dataItem.CallIndex = -1;
			string text3 = QualifiedName.ToStringOrDefault(dataItem.Name);
			string text4 = text2;
			if (text3 != text)
			{
				text4 = resolver.GetUniqueName(text3, new List<IQualifiedScope> { virtualInstrument, virtualInstrument.FrontPanel });
			}
			dataItem.Name = new QualifiedName(text4);
			binding.Item2.Path = text4;
		}
		ClearValueProperty(new PropertyIdentifier("ContextID", typeof(DataTemplateProxy)));
	}

	public void Placed(PlacementReleaseEventArgs args)
	{
		bool flag = this.GetDefaultPropertyDataItem()?.DataAccessors.Any() ?? false;
		if (args.Status != PlacementStatus.Placed || args.NewItems.Count() != 1 || args.IsPaste || flag)
		{
			return;
		}
		UIElement view = (UIElement)(object)args.NewItems.First().View;
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)view);
		if (designer == null || Label == null || !Label.GetBuddyElementVisible())
		{
			return;
		}
		FrameworkElement labelVisual = designer.TryGetVisualForModel(Label);
		TextTool textTool = TextTool.GetTextTool((DependencyObject)(object)view);
		if (textTool != null && labelVisual != null)
		{
			Host.Dispatcher.BeginInvoke((Action)(() =>
			{
				textTool.EditText(labelVisual);
			}));
		}
	}

	public virtual bool CanEditText(FrameworkElement source)
	{
		return false;
	}

	public virtual void CustomizeTextBox(TextBox box)
	{
	}

	public virtual FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate)
	{
		return null;
	}

	public virtual FrameworkElement EditText(FrameworkElement source)
	{
		return null;
	}

	public virtual void FinishEdit(FrameworkElement source)
	{
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "frontpanelmodelelement", Justification = "TODO")]
	public virtual string GetText(FrameworkElement source)
	{
		throw new InvalidOperationException("Can't edit text for base frontpanelmodelelement");
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "frontpanelmodelelement", Justification = "TODO")]
	public virtual void SetText(FrameworkElement source, string value)
	{
		throw new InvalidOperationException("Can't edit text for base frontpanelmodelelement");
	}

	public static bool IsDroppable(XamlElement element)
	{
		bool result = false;
		if (element is IDropObject { IsDropObject: not false })
		{
			if (element.Children.Count > 0)
			{
				result = true;
				foreach (XamlElement item in element.Children.Cast<XamlElement>())
				{
					if (!IsDroppable(item))
					{
						result = false;
						break;
					}
				}
			}
			else
			{
				result = true;
			}
		}
		return result;
	}

	public bool ShouldPropertyEdit(IEnumerable<IPropertyEdit> selectedItems)
	{
		if (GetOwnerElement() is IPropertyEdit value)
		{
			return !selectedItems.Contains(value);
		}
		return true;
	}

	public virtual bool? IsControl()
	{
		return null;
	}

	public virtual bool SwitchControlAndIndicator(bool toIndicator)
	{
		return false;
	}
}
