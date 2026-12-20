using System.Windows;

namespace NationalInstruments.ContextHelp;

public static class AttachedProperties
{
	public static readonly DependencyProperty HelpIdProperty = DependencyProperty.RegisterAttached("HelpId", typeof(string), typeof(AttachedProperties), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty HasHelpProperty = DependencyProperty.RegisterAttached("HasHelp", typeof(bool), typeof(AttachedProperties), new PropertyMetadata((object)false));

	public static readonly DependencyProperty DomainIdProperty = DependencyProperty.RegisterAttached("DomainId", typeof(string), typeof(AttachedProperties), new PropertyMetadata((object)string.Empty));

	public static readonly DependencyProperty HasComponentHelpProperty = DependencyProperty.RegisterAttached("HasComponentHelp", typeof(bool), typeof(AttachedProperties), new PropertyMetadata((object)false));

	public static void SetHelpId(DependencyObject element, string value)
	{
		element.SetValue(HelpIdProperty, (object)value);
	}

	public static string GetHelpId(DependencyObject element)
	{
		return (string)element.GetValue(HelpIdProperty);
	}

	public static void SetDomainId(DependencyObject element, string value)
	{
		element.SetValue(DomainIdProperty, (object)value);
	}

	public static string GetDomainId(DependencyObject element)
	{
		return (string)element.GetValue(DomainIdProperty);
	}

	public static void SetHasHelp(DependencyObject element, bool value)
	{
		element.SetValue(HasHelpProperty, (object)value);
	}

	public static bool GetHasHelp(DependencyObject element)
	{
		return (bool)element.GetValue(HasHelpProperty);
	}

	public static bool GetHasComponentHelp(DependencyObject element)
	{
		return (bool)element.GetValue(HasComponentHelpProperty);
	}

	public static void SetHasComponentHelp(DependencyObject element, bool value)
	{
		element.SetValue(HasComponentHelpProperty, (object)value);
	}

	static AttachedProperties()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Expected Obj, but got Unknown
	}
}
