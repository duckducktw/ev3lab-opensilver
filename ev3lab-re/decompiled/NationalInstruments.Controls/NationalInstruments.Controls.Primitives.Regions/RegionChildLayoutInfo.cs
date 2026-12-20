using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public sealed class RegionChildLayoutInfo
{
	private RegionGeometry _parentGeometry;

	private readonly IRegionChild _privateBackingFieldForProperty_Child;

	private readonly IList<RegionElement> _privateBackingFieldForProperty_Elements;

	private IWeakEventListener<IRegionLayoutSettingsProvider> _privateBackingFieldForProperty_LayoutSettingsListener;

	public RegionGeometry ParentGeometry
	{
		get
		{
			return _parentGeometry;
		}
		internal set
		{
			_parentGeometry = value;
		}
	}

	internal RegionPanelOperations Owner { get; set; }

	public IRegionChild Child => _privateBackingFieldForProperty_Child;

	public IList<RegionElement> Elements => _privateBackingFieldForProperty_Elements;

	internal IWeakEventListener<IRegionLayoutSettingsProvider> LayoutSettingsListener
	{
		get
		{
			if (object.ReferenceEquals(_privateBackingFieldForProperty_LayoutSettingsListener, null))
			{
				LayoutSettingsListener = WeakEvent.CreateRegionLayoutSettingsProviderInvalidatedListener(InvalidateLayoutSettings);
			}
			return _privateBackingFieldForProperty_LayoutSettingsListener;
		}
		set
		{
			if (!EqualityComparer<IWeakEventListener<IRegionLayoutSettingsProvider>>.Default.Equals(_privateBackingFieldForProperty_LayoutSettingsListener, value))
			{
				_privateBackingFieldForProperty_LayoutSettingsListener = value;
			}
		}
	}

	public RegionChildLayoutInfo(IRegionChild child, RegionGeometry parentGeometry)
		: this(child)
	{
		parentGeometry.GuardParam("parentGeometry").NotNull();
		ParentGeometry = parentGeometry;
	}

	public Size MeasureReferenceElement(UIElement referenceElement)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		RegionPanel regionPanel = (RegionPanel)FindRootRegionPanel();
		Size val = default;
		if (!((PresentationFrameworkCollection<UIElement>)(object)((Panel)regionPanel).Children).Contains(referenceElement))
		{
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)regionPanel).Children).Add(referenceElement);
			referenceElement.Measure(MathUtility.InfiniteSize);
			val = referenceElement.DesiredSize;
			((PresentationFrameworkCollection<UIElement>)(object)((Panel)regionPanel).Children).Remove(referenceElement);
		}
		else
		{
			referenceElement.Measure(MathUtility.InfiniteSize);
			val = referenceElement.DesiredSize;
		}
		return val;
	}

	internal RegionElement GenerateElement(UIElement element)
	{
		return RegionElement.FromUIElementSettings(element, ParentGeometry);
	}

	public override string ToString()
	{
		return "{0}: Child='{1}', ParentGeometry='{2}', Elements={3}".FormatWithCurrentCulture(GetType().Name, Child, ParentGeometry, Elements.Count);
	}

	private void InvalidateLayoutSettings(object sender, RegionLayoutInvalidatedEventArgs e)
	{
		IRegionLayoutSettingsProvider layoutSettings = sender.AssertType<IRegionLayoutSettingsProvider>(new string[0]);
		Owner.InvalidateElementLayoutSettings(this, layoutSettings, e);
	}

	private IRegionPanel FindRootRegionPanel()
	{
		IRegionPanel regionPanel = Owner.Target;
		while (regionPanel.Parent != null)
		{
			regionPanel = regionPanel.Parent;
		}
		return regionPanel;
	}

	internal RegionChildLayoutInfo(IRegionChild child)
	{
		child.GuardParam("child").NotNull();
		_privateBackingFieldForProperty_Child = child;
		_privateBackingFieldForProperty_Elements = new ObservableCollection<RegionElement>();
	}
}
