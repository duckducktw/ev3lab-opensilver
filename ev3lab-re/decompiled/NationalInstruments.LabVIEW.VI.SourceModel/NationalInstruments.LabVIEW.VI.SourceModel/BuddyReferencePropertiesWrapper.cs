using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public static class BuddyReferencePropertiesWrapper
{
	public static readonly PropertyIdentifier BuddyPropertiesIdentifier = new PropertyIdentifier("BuddyProperties", typeof(BuddyReferenceProperties));

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO - I don't know why this can't be the base type")]
	public static BuddyProperties GetBuddyProperties(UIElement obj)
	{
		return ((DependencyObject)obj).GetValue(BuddyReferenceProperties.BuddyPropertiesProperty) as BuddyProperties;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "l", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO-Idon'tknowwhythiscan'tbethebasetype")]
	public static void SetBuddyProperties(UIElement obj, BuddyProperties l)
	{
		((DependencyObject)obj).SetValue(BuddyReferenceProperties.BuddyPropertiesProperty, (object)l);
	}

	public static XamlElement GetBuddyProps(XamlElement obj)
	{
		XamlElement referenceProperty = obj.GetReferenceProperty(BuddyPropertiesIdentifier, createIfNotExists: true);
		if (!referenceProperty.IsValuePropertySet(new PropertyIdentifier("BuddyReferences")))
		{
			BuddyReferenceDictionaryWrapper value = new BuddyReferenceDictionaryWrapper();
			referenceProperty.SetValueProperty(new PropertyIdentifier("BuddyReferences"), value);
		}
		return referenceProperty;
	}

	public static BuddyReferenceDictionaryWrapper GetBuddyReferences(XamlElement obj)
	{
		XamlElement buddyProps = GetBuddyProps(obj);
		buddyProps.TryGetValueProperty<BuddyReferenceDictionaryWrapper>(new PropertyIdentifier("BuddyReferences"), out var value);
		return value;
	}

	[Todo("Ben Leedom", "Probably have to pass buddyList by proxy later")]
	public static void SetBuddyReferences(XamlElement obj, BuddyReferenceDictionaryWrapper buddyList)
	{
		XamlElement buddyProps = GetBuddyProps(obj);
		buddyProps.SetValueProperty(new PropertyIdentifier("BuddyReferences"), buddyList);
	}

	public static string GetBuddyOwner(XamlElement obj)
	{
		XamlElement referenceProperty = obj.GetReferenceProperty(BuddyPropertiesIdentifier, createIfNotExists: true);
		if (!referenceProperty.IsValuePropertySet(new PropertyIdentifier("BuddyReferences")))
		{
			return string.Empty;
		}
		XamlElement buddyProps = GetBuddyProps(obj);
		if (!buddyProps.IsValuePropertySet(new PropertyIdentifier("BuddyOwner")))
		{
			return null;
		}
		return (string)buddyProps.GetValueProperty(new PropertyIdentifier("BuddyOwner"));
	}

	public static void SetBuddyOwner(XamlElement obj, string control)
	{
		XamlElement buddyProps = GetBuddyProps(obj);
		buddyProps.SetValueProperty(new PropertyIdentifier("BuddyOwner"), control);
	}

	public static bool GetBuddyVisible(XamlElement obj)
	{
		XamlElement buddyProps = GetBuddyProps(obj);
		if (!buddyProps.IsValuePropertySet(new PropertyIdentifier("BuddyVisible")))
		{
			return false;
		}
		return (bool)buddyProps.GetValueProperty(new PropertyIdentifier("BuddyVisible"));
	}

	public static void SetBuddyVisible(XamlElement obj, bool visible)
	{
		XamlElement buddyProps = GetBuddyProps(obj);
		buddyProps.SetValueProperty(new PropertyIdentifier("BuddyVisible"), visible);
	}

	public static bool GetBuddyLocked(XamlElement obj)
	{
		XamlElement buddyProps = GetBuddyProps(obj);
		if (!buddyProps.IsValuePropertySet(new PropertyIdentifier("BuddyLocked")))
		{
			return false;
		}
		return (bool)buddyProps.GetValueProperty(new PropertyIdentifier("BuddyLocked"));
	}

	public static void SetBuddyLocked(XamlElement obj, bool locked)
	{
		XamlElement buddyProps = GetBuddyProps(obj);
		buddyProps.SetValueProperty(new PropertyIdentifier("BuddyLocked"), locked);
	}

	public static Point GetBuddyOffset(XamlElement obj)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		XamlElement buddyProps = GetBuddyProps(obj);
		if (!buddyProps.IsValuePropertySet(new PropertyIdentifier("BuddyOffset")))
		{
			return default;
		}
		return (Point)buddyProps.GetValueProperty(new PropertyIdentifier("BuddyOffset"));
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Offset", Justification = "TODO")]
	public static void SetBuddyOffset(XamlElement obj, Point Offset)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		XamlElement buddyProps = GetBuddyProps(obj);
		buddyProps.SetValueProperty(new PropertyIdentifier("BuddyOffset"), Offset);
	}
}
