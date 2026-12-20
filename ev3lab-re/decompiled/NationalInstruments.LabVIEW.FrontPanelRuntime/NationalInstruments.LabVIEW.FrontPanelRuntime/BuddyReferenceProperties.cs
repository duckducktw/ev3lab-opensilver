using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public sealed class BuddyReferenceProperties
{
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static readonly DependencyProperty BuddyPropertiesProperty = DependencyProperty.RegisterAttached("BuddyProperties", typeof(BuddyProperties), typeof(BuddyReferenceProperties), (PropertyMetadata)null);

	private BuddyReferenceProperties()
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO - I don't know why this can't be the base type")]
	public static BuddyProperties GetBuddyProperties(UIElement obj)
	{
		return ((DependencyObject)obj).GetValue(BuddyPropertiesProperty) as BuddyProperties;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "l", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO-Idon'tknowwhythiscan'tbethebasetype")]
	public static void SetBuddyProperties(UIElement obj, BuddyProperties l)
	{
		((DependencyObject)obj).SetValue(BuddyPropertiesProperty, (object)l);
	}
}
