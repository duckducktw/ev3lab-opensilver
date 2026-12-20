using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Markup;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

[ContentProperty("RegionChildren")]
public class RegionPanel : Panel, IRegionChild, IRegionPanel
{
	private readonly CollectionViewSynchronizer _generatedChildrenSynchronizer = new CollectionViewSynchronizer();

	private readonly CompositeCollection _generatedChildren = new CompositeCollection();

	private RegionPanel _parent;

	private bool _isMeasureValid;

	private readonly RegionLayoutDefinitionCollection _privateBackingFieldForProperty_LayoutDefinitions;

	private readonly RegionChildrenCollection _privateBackingFieldForProperty_RegionChildren;

	private readonly RegionPanelOperations _privateBackingFieldForProperty_Ops;

	public static readonly DependencyProperty LayoutProperty;

	public static readonly DependencyProperty DefaultSizeProperty;

	public static readonly DependencyProperty RegionProperty;

	public static readonly DependencyProperty RelativeWidthProperty;

	public static readonly DependencyProperty RelativeHeightProperty;

	public static readonly DependencyProperty RelativeHorizontalPositionProperty;

	public static readonly DependencyProperty RelativeVerticalPositionProperty;

	public static readonly DependencyProperty RelativeHorizontalAlignmentProperty;

	public static readonly DependencyProperty RelativeVerticalAlignmentProperty;

	public static readonly DependencyProperty RelativeOrientationProperty;

	public static readonly DependencyProperty PaddingProperty;

	public static readonly DependencyProperty OcclusionMarginProperty;

	public static readonly DependencyProperty LayoutOptionsProperty;

	public static readonly DependencyProperty ZIndexProperty;

	public Thickness Padding
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return GetPadding((UIElement)(object)this);
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			SetPadding((UIElement)(object)this, value);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Public Region attached property exposes functionality of ParentDefinition property.")]
	string IRegionChild.ParentDefinition => GetRegion((UIElement)(object)this);

	bool IRegionPanel.IsMeasureValid => _isMeasureValid;

	IRegionPanel IRegionPanel.Parent => _parent;

	RegionPanel IRegionPanel.Panel => this;

	IRegionLayoutSettingsProvider IRegionPanel.LayoutSettings => RegionLayoutSettingsProvider.GetProvider((UIElement)(object)this);

	IEnumerable<RegionChildLayoutInfo> IRegionPanel.ChildrenLayoutInfo => RegionChildren.LayoutInfo;

	IEnumerable<RegionLayoutDefinition> IRegionPanel.LayoutDefinitions => LayoutDefinitions;

	public RegionLayoutDefinitionCollection LayoutDefinitions => _privateBackingFieldForProperty_LayoutDefinitions;

	public RegionChildrenCollection RegionChildren => _privateBackingFieldForProperty_RegionChildren;

	internal RegionPanelOperations Ops => _privateBackingFieldForProperty_Ops;

	public RegionLayout Layout
	{
		get
		{
			return (RegionLayout)((DependencyObject)this).GetValue(LayoutProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(LayoutProperty, (object)value);
		}
	}

	public Size DefaultSize
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Size)((DependencyObject)this).GetValue(DefaultSizeProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(DefaultSizeProperty, (object)value);
		}
	}

	public override string ToString()
	{
		return "{0}: RegionChildren={1}".FormatWithCurrentCulture(((object)this).GetType().Name, RegionChildren.Count);
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		OnMeasure();
		Size result = Ops.Measure(availableSize);
		_isMeasureValid = true;
		return result;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return Ops.Arrange(finalSize);
	}

	public void InvalidateRootMeasure()
	{
		Ops.InvalidateMeasure();
	}

	protected virtual void OnMeasure()
	{
		_parent.IfNotNull((RegionPanel p) =>
		{
			((FrameworkElement)this).DataContext = ((FrameworkElement)p).DataContext;
		});
		object dataContext = ((FrameworkElement)this).DataContext;
		LayoutDefinitions.ForEach((RegionLayoutDefinition definition) =>
		{
			((FrameworkElement)definition).DataContext = dataContext;
		});
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Not intended for modification by types derived from RegionPanel.")]
	void IRegionChild.RegisterParent(RegionPanel parent)
	{
		parent.GuardParam("parent").NotNull();
		this.GuardValue("this").Satisfies(object.ReferenceEquals(_parent, null), "RegionPanel can only be registered to one parent at a time.", new object[0]);
		_parent = parent;
		SynchronizeElements(null);
		if (double.IsNaN(GetRelativeWidth((UIElement)(object)this)))
		{
			SetRelativeWidth((UIElement)(object)this, 1.0);
		}
		if (double.IsNaN(GetRelativeHeight((UIElement)(object)this)))
		{
			SetRelativeHeight((UIElement)(object)this, 1.0);
		}
		if (object.ReferenceEquals(GetRelativeOrientation((UIElement)(object)this), RelativeOrientation.None))
		{
			SetRelativeOrientation((UIElement)(object)this, RelativeOrientation.Perpendicular);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Not intended for modification by types derived from RegionPanel.")]
	void IRegionChild.UnregisterParent(RegionPanel parent)
	{
		parent.GuardParam("parent").NotNull();
		if (object.ReferenceEquals(_parent, parent))
		{
			_parent = null;
			((FrameworkElement)this).DataContext = null;
			SynchronizeChildren();
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Not intended for modification by types derived from RegionPanel.")]
	void IRegionChild.InitializeElements(RegionChildLayoutInfo info)
	{
		info.GuardParam("info").NotNull();
		OnMeasure();
		Ops.InitializeElements(info);
		SynchronizeElements(info.Elements);
	}

	private void InitializeInstance()
	{
		_generatedChildrenSynchronizer.SourceFactory = _generatedChildren;
		SynchronizeChildren();
	}

	private void OnLayoutChanged()
	{
		((UIElement)this).InvalidateMeasure();
	}

	private void OnDefaultSizeChanged()
	{
		((UIElement)this).InvalidateMeasure();
	}

	private void SynchronizeChildren()
	{
		if (!object.ReferenceEquals(_generatedChildrenSynchronizer.TargetCollection, ((Panel)this).Children))
		{
			_generatedChildrenSynchronizer.TargetCollection = null;
			_generatedChildrenSynchronizer.ItemConverter = GetElementFromRegionElement;
			_generatedChildrenSynchronizer.TargetCollection = (IList)((Panel)this).Children;
		}
	}

	private void SynchronizeElements(IList<RegionElement> elements)
	{
		if (!object.ReferenceEquals(_generatedChildrenSynchronizer.TargetCollection, elements))
		{
			_generatedChildrenSynchronizer.TargetCollection = null;
			_generatedChildrenSynchronizer.ItemConverter = null;
			_generatedChildrenSynchronizer.TargetCollection = (IList)elements;
		}
	}

	[Conditional("DEBUG")]
	internal static void VerifyChildren(UIElementCollection children, CompositeCollection generatedChildren)
	{
		IEnumerable<UIElement> enumerable = ((IEnumerable)children).Cast<UIElement>();
		IEnumerable<UIElement> enumerable2 = generatedChildren.Cast<CollectionContainer>().SelectMany((CollectionContainer c) => from RegionElement e in c.Collection
			select e.Element);
		enumerable.Except(enumerable2).ToArray();
		enumerable2.Except(enumerable).ToArray();
	}

	private static object GetElementFromRegionElement(object item)
	{
		RegionElement regionElement = item.AssertType<RegionElement>(new string[0]);
		return regionElement.Element;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "e", Justification = "TODO")]
	private static void AttachedLayoutPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e, RegionLayoutSettings property)
	{
		IRegionLayoutSettingsProvider regionLayoutSettingsProvider = (d as IRegionLayoutSettingsProvider) ?? RegionLayoutSettingsProvider.GetProvider(d.AssertType<UIElement>(new string[0]));
		RegionLayoutInvalidatedEventArgs args = RegionLayoutInvalidatedEventArgs.GetArgs(property);
		regionLayoutSettingsProvider.Invalidate(args);
	}

	private static void RegionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachedLayoutPropertyChanged(d, e, RegionLayoutSettings.Other);
	}

	private static void ZIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachedLayoutPropertyChanged(d, e, RegionLayoutSettings.Other);
	}

	private static void RelativeWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachedLayoutPropertyChanged(d, e, RegionLayoutSettings.RelativeWidth);
	}

	private static void RelativeHeightChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachedLayoutPropertyChanged(d, e, RegionLayoutSettings.RelativeHeight);
	}

	private static void RelativeHorizontalPositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachedLayoutPropertyChanged(d, e, RegionLayoutSettings.RelativeHorizontalPosition);
	}

	private static void RelativeVerticalPositionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachedLayoutPropertyChanged(d, e, RegionLayoutSettings.RelativeVerticalPosition);
	}

	private static void RelativeHorizontalAlignmentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachedLayoutPropertyChanged(d, e, RegionLayoutSettings.RelativeHorizontalAlignment);
	}

	private static void RelativeVerticalAlignmentChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachedLayoutPropertyChanged(d, e, RegionLayoutSettings.RelativeVerticalAlignment);
	}

	private static void RelativeOrientationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachedLayoutPropertyChanged(d, e, RegionLayoutSettings.RelativeOrientation);
	}

	private static void PaddingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachedLayoutPropertyChanged(d, e, RegionLayoutSettings.Padding);
	}

	private static void OcclusionMarginChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachedLayoutPropertyChanged(d, e, RegionLayoutSettings.OcclusionMargin);
	}

	private static void LayoutOptionsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		AttachedLayoutPropertyChanged(d, e, RegionLayoutSettings.LayoutOptions);
	}

	void IRegionPanel.AddDefinition(RegionLayoutDefinition definition)
	{
		Ops.AddDefinition(definition);
		((FrameworkElement)(object)this).AddLogicalChild(definition);
	}

	void IRegionPanel.RemoveDefinition(RegionLayoutDefinition definition)
	{
		((FrameworkElement)(object)this).RemoveLogicalChild(definition);
		Ops.RemoveDefinition(definition);
	}

	void IRegionPanel.AddChild(int index, RegionChildLayoutInfo info)
	{
		_generatedChildren.Insert(index, new CollectionContainer
		{
			Collection = info.Elements
		});
		Ops.AddChild(info);
		((FrameworkElement)(object)this).AddLogicalChild(info.Child);
	}

	void IRegionPanel.RemoveChild(int index, RegionChildLayoutInfo info)
	{
		_generatedChildren.RemoveAt(index);
		((FrameworkElement)(object)this).RemoveLogicalChild(info.Child);
		Ops.RemoveChild(info);
	}

	Size IRegionPanel.MeasureElement(UIElement element)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		element.Measure(MathUtility.InfiniteSize);
		return element.DesiredSize;
	}

	void IRegionPanel.ArrangeElement(UIElement element, RegionGeometry bounds)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Rect screenLayoutBounds = bounds.GetScreenLayoutBounds();
		element.RenderTransform = bounds.UpdateElementTransform(element.RenderTransform);
		element.Arrange(screenLayoutBounds);
	}

	void IRegionPanel.InvalidateMeasure()
	{
		_isMeasureValid = false;
		((UIElement)this).InvalidateMeasure();
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RegionPanel()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Expected Obj, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Expected Obj, but got Unknown
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected Obj, but got Unknown
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Expected Obj, but got Unknown
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ac: Expected Obj, but got Unknown
		//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01df: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_0215: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Expected Obj, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected Obj, but got Unknown
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0265: Expected Obj, but got Unknown
		//IL_0260: Unknown result type (might be due to invalid IL or missing references)
		//IL_026a: Expected Obj, but got Unknown
		//IL_0288: Unknown result type (might be due to invalid IL or missing references)
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Expected Obj, but got Unknown
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a8: Expected Obj, but got Unknown
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02dd: Expected Obj, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Expected Obj, but got Unknown
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0316: Expected Obj, but got Unknown
		//IL_0311: Unknown result type (might be due to invalid IL or missing references)
		//IL_031b: Expected Obj, but got Unknown
		//IL_0346: Unknown result type (might be due to invalid IL or missing references)
		//IL_0350: Expected Obj, but got Unknown
		//IL_034b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0355: Expected Obj, but got Unknown
		RegionProperty = DependencyProperty.RegisterAttached("Region", typeof(string), typeof(RegionPanel), new PropertyMetadata((object)null, (PropertyChangedCallback)RegionChanged));
		RelativeWidthProperty = DependencyProperty.RegisterAttached("RelativeWidth", typeof(double), typeof(RegionPanel), new PropertyMetadata((object)double.NaN, (PropertyChangedCallback)RelativeWidthChanged));
		RelativeHeightProperty = DependencyProperty.RegisterAttached("RelativeHeight", typeof(double), typeof(RegionPanel), new PropertyMetadata((object)double.NaN, (PropertyChangedCallback)RelativeHeightChanged));
		RelativeHorizontalPositionProperty = DependencyProperty.RegisterAttached("RelativeHorizontalPosition", typeof(double), typeof(RegionPanel), new PropertyMetadata((object)0.0, (PropertyChangedCallback)RelativeHorizontalPositionChanged));
		RelativeVerticalPositionProperty = DependencyProperty.RegisterAttached("RelativeVerticalPosition", typeof(double), typeof(RegionPanel), new PropertyMetadata((object)0.0, (PropertyChangedCallback)RelativeVerticalPositionChanged));
		RelativeHorizontalAlignmentProperty = DependencyProperty.RegisterAttached("RelativeHorizontalAlignment", typeof(RelativeAlignment), typeof(RegionPanel), new PropertyMetadata((object)RelativeAlignment.Near, (PropertyChangedCallback)RelativeHorizontalAlignmentChanged));
		RelativeVerticalAlignmentProperty = DependencyProperty.RegisterAttached("RelativeVerticalAlignment", typeof(RelativeAlignment), typeof(RegionPanel), new PropertyMetadata((object)RelativeAlignment.Near, (PropertyChangedCallback)RelativeVerticalAlignmentChanged));
		PaddingProperty = DependencyProperty.RegisterAttached("Padding", typeof(Thickness), typeof(RegionPanel), new PropertyMetadata((object)default(Thickness), (PropertyChangedCallback)PaddingChanged));
		OcclusionMarginProperty = DependencyProperty.RegisterAttached("OcclusionMargin", typeof(Thickness), typeof(RegionPanel), new PropertyMetadata((object)new Thickness(double.NaN), (PropertyChangedCallback)OcclusionMarginChanged));
		LayoutProperty = DependencyProperty.Register("Layout", typeof(RegionLayout), typeof(RegionPanel), new PropertyMetadata((object)null, (PropertyChangedCallback)LayoutChangedShim));
		DefaultSizeProperty = DependencyProperty.Register("DefaultSize", typeof(Size), typeof(RegionPanel), new PropertyMetadata((object)Size.Empty, (PropertyChangedCallback)DefaultSizeChangedShim));
		ZIndexProperty = DependencyProperty.RegisterAttached("ZIndex", typeof(int), typeof(RegionPanel), new PropertyMetadata((object)0, (PropertyChangedCallback)ZIndexChanged));
		RelativeOrientationProperty = DependencyProperty.RegisterAttached("RelativeOrientation", typeof(RelativeOrientation), typeof(RegionPanel), new PropertyMetadata((object)RelativeOrientation.Perpendicular, (PropertyChangedCallback)RelativeOrientationChangedShim));
		LayoutOptionsProperty = DependencyProperty.RegisterAttached("LayoutOptions", typeof(RegionLayoutOptions), typeof(RegionPanel), new PropertyMetadata((object)RegionLayoutOptions.None, (PropertyChangedCallback)LayoutOptionsChangedShim));
	}

	public RegionPanel()
	{
		_privateBackingFieldForProperty_LayoutDefinitions = new RegionLayoutDefinitionCollection(this);
		_privateBackingFieldForProperty_RegionChildren = new RegionChildrenCollection(this);
		_privateBackingFieldForProperty_Ops = new RegionPanelOperations(this);
		InitializeInstance();
	}

	private static void LayoutChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RegionPanel regionPanel = (RegionPanel)(object)d;
		object objA = ((DependencyObject)regionPanel).ReadLocalValue(LayoutProperty);
		if (object.ReferenceEquals(objA, DependencyProperty.UnsetValue))
		{
			e.NewValue.SafeFreeze();
		}
		e.OldValue.SafeSubpropertyChanged(regionPanel.LayoutSubpropertyChanged_SL, subscribe: false);
		e.NewValue.SafeSubpropertyChanged(regionPanel.LayoutSubpropertyChanged_SL, subscribe: true);
		regionPanel.OnLayoutChanged();
	}

	private void LayoutSubpropertyChanged_SL(object sender, EventArgs e)
	{
		OnLayoutChanged();
	}

	private static void DefaultSizeChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RegionPanel regionPanel = (RegionPanel)(object)d;
		regionPanel.OnDefaultSizeChanged();
	}

	public static string GetRegion(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (string)((DependencyObject)element).GetValue(RegionProperty);
	}

	public static void SetRegion(UIElement element, string value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RegionProperty, (object)value);
	}

	public static double GetRelativeWidth(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (double)((DependencyObject)element).GetValue(RelativeWidthProperty);
	}

	public static void SetRelativeWidth(UIElement element, double value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeWidthProperty, (object)value);
	}

	public static double GetRelativeHeight(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (double)((DependencyObject)element).GetValue(RelativeHeightProperty);
	}

	public static void SetRelativeHeight(UIElement element, double value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeHeightProperty, (object)value);
	}

	public static double GetRelativeHorizontalPosition(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (double)((DependencyObject)element).GetValue(RelativeHorizontalPositionProperty);
	}

	public static void SetRelativeHorizontalPosition(UIElement element, double value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeHorizontalPositionProperty, (object)value);
	}

	public static double GetRelativeVerticalPosition(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (double)((DependencyObject)element).GetValue(RelativeVerticalPositionProperty);
	}

	public static void SetRelativeVerticalPosition(UIElement element, double value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeVerticalPositionProperty, (object)value);
	}

	public static RelativeAlignment GetRelativeHorizontalAlignment(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (RelativeAlignment)((DependencyObject)element).GetValue(RelativeHorizontalAlignmentProperty);
	}

	public static void SetRelativeHorizontalAlignment(UIElement element, RelativeAlignment value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeHorizontalAlignmentProperty, (object)value);
	}

	public static RelativeAlignment GetRelativeVerticalAlignment(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (RelativeAlignment)((DependencyObject)element).GetValue(RelativeVerticalAlignmentProperty);
	}

	public static void SetRelativeVerticalAlignment(UIElement element, RelativeAlignment value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeVerticalAlignmentProperty, (object)value);
	}

	public static RelativeOrientation GetRelativeOrientation(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (RelativeOrientation)((DependencyObject)element).GetValue(RelativeOrientationProperty);
	}

	public static void SetRelativeOrientation(UIElement element, RelativeOrientation value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(RelativeOrientationProperty, (object)value);
	}

	public static Thickness GetPadding(UIElement element)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		element.GuardParam<UIElement>("element").NotNull();
		return (Thickness)((DependencyObject)element).GetValue(PaddingProperty);
	}

	public static void SetPadding(UIElement element, Thickness value)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(PaddingProperty, (object)value);
	}

	public static Thickness GetOcclusionMargin(UIElement element)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		element.GuardParam<UIElement>("element").NotNull();
		return (Thickness)((DependencyObject)element).GetValue(OcclusionMarginProperty);
	}

	public static void SetOcclusionMargin(UIElement element, Thickness value)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(OcclusionMarginProperty, (object)value);
	}

	public static RegionLayoutOptions GetLayoutOptions(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (RegionLayoutOptions)((DependencyObject)element).GetValue(LayoutOptionsProperty);
	}

	public static void SetLayoutOptions(UIElement element, RegionLayoutOptions value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(LayoutOptionsProperty, (object)value);
	}

	public static int GetZIndex(UIElement element)
	{
		element.GuardParam<UIElement>("element").NotNull();
		return (int)((DependencyObject)element).GetValue(ZIndexProperty);
	}

	public static void SetZIndex(UIElement element, int value)
	{
		element.GuardParam<UIElement>("element").NotNull();
		((DependencyObject)element).SetValue(ZIndexProperty, (object)value);
	}

	private static void RelativeOrientationChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		object newValue = e.NewValue;
		object obj = RelativeOrientation.CoerceDependencyProperty(d, newValue);
		if (!object.Equals(obj, newValue))
		{
			d.SetValue(RelativeOrientationProperty, obj);
		}
		else
		{
			RelativeOrientationChanged(d, e);
		}
	}

	private static void LayoutOptionsChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		object newValue = e.NewValue;
		if (!DependencyPropertyCallbacks.IsValidEnum<RegionLayoutOptions>(newValue))
		{
			d.SetValue(LayoutOptionsProperty, e.OldValue);
			newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'LayoutOptions'.", newValue);
		}
		LayoutOptionsChanged(d, e);
	}
}
