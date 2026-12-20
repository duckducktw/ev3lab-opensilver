using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

[Export(typeof(IXamlElementInitializer))]
[ExportMetadata("InitializedType", typeof(FrontPanelModelElement))]
public class FrontPanelModelElementHelper : IXamlElementInitializer
{
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static readonly PropertyIdentifier _rotationAngleIdentifier = new PropertyIdentifier("RotationAngle", typeof(ControlStateProperties));

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static readonly PropertyIdentifier _scaleXIdentifier = new PropertyIdentifier("ScaleX", typeof(ControlStateProperties));

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static readonly PropertyIdentifier _scaleYIdentifier = new PropertyIdentifier("ScaleY", typeof(ControlStateProperties));

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static readonly PropertyIdentifier _skewXIdentifier = new PropertyIdentifier("SkewX", typeof(ControlStateProperties));

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static readonly PropertyIdentifier _skewYIdentifier = new PropertyIdentifier("SkewY", typeof(ControlStateProperties));

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static readonly PropertyIdentifier _translateXIdentifier = new PropertyIdentifier("TranslateX", typeof(ControlStateProperties));

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static readonly PropertyIdentifier _translateYIdentifier = new PropertyIdentifier("TranslateY", typeof(ControlStateProperties));

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static readonly PropertyIdentifier _centerXIdentifier = new PropertyIdentifier("CenterX", typeof(ControlStateProperties));

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static readonly PropertyIdentifier _centerYIdentifier = new PropertyIdentifier("CenterY", typeof(ControlStateProperties));

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO - I don't know why this can't be the base type")]
	public static XamlElement CreateAnimationPropertiesProperty(FrontPanelModelElement fp)
	{
		return fp.GetReferenceProperty(AnimationPropertiesWrapper.AnimationsIdentifier, createIfNotExists: true);
	}

	public static void AddAnimation(XamlElement fp, GenericAnimation animation)
	{
		DictionaryModelElement dictionaryModelElement = (DictionaryModelElement)fp.GetReferenceProperty(new PropertyIdentifier("Resources"));
		XamlElement value = animation.Storyboard.CreateModelForStoryboard(dictionaryModelElement.Host);
		dictionaryModelElement.Add(animation.Name, value);
	}

	public static IEnumerable<GenericAnimation> GetAnimations(FrontPanelModelElement fp)
	{
		DictionaryModelElement dict = (DictionaryModelElement)fp.GetReferenceProperty(new PropertyIdentifier("Resources"));
		if (dict == null)
		{
			yield break;
		}
		foreach (object value in dict.Keys)
		{
			dict.TryGetObjectValue(value, out var storyboard);
			if (storyboard is Storyboard)
			{
				yield return new GenericAnimation
				{
					Storyboard = (Storyboard)((storyboard is Storyboard) ? storyboard : null),
					Name = (string)value
				};
			}
		}
	}

	public static void UpdateAllAnimationRefs(FrontPanelModelElement fp, string oldName, string newName)
	{
		Element element = fp;
		while (!(element is FrontPanel) && element != null)
		{
			element = element.Parent;
		}
		if (element != null)
		{
			UpdateAnimationRefs(element, oldName, newName);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<System.Collections.Generic.KeyValuePair`2<System.String,System.Windows.Media.Animation.Storyboard>>", Justification = "TODO")]
	private static void UpdateAnimationRefs(Element el, string oldName, string newName)
	{
		if (el is XamlElement { IsPureModel: false } xamlElement)
		{
			DictionaryModelElement dictionaryModelElement = (DictionaryModelElement)xamlElement.GetReferenceProperty(new PropertyIdentifier("Resources"));
			if (dictionaryModelElement != null)
			{
				PropertyIdentifier propertyIdentifier = new PropertyIdentifier("TargetName", typeof(Storyboard));
				new List<KeyValuePair<string, Storyboard>>();
				foreach (object key in dictionaryModelElement.Keys)
				{
					XamlElement xamlElement2 = dictionaryModelElement[key];
					if (!typeof(Storyboard).IsAssignableFrom(xamlElement2.ReflectedType))
					{
						continue;
					}
					foreach (XamlElement child in xamlElement2.Children)
					{
						string text = (string)child.GetValueProperty(propertyIdentifier);
						if (text == oldName)
						{
							child.SetValueProperty(propertyIdentifier, newName);
						}
					}
				}
			}
		}
		foreach (Element child2 in el.Children)
		{
			UpdateAnimationRefs(child2, oldName, newName);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO - I don't know why this can't be the base type")]
	public static XamlElement CreateEventPropertiesProperty(FrontPanelModelElement fp)
	{
		XamlElement xamlElement = null;
		return fp.GetReferenceProperty(EventPropertiesWrapper.EventsIdentifier, createIfNotExists: true);
	}

	public static void UpdateAllEventRefs(FrontPanelModelElement fp, string oldName, string newName)
	{
		Element element = fp;
		while (!(element is FrontPanel) && element != null)
		{
			element = element.Parent;
		}
		if (element != null)
		{
			UpdateEventRefs(element, oldName, newName);
		}
	}

	private static void UpdateEventRefs(Element el, string oldName, string newName)
	{
		if (el is XamlElement { IsPureModel: false } xamlElement)
		{
			XamlElement referenceProperty = xamlElement.GetReferenceProperty(EventPropertiesWrapper.EventsIdentifier);
			if (referenceProperty != null && !referenceProperty.IsPureModel)
			{
				bool flag = false;
				List<EventInfo> list = (List<EventInfo>)referenceProperty.GetValueProperty(new PropertyIdentifier("Events"));
				foreach (EventInfo item in list)
				{
					if (item.ControlName == oldName)
					{
						flag = true;
					}
				}
				if (flag)
				{
					ListModelElement listModelElement = (ListModelElement)xamlElement.Host.CompositionContainer.GetExportedValue<XamlElementFactory>().FromType(typeof(List<EventInfo>), new object[0]);
					foreach (EventInfo item2 in list)
					{
						EventInfo eventInfo = new EventInfo(item2);
						eventInfo.PanelEventHelpers = new PanelEventHelpers();
						if (eventInfo.ControlName == oldName)
						{
							eventInfo.ControlName = newName;
						}
						listModelElement.AddObject(eventInfo);
					}
					referenceProperty = xamlElement.Host.CompositionContainer.GetExportedValue<XamlElementFactory>().FromType(typeof(EventContainer), new object[0]);
					referenceProperty.SetValueProperty(new PropertyIdentifier("Events"), listModelElement);
					xamlElement.SetValueProperty(EventPropertiesWrapper.EventsIdentifier, referenceProperty, useTransactions: true);
				}
			}
		}
		foreach (Element child in el.Children)
		{
			UpdateEventRefs(child, oldName, newName);
		}
	}

	public static void CreateLabelProxy(FrontPanelModelElement owner, FrontPanelModelElement item, string name, bool isVisible)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (owner.Parent != null)
		{
			item.SetValueProperty(new PropertyIdentifier("Text", null), name, useTransactions: false);
			item.SetValueProperty(new PropertyIdentifier("SnapTo", typeof(DesignerNodeProperties)), false);
			item.Name = new QualifiedName(owner.ParentScope.GetUniqueName("Label"));
			item.SetOwnerElement(owner);
			owner.AddBuddyElement(item, "Label");
			item.SetBuddyElementOffset(new Point(0.0, -20.0));
			item.SetBuddyElementVisible(isVisible);
			item.SetBuddyElementLocked(locked: false);
			owner.Parent.Children.Add(item);
			double num = (owner.IsValuePropertySet(PropertyIdentifier.CanvasLeft) ? ((double)owner.GetValueProperty(PropertyIdentifier.CanvasLeft)) : 0.0);
			double num2 = (owner.IsValuePropertySet(PropertyIdentifier.CanvasTop) ? ((double)owner.GetValueProperty(PropertyIdentifier.CanvasTop)) : 0.0);
			item.SetValueProperty(PropertyIdentifier.CanvasLeft, num);
			item.SetValueProperty(PropertyIdentifier.CanvasTop, num2 - 20.0);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static void SetLabelAnimations(FrontPanelModelElement labelOwner, FrontPanelModelElement label)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		ClearLabelAnimations(label);
		IEnumerable<GenericAnimation> animations = GetAnimations(labelOwner);
		foreach (GenericAnimation item in animations)
		{
			GenericAnimation genericAnimation = new GenericAnimation(item);
			foreach (Timeline item2 in (PresentationFrameworkCollection<Timeline>)(object)genericAnimation.Storyboard.Children)
			{
				string text = AnimationSpecialProperties.PropertyPathToName(Storyboard.GetTargetProperty(item2).Path);
				AnimationSpecialProperties.MaybeAddTransform(label, text);
				Storyboard.SetTargetName(item2, label.Name.ToString());
				Point buddyElementOffset = label.GetBuddyElementOffset();
				if (AnimationSpecialProperties.IsRotationAngle(text))
				{
					object valueProperty = label.GetValueProperty(new PropertyIdentifier("RenderTransform"));
					TransformGroup val = (TransformGroup)((valueProperty is TransformGroup) ? valueProperty : null);
					foreach (Transform item3 in (PresentationFrameworkCollection<Transform>)(object)val.Children)
					{
						if (item3 is RotateTransform)
						{
							Transform obj = ((item3 is RotateTransform) ? item3 : null);
							((RotateTransform)obj).CenterX = ((RotateTransform)obj).CenterX - buddyElementOffset.X;
							Transform obj2 = ((item3 is RotateTransform) ? item3 : null);
							((RotateTransform)obj2).CenterY = ((RotateTransform)obj2).CenterY - buddyElementOffset.Y;
							break;
						}
					}
					label.SetValueProperty(new PropertyIdentifier("RenderTransform"), val, useTransactions: false);
				}
				else if (AnimationSpecialProperties.IsScaleX(text))
				{
					object valueProperty2 = label.GetValueProperty(new PropertyIdentifier("RenderTransform"));
					TransformGroup val2 = (TransformGroup)((valueProperty2 is TransformGroup) ? valueProperty2 : null);
					foreach (Transform item4 in (PresentationFrameworkCollection<Transform>)(object)val2.Children)
					{
						if (item4 is ScaleTransform)
						{
							Transform obj3 = ((item4 is ScaleTransform) ? item4 : null);
							((ScaleTransform)obj3).CenterX = ((ScaleTransform)obj3).CenterX - buddyElementOffset.X;
							break;
						}
					}
					label.SetValueProperty(new PropertyIdentifier("RenderTransform"), val2, useTransactions: false);
				}
				else
				{
					if (!AnimationSpecialProperties.IsScaleY(text))
					{
						continue;
					}
					object valueProperty3 = label.GetValueProperty(new PropertyIdentifier("RenderTransform"));
					TransformGroup val3 = (TransformGroup)((valueProperty3 is TransformGroup) ? valueProperty3 : null);
					foreach (Transform item5 in (PresentationFrameworkCollection<Transform>)(object)val3.Children)
					{
						if (item5 is ScaleTransform)
						{
							Transform obj4 = ((item5 is ScaleTransform) ? item5 : null);
							((ScaleTransform)obj4).CenterY = ((ScaleTransform)obj4).CenterY - buddyElementOffset.Y;
							break;
						}
					}
					label.SetValueProperty(new PropertyIdentifier("RenderTransform"), val3, useTransactions: false);
				}
			}
			AddAnimation(label, genericAnimation);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO-Idon'tknowwhythiscan'tbethebasetype")]
	public static void ClearLabelAnimations(FrontPanelModelElement label)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Expected Obj, but got Unknown
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		DictionaryModelElement dictionaryModelElement = (DictionaryModelElement)label.GetReferenceProperty(new PropertyIdentifier("Resources"), createIfNotExists: true);
		List<object> list = new List<object>();
		foreach (KeyValuePair<object, XamlElement> item in dictionaryModelElement)
		{
			if ((object)item.Value.ReflectedType != typeof(Storyboard))
			{
				continue;
			}
			dictionaryModelElement.TryGetObjectValue(item.Key, out var value);
			Storyboard val = (Storyboard)value;
			foreach (Timeline item2 in (PresentationFrameworkCollection<Timeline>)(object)val.Children)
			{
				string propertyName = AnimationSpecialProperties.PropertyPathToName(Storyboard.GetTargetProperty(item2).Path);
				Point buddyElementOffset = label.GetBuddyElementOffset();
				if (AnimationSpecialProperties.IsRotationAngle(propertyName))
				{
					object valueProperty = label.GetValueProperty(new PropertyIdentifier("RenderTransform"));
					TransformGroup val2 = (TransformGroup)((valueProperty is TransformGroup) ? valueProperty : null);
					foreach (Transform item3 in (PresentationFrameworkCollection<Transform>)(object)val2.Children)
					{
						if (item3 is RotateTransform)
						{
							Transform obj = ((item3 is RotateTransform) ? item3 : null);
							((RotateTransform)obj).CenterX = ((RotateTransform)obj).CenterX + buddyElementOffset.X;
							Transform obj2 = ((item3 is RotateTransform) ? item3 : null);
							((RotateTransform)obj2).CenterY = ((RotateTransform)obj2).CenterY + buddyElementOffset.Y;
							break;
						}
					}
					label.SetValueProperty(new PropertyIdentifier("RenderTransform"), val2, useTransactions: false);
				}
				else if (AnimationSpecialProperties.IsScaleX(propertyName))
				{
					object valueProperty2 = label.GetValueProperty(new PropertyIdentifier("RenderTransform"));
					TransformGroup val3 = (TransformGroup)((valueProperty2 is TransformGroup) ? valueProperty2 : null);
					foreach (Transform item4 in (PresentationFrameworkCollection<Transform>)(object)val3.Children)
					{
						if (item4 is ScaleTransform)
						{
							Transform obj3 = ((item4 is ScaleTransform) ? item4 : null);
							((ScaleTransform)obj3).CenterX = ((ScaleTransform)obj3).CenterX + buddyElementOffset.X;
							break;
						}
					}
					label.SetValueProperty(new PropertyIdentifier("RenderTransform"), val3, useTransactions: false);
				}
				else
				{
					if (!AnimationSpecialProperties.IsScaleY(propertyName))
					{
						continue;
					}
					object valueProperty3 = label.GetValueProperty(new PropertyIdentifier("RenderTransform"));
					TransformGroup val4 = (TransformGroup)((valueProperty3 is TransformGroup) ? valueProperty3 : null);
					foreach (Transform item5 in (PresentationFrameworkCollection<Transform>)(object)val4.Children)
					{
						if (item5 is ScaleTransform)
						{
							Transform obj4 = ((item5 is ScaleTransform) ? item5 : null);
							((ScaleTransform)obj4).CenterY = ((ScaleTransform)obj4).CenterY + buddyElementOffset.Y;
							break;
						}
					}
					label.SetValueProperty(new PropertyIdentifier("RenderTransform"), val4, useTransactions: false);
				}
			}
			list.Add(item.Key);
		}
		foreach (object item6 in list)
		{
			dictionaryModelElement.Remove(item6);
		}
	}

	public static void MakeLabel(FrontPanelModelElement fp, bool isVisible)
	{
		if (!fp.HasBuddy("Label"))
		{
			FrontPanelModelElement frontPanelModelElement = (FrontPanelModelElement)fp.Host.CompositionContainer.GetExportedValue<XamlElementFactory>().FromType(typeof(TextBlock), new object[0]);
			if (fp.Name != null)
			{
				CreateLabelProxy(fp, frontPanelModelElement, fp.Name.ToString(), isVisible);
			}
			CreateAnimationPropertiesProperty(frontPanelModelElement);
			CreateEventPropertiesProperty(frontPanelModelElement);
		}
	}

	public virtual void Initialize(XamlElement xamlElement)
	{
		if (xamlElement is FrontPanelModelElement fp)
		{
			CreateAnimationPropertiesProperty(fp);
			CreateEventPropertiesProperty(fp);
		}
	}
}
