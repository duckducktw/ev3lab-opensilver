using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media.Animation;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class AnimationHelpers
{
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	public static XamlElement CreateModelForStoryboard(this Storyboard storyboard, ICompositionHost host)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
		//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Expected Obj, but got Unknown
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Expected Obj, but got Unknown
		//IL_0301: Unknown result type (might be due to invalid IL or missing references)
		//IL_0308: Expected Obj, but got Unknown
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0347: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		XamlElementFactory exportedValue = host.GetExportedValue<XamlElementFactory>();
		XamlElement xamlElement = exportedValue.FromType(typeof(Storyboard), new object[0]);
		xamlElement.SetValueProperty(new PropertyIdentifier("RepeatBehavior"), ((Timeline)storyboard).RepeatBehavior);
		xamlElement.SetValueProperty(new PropertyIdentifier("AutoReverse"), ((Timeline)storyboard).AutoReverse);
		ListModelElement listModelElement = xamlElement.GetReferenceProperty(new PropertyIdentifier("Children"), createIfNotExists: true) as ListModelElement;
		foreach (Timeline item in (PresentationFrameworkCollection<Timeline>)(object)storyboard.Children)
		{
			XamlElement xamlElement2 = null;
			if (item is DoubleAnimation)
			{
				DoubleAnimation val = (DoubleAnimation)item;
				xamlElement2 = exportedValue.FromType(typeof(DoubleAnimation), new object[0]);
				xamlElement2.SetValueProperty(new PropertyIdentifier("From"), val.From);
				xamlElement2.SetValueProperty(new PropertyIdentifier("To"), val.To);
			}
			else if (item is DoubleAnimationUsingKeyFrames)
			{
				xamlElement2 = exportedValue.FromType(typeof(DoubleAnimationUsingKeyFrames), new object[0]);
			}
			else if (item is ColorAnimation)
			{
				ColorAnimation val2 = (ColorAnimation)item;
				xamlElement2 = exportedValue.FromType(typeof(ColorAnimation), new object[0]);
				xamlElement2.SetValueProperty(new PropertyIdentifier("From"), val2.From);
				xamlElement2.SetValueProperty(new PropertyIdentifier("To"), val2.To);
			}
			else if (item is ColorAnimationUsingKeyFrames)
			{
				xamlElement2 = exportedValue.FromType(typeof(ColorAnimationUsingKeyFrames), new object[0]);
			}
			xamlElement2.SetValueProperty(new PropertyIdentifier("BeginTime"), item.BeginTime);
			xamlElement2.SetValueProperty(new PropertyIdentifier("Duration"), item.Duration);
			PropertyPath targetProperty = Storyboard.GetTargetProperty(item);
			if (targetProperty != null)
			{
				xamlElement2.SetValueProperty(new PropertyIdentifier("TargetProperty", typeof(Storyboard)), targetProperty);
			}
			string targetName = Storyboard.GetTargetName(item);
			if (targetName != null)
			{
				xamlElement2.SetValueProperty(new PropertyIdentifier("TargetName", typeof(Storyboard)), targetName);
			}
			if (item is DoubleAnimationUsingKeyFrames)
			{
				ListModelElement listModelElement2 = xamlElement2.GetReferenceProperty(new PropertyIdentifier("KeyFrames"), createIfNotExists: true) as ListModelElement;
				DoubleAnimationUsingKeyFrames val3 = (DoubleAnimationUsingKeyFrames)item;
				foreach (DoubleKeyFrame item2 in (PresentationFrameworkCollection<DoubleKeyFrame>)(object)val3.KeyFrames)
				{
					XamlElement xamlElement3 = exportedValue.FromType(typeof(LinearDoubleKeyFrame), new object[0]);
					xamlElement3.SetValueProperty(new PropertyIdentifier("KeyTime"), item2.KeyTime);
					xamlElement3.SetValueProperty(new PropertyIdentifier("Value"), item2.Value);
					listModelElement2.Add(xamlElement3);
				}
			}
			else if (item is ColorAnimationUsingKeyFrames)
			{
				ListModelElement listModelElement3 = xamlElement2.GetReferenceProperty(new PropertyIdentifier("KeyFrames"), createIfNotExists: true) as ListModelElement;
				ColorAnimationUsingKeyFrames val4 = (ColorAnimationUsingKeyFrames)item;
				foreach (ColorKeyFrame item3 in (PresentationFrameworkCollection<ColorKeyFrame>)(object)val4.KeyFrames)
				{
					XamlElement xamlElement4 = exportedValue.FromType(typeof(LinearColorKeyFrame), new object[0]);
					xamlElement4.SetValueProperty(new PropertyIdentifier("KeyTime"), item3.KeyTime);
					xamlElement4.SetValueProperty(new PropertyIdentifier("Value"), item3.Value);
					listModelElement3.Add(xamlElement4);
				}
			}
			listModelElement.Add(xamlElement2);
		}
		return xamlElement;
	}
}
