using System;
using System.Windows;
using NationalInstruments.Controls.Primitives.Regions.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public sealed class RegionElement
{
	private readonly UIElement _privateBackingFieldForProperty_Element;

	private readonly RegionGeometry _privateBackingFieldForProperty_Bounds;

	private readonly Action<RegionElement> _privateBackingFieldForProperty_DelayedInitializer;

	internal Thickness OcclusionMargin
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return Bounds.LayoutSettings.OcclusionMargin;
		}
	}

	internal bool IsOccludable
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			Thickness occlusionMargin = OcclusionMargin;
			bool flag = double.IsNaN(occlusionMargin.Left + occlusionMargin.Top + occlusionMargin.Right + occlusionMargin.Bottom);
			return !flag;
		}
	}

	public UIElement Element => _privateBackingFieldForProperty_Element;

	public RegionGeometry Bounds => _privateBackingFieldForProperty_Bounds;

	public Action<RegionElement> DelayedInitializer => _privateBackingFieldForProperty_DelayedInitializer;

	public static RegionElement FromUIElementSettings(UIElement element, RegionGeometry parentBounds)
	{
		element.GuardParam<UIElement>("element").NotNull();
		parentBounds.GuardParam("parentBounds").NotNull();
		IRegionLayoutSettingsProvider provider = RegionLayoutSettingsProvider.GetProvider(element);
		return new RegionElement(element, parentBounds.GetChildGeometry(provider));
	}

	public override string ToString()
	{
		string text = ((object)Element).ToString();
		if (text == ((object)Element).GetType().ToString())
		{
			text = ((object)Element).GetType().GetDisplayName();
		}
		return "RegionElement: Element={0}".FormatWithCurrentCulture(text);
	}

	public RegionElement(UIElement element, RegionGeometry bounds, Action<RegionElement> delayedInitializer)
	{
		element.GuardParam<UIElement>("element").NotNull();
		bounds.GuardParam("bounds").NotNull();
		_privateBackingFieldForProperty_Element = element;
		_privateBackingFieldForProperty_Bounds = bounds;
		_privateBackingFieldForProperty_DelayedInitializer = delayedInitializer;
	}

	public RegionElement(UIElement element, RegionGeometry bounds)
		: this(element, bounds, null)
	{
	}
}
