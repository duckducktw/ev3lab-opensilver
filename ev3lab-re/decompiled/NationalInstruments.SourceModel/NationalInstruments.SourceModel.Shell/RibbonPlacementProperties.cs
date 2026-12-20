using System.Windows;

namespace NationalInstruments.SourceModel.Shell;

public static class RibbonPlacementProperties
{
	public static readonly DependencyProperty ForPrimaryTabProperty = DependencyProperty.RegisterAttached("ForPrimaryTab", typeof(bool), typeof(RibbonPlacementProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(true, FrameworkPropertyMetadataOptions.None));

	public static readonly DependencyProperty RibbonGroupWeightProperty = DependencyProperty.RegisterAttached("RibbonGroupWeight", typeof(double), typeof(RibbonPlacementProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(0.5, FrameworkPropertyMetadataOptions.None));

	public static readonly DependencyProperty RibbonTabWeightProperty = DependencyProperty.RegisterAttached("RibbonTabWeight", typeof(double), typeof(RibbonPlacementProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(0.5, FrameworkPropertyMetadataOptions.None));

	public static readonly DependencyProperty ContextualTabNameProperty = DependencyProperty.RegisterAttached("ContextualTabName", typeof(string), typeof(RibbonPlacementProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata("SELECTED_ITEM_CONTEXT", FrameworkPropertyMetadataOptions.None));

	public static readonly DependencyProperty ContextualTabIndexProperty = DependencyProperty.RegisterAttached("ContextualTabIndex", typeof(int), typeof(RibbonPlacementProperties), (PropertyMetadata)(object)new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.None));

	public static void SetForPrimaryTab(DependencyObject element, bool forPrimaryTab)
	{
		element.SetValue(ForPrimaryTabProperty, (object)forPrimaryTab);
	}

	public static bool GetForPrimaryTab(DependencyObject element)
	{
		return (bool)element.GetValue(ForPrimaryTabProperty);
	}

	public static void SetRibbonGroupWeight(DependencyObject element, double weight)
	{
		element.SetValue(RibbonGroupWeightProperty, (object)weight);
	}

	public static double GetRibbonGroupWeight(DependencyObject element)
	{
		return (double)element.GetValue(RibbonGroupWeightProperty);
	}

	public static void SetRibbonTabWeight(DependencyObject element, double weight)
	{
		element.SetValue(RibbonTabWeightProperty, (object)weight);
	}

	public static double GetRibbonTabWeight(DependencyObject element)
	{
		return (double)element.GetValue(RibbonTabWeightProperty);
	}

	public static string GetContextualTabName(DependencyObject element)
	{
		return (string)element.GetValue(ContextualTabNameProperty);
	}

	public static void SetContextualTabName(DependencyObject element, string name)
	{
		element.SetValue(ContextualTabNameProperty, (object)name);
	}

	public static void SetContextualTabIndex(DependencyObject element, int index)
	{
		element.SetValue(ContextualTabIndexProperty, (object)index);
	}

	public static int GetContextualTabIndex(DependencyObject element)
	{
		return (int)element.GetValue(ContextualTabIndexProperty);
	}
}
