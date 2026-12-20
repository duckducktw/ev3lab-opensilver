using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class AnimationPropertiesWrapper
{
	public static readonly PropertyIdentifier AnimationsIdentifier = new PropertyIdentifier("Animations", typeof(AnimationProperties));

	public static AnimationsContainer GetAnimations(DependencyObject obj)
	{
		return obj.GetValue(AnimationProperties.AnimationsProperty) as AnimationsContainer;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "l", Justification = "TODO")]
	public static void SetAnimations(DependencyObject obj, AnimationsContainer l)
	{
		obj.SetValue(AnimationProperties.AnimationsProperty, (object)l);
	}
}
