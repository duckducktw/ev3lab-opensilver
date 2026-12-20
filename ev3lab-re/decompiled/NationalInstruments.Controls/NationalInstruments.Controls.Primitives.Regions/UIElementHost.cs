using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Markup;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

[ContentProperty("Child")]
public sealed class UIElementHost : RegionChild
{
	private RegionPanel _parent;

	public static readonly DependencyProperty ChildProperty;

	private static readonly DependencyProperty HostProperty;

	public static readonly DependencyProperty ForceInvalidateProperty;

	protected override string ParentDefinition => Child.GetValueOrDefault((UIElement c) => RegionPanel.GetRegion(c));

	public UIElement Child
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (UIElement)((DependencyObject)this).GetValue(ChildProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ChildProperty, (object)value);
		}
	}

	public UIElementHost()
	{
	}

	public UIElementHost(UIElement child)
	{
		Child = child;
	}

	public override string ToString()
	{
		return "{0}: Child='{1}'".FormatWithCurrentCulture(((object)this).GetType().Name, Child);
	}

	protected override void RegisterParent(RegionPanel parent)
	{
		this.GuardValue("this").Satisfies(object.ReferenceEquals(_parent, null), "UIElementChild can only be registered to one RegionPanel at a time. Consider using ContentChild.Template to host a UIElement in multiple places.", new object[0]);
		_parent = parent;
	}

	protected override void UnregisterParent(RegionPanel parent)
	{
		if (object.ReferenceEquals(_parent, parent))
		{
			_parent = null;
		}
	}

	protected override void InitializeElements(RegionChildLayoutInfo info)
	{
		if (Child != null && GetForceInvalidate(Child))
		{
			Child.InvalidateMeasure();
		}
		RegionElement newItem = CreateRegionElement(Child, info.ParentGeometry);
		info.Elements.UpdateItem(0, newItem);
	}

	internal static UIElementHost TryHostValue(object value)
	{
		UIElement item = (UIElement)((value is UIElement) ? value : null);
		return item.GetValueOrDefault((UIElement c) => new UIElementHost(c));
	}

	private void OnChildChanged(UIElement oldChild, UIElement newChild)
	{
		UIElement item = newChild.AssertTypeOrNull<UIElement>(new string[0]);
		UIElementHost valueOrDefault = item.GetValueOrDefault((UIElement c) => GetHost(c));
		bool condition = object.ReferenceEquals(valueOrDefault, null) || object.ReferenceEquals(valueOrDefault, this);
		newChild.GuardParam<UIElement>("value").Satisfies(condition, "UIElement cannot be the child of multiple host objects.", new object[0]);
		oldChild.IfNotNull((UIElement c) =>
		{
			SetHost(c, null);
		});
		newChild.IfNotNull((UIElement c) =>
		{
			SetHost(c, this);
		});
	}

	private static RegionElement CreateRegionElement(UIElement child, RegionGeometry geometry)
	{
		IRegionLayoutSettingsProvider provider = RegionLayoutSettingsProvider.GetProvider(child);
		return (provider == null) ? null : new RegionElement(child, geometry.GetChildGeometry(provider));
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static UIElementHost()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Expected Obj, but got Unknown
		HostProperty = DependencyProperty.RegisterAttached("Host", typeof(UIElementHost), typeof(UIElementHost), new PropertyMetadata((object)null));
		ForceInvalidateProperty = DependencyProperty.RegisterAttached("ForceInvalidate", typeof(bool), typeof(UIElementHost), new PropertyMetadata((object)false));
		ChildProperty = DependencyProperty.Register("Child", typeof(UIElement), typeof(UIElementHost), new PropertyMetadata((object)null, (PropertyChangedCallback)ChildChangedShim));
	}

	private static void ChildChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0025: Expected Obj, but got Unknown
		UIElementHost uIElementHost = (UIElementHost)(object)d;
		uIElementHost.OnChildChanged((UIElement)e.OldValue, (UIElement)e.NewValue);
	}

	private static UIElementHost GetHost(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (UIElementHost)((DependencyObject)element).GetValue(HostProperty);
	}

	private static void SetHost(UIElement element, UIElementHost value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(HostProperty, (object)value);
	}

	public static bool GetForceInvalidate(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (bool)((DependencyObject)element).GetValue(ForceInvalidateProperty);
	}

	public static void SetForceInvalidate(UIElement element, bool value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(ForceInvalidateProperty, (object)value);
	}
}
