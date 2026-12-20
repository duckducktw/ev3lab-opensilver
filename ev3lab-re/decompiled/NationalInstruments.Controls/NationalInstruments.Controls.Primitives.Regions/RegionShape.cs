using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Internal;
using NationalInstruments.Controls.Primitives.Regions.Internal;
using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Primitives.Regions;

public abstract class RegionShape : RegionChild, IRegionLayoutSettingsProvider
{
	private readonly List<RegionPanel> _parents = new List<RegionPanel>();

	private static readonly DependencyProperty[] _shapeProperties;

	private KeyValuePair<DependencyProperty, Binding>[] _shapeBindings;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private DependencyPropertyListener[] _listeners;

	public static readonly DependencyProperty FillProperty;

	public static readonly DependencyProperty StrokeProperty;

	public static readonly DependencyProperty StrokeDashArrayProperty;

	public static readonly DependencyProperty StrokeDashOffsetProperty;

	public static readonly DependencyProperty StrokeDashCapProperty;

	public static readonly DependencyProperty StrokeEndLineCapProperty;

	public static readonly DependencyProperty StrokeStartLineCapProperty;

	public static readonly DependencyProperty StrokeLineJoinProperty;

	public static readonly DependencyProperty StrokeMiterLimitProperty;

	public static readonly DependencyProperty StrokeThicknessProperty;

	public static readonly DependencyProperty CornerRoundingProperty;

	public static readonly DependencyProperty RegionProperty;

	public static readonly DependencyProperty PaddingProperty;

	private EventHandler<RegionLayoutInvalidatedEventArgs> _privateBackingFieldForEvent_Invalidated;

	private bool _privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL;

	private bool _privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL;

	protected sealed override string ParentDefinition => Region;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	double IRegionLayoutSettingsProvider.MinWidth => Combine(((FrameworkElement)this).MinWidth, CornerRounding);

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	double IRegionLayoutSettingsProvider.MinHeight => Combine(((FrameworkElement)this).MinHeight, CornerRounding);

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	double IRegionLayoutSettingsProvider.RelativeWidth => double.NaN;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	double IRegionLayoutSettingsProvider.RelativeHeight => double.NaN;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	double IRegionLayoutSettingsProvider.RelativeHorizontalPosition => 0.0;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	double IRegionLayoutSettingsProvider.RelativeVerticalPosition => 0.0;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	RelativeAlignment IRegionLayoutSettingsProvider.RelativeHorizontalAlignment => RelativeAlignment.Near;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	RelativeAlignment IRegionLayoutSettingsProvider.RelativeVerticalAlignment => RelativeAlignment.Near;

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	RelativeOrientation IRegionLayoutSettingsProvider.RelativeOrientation => RelativeOrientation.Perpendicular;

	Thickness IRegionLayoutSettingsProvider.Margin
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			return Combine(((FrameworkElement)this).Margin, StrokeThickness / 2.0);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	Thickness IRegionLayoutSettingsProvider.OcclusionMargin
	{
		get
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			return MathUtility.AutoThickness;
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Value is not customizable on derived types.")]
	RegionLayoutOptions IRegionLayoutSettingsProvider.LayoutOptions => RegionLayoutOptions.None;

	public Brush Fill
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(FillProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FillProperty, (object)value);
		}
	}

	public Brush Stroke
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(StrokeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Matches existing Stroke property pattern.")]
	public DoubleCollection StrokeDashArray
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DoubleCollection)((DependencyObject)this).GetValue(StrokeDashArrayProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeDashArrayProperty, (object)value);
		}
	}

	public double StrokeDashOffset
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeDashOffsetProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeDashOffsetProperty, (object)value);
		}
	}

	public PenLineCap StrokeDashCap
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineCap)((DependencyObject)this).GetValue(StrokeDashCapProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeDashCapProperty, (object)value);
		}
	}

	public PenLineCap StrokeEndLineCap
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineCap)((DependencyObject)this).GetValue(StrokeEndLineCapProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeEndLineCapProperty, (object)value);
		}
	}

	public PenLineCap StrokeStartLineCap
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineCap)((DependencyObject)this).GetValue(StrokeStartLineCapProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeStartLineCapProperty, (object)value);
		}
	}

	public PenLineJoin StrokeLineJoin
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (PenLineJoin)((DependencyObject)this).GetValue(StrokeLineJoinProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(StrokeLineJoinProperty, (object)value);
		}
	}

	public double StrokeMiterLimit
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeMiterLimitProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeMiterLimitProperty, (object)value);
		}
	}

	public double StrokeThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(StrokeThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(StrokeThicknessProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Matches existing usage pattern.")]
	public DoubleCollection CornerRounding
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DoubleCollection)((DependencyObject)this).GetValue(CornerRoundingProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CornerRoundingProperty, (object)value);
		}
	}

	public string Region
	{
		get
		{
			return (string)((DependencyObject)this).GetValue(RegionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(RegionProperty, (object)value);
		}
	}

	public Thickness Padding
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Thickness)((DependencyObject)this).GetValue(PaddingProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(PaddingProperty, (object)value);
		}
	}

	public event EventHandler<RegionLayoutInvalidatedEventArgs> Invalidated
	{
		add
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler<RegionLayoutInvalidatedEventArgs>)Delegate.Combine(_privateBackingFieldForEvent_Invalidated, value);
		}
		remove
		{
			_privateBackingFieldForEvent_Invalidated = (EventHandler<RegionLayoutInvalidatedEventArgs>)Delegate.Remove(_privateBackingFieldForEvent_Invalidated, value);
		}
	}

	protected RegionShape()
	{
		InitializeSLDependencyPropertyListeners();
	}

	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", Justification = "Initialization enforced by out parameter semantics is desired.")]
	protected abstract void GetPoints(out Point start, out Point[] points);

	protected virtual void InitializeShape(Path shape)
	{
		if (_shapeBindings == null)
		{
			_shapeBindings = new KeyValuePair<DependencyProperty, Binding>[_shapeProperties.Length];
			for (int i = 0; i < _shapeBindings.Length; i++)
			{
				DependencyProperty val = _shapeProperties[i];
				string name = val.GetName(typeof(Shape));
				Binding value = this.CreateBinding(name);
				ref KeyValuePair<DependencyProperty, Binding> reference = ref _shapeBindings[i];
				reference = new KeyValuePair<DependencyProperty, Binding>(val, value);
			}
		}
		KeyValuePair<DependencyProperty, Binding>[] shapeBindings = _shapeBindings;
		for (int j = 0; j < shapeBindings.Length; j++)
		{
			KeyValuePair<DependencyProperty, Binding> keyValuePair = shapeBindings[j];
			((FrameworkElement)shape).SetBinding(keyValuePair.Key, keyValuePair.Value);
		}
	}

	protected sealed override void InitializeElements(RegionChildLayoutInfo info)
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (_parents.Count > 0)
		{
			((FrameworkElement)this).DataContext = ((FrameworkElement)_parents[0]).DataContext;
		}
		RegionElement item = info.Elements.ElementAtOrDefault(0);
		Path val = item.GetValueOrDefault((RegionElement e) => e.Element).AssertTypeOrNull<Path>(new string[0]);
		RegionFrameworkGeometry regionFrameworkGeometry;
		if (val != null)
		{
			regionFrameworkGeometry = ((FrameworkElement)val).Tag.AssertType<RegionFrameworkGeometry>(new string[0]);
		}
		else
		{
			RegionFrameworkGeometry regionFrameworkGeometry2 = new RegionFrameworkGeometry(this);
			regionFrameworkGeometry2.StretchFactor = 0.5;
			regionFrameworkGeometry = regionFrameworkGeometry2;
			Path val2 = new Path();
			((Shape)val2).Stretch = (Stretch)1;
			val = val2;
			InitializeShape(val);
		}
		GetPoints(out var start, out var points);
		regionFrameworkGeometry.CornerRounding = CornerRounding;
		RegionFrameworkGeometry regionFrameworkGeometry3 = (RegionFrameworkGeometry)(((FrameworkElement)val).Tag = info.ParentGeometry.GetFrameworkGeometry(regionFrameworkGeometry, start, points));
		RegionElement newItem = new RegionElement((UIElement)(object)val, regionFrameworkGeometry3.Bounds, DelayInitializeRegionElement);
		info.Elements.UpdateItem(0, newItem);
	}

	protected override void RegisterParent(RegionPanel parent)
	{
		base.RegisterParent(parent);
		if (!_parents.Contains(parent))
		{
			_parents.Add(parent);
		}
	}

	protected override void UnregisterParent(RegionPanel parent)
	{
		base.UnregisterParent(parent);
		int num = _parents.IndexOf(parent);
		if (num >= 0)
		{
			_parents.RemoveAt(num);
			if (num == 0)
			{
				((FrameworkElement)this).DataContext = null;
			}
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1033:InterfaceMethodsShouldBeCallableByChildTypes", Justification = "Protected OnInvalidated method exposes functionality of Invalidate.")]
	void IRegionLayoutSettingsProvider.Invalidate(RegionLayoutInvalidatedEventArgs e)
	{
		OnInvalidated(e);
	}

	private static Thickness Combine(Thickness thickness, double offset)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		return new Thickness(thickness.Left - offset, thickness.Top - offset, thickness.Right - offset, thickness.Bottom - offset);
	}

	private static double Combine(double minimum, DoubleCollection cornerRounding)
	{
		if (cornerRounding != null)
		{
			double value = ((IEnumerable<double>)cornerRounding).Max((double radius) => radius * 2.0);
			value.UseIfLarger(ref minimum);
		}
		return minimum;
	}

	private static void DelayInitializeRegionElement(RegionElement regionElement)
	{
		Path val = regionElement.Element.AssertType<Path>(new string[0]);
		RegionFrameworkGeometry regionFrameworkGeometry = ((FrameworkElement)val).Tag.AssertType<RegionFrameworkGeometry>(new string[0]);
		regionFrameworkGeometry.UpdateGeometry();
		val.Data = regionFrameworkGeometry.Geometry;
	}

	internal static void LayoutSettingsChanged(DependencyObject d, RegionLayoutSettings settings)
	{
		RegionShape regionShape = d.AssertType<RegionShape>(new string[0]);
		RegionLayoutInvalidatedEventArgs args = RegionLayoutInvalidatedEventArgs.GetArgs(settings);
		regionShape.OnInvalidated(args);
	}

	private void InitializeSLDependencyPropertyListeners()
	{
		_listeners = RegionLayoutSettingsProvider.GetFrameworkElementLayoutPropertyListeners((FrameworkElement)(object)this, LayoutPropertyChanged);
	}

	private static void LayoutPropertyChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
	{
		RegionLayoutSettings settings = EnumUtility.Parse<RegionLayoutSettings>(e.PropertyName);
		LayoutSettingsChanged(e.Source, settings);
	}

	private static void StrokeThicknessChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LayoutSettingsChanged(d, RegionLayoutSettings.Margin);
	}

	private static void CornerRoundingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		LayoutSettingsChanged(d, RegionLayoutSettings.Other);
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static RegionShape()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Expected Obj, but got Unknown
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Expected Obj, but got Unknown
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Expected Obj, but got Unknown
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected Obj, but got Unknown
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c1: Expected Obj, but got Unknown
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected Obj, but got Unknown
		//IL_01f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fb: Expected Obj, but got Unknown
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0200: Expected Obj, but got Unknown
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0235: Expected Obj, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_023a: Expected Obj, but got Unknown
		//IL_0266: Unknown result type (might be due to invalid IL or missing references)
		//IL_0270: Expected Obj, but got Unknown
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected Obj, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b2: Expected Obj, but got Unknown
		_shapeProperties = new DependencyProperty[12]
		{
			UIElement.OpacityProperty,
			Shape.FillProperty,
			Shape.StrokeProperty,
			Shape.StrokeDashArrayProperty,
			Shape.StrokeDashOffsetProperty,
			Shape.StrokeDashCapProperty,
			Shape.StrokeEndLineCapProperty,
			Shape.StrokeStartLineCapProperty,
			Shape.StrokeLineJoinProperty,
			Shape.StrokeMiterLimitProperty,
			Shape.StrokeThicknessProperty,
			UIElement.VisibilityProperty
		};
		CornerRoundingProperty = DependencyProperty.Register("CornerRounding", typeof(DoubleCollection), typeof(RegionShape), new PropertyMetadata((object)null, (PropertyChangedCallback)CornerRoundingChanged));
		FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(RegionShape), new PropertyMetadata((object)null));
		StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(RegionShape), new PropertyMetadata((object)null));
		StrokeDashArrayProperty = DependencyProperty.Register("StrokeDashArray", typeof(DoubleCollection), typeof(RegionShape), new PropertyMetadata((object)null));
		StrokeDashOffsetProperty = DependencyProperty.Register("StrokeDashOffset", typeof(double), typeof(RegionShape), new PropertyMetadata((object)0.0));
		StrokeDashCapProperty = DependencyProperty.Register("StrokeDashCap", typeof(PenLineCap), typeof(RegionShape), new PropertyMetadata((object)(PenLineCap)0, (PropertyChangedCallback)StrokeDashCapChangedShim));
		StrokeEndLineCapProperty = DependencyProperty.Register("StrokeEndLineCap", typeof(PenLineCap), typeof(RegionShape), new PropertyMetadata((object)(PenLineCap)0, (PropertyChangedCallback)StrokeEndLineCapChangedShim));
		StrokeStartLineCapProperty = DependencyProperty.Register("StrokeStartLineCap", typeof(PenLineCap), typeof(RegionShape), new PropertyMetadata((object)(PenLineCap)0, (PropertyChangedCallback)StrokeStartLineCapChangedShim));
		StrokeLineJoinProperty = DependencyProperty.Register("StrokeLineJoin", typeof(PenLineJoin), typeof(RegionShape), new PropertyMetadata((object)(PenLineJoin)0, (PropertyChangedCallback)StrokeLineJoinChangedShim));
		StrokeMiterLimitProperty = DependencyProperty.Register("StrokeMiterLimit", typeof(double), typeof(RegionShape), new PropertyMetadata((object)10.0));
		StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(RegionShape), new PropertyMetadata((object)1.0, (PropertyChangedCallback)StrokeThicknessChanged));
		RegionProperty = RegionPanel.RegionProperty;
		PaddingProperty = RegionPanel.PaddingProperty;
	}

	private static void StrokeDashCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RegionShape regionShape = (RegionShape)(object)d;
		if (!regionShape._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				regionShape._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)regionShape).SetValue(StrokeDashCapProperty, e.OldValue);
				regionShape._privateBackingFieldForProperty_StrokeDashCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeDashCap'.", newValue);
			}
		}
	}

	private static void StrokeEndLineCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RegionShape regionShape = (RegionShape)(object)d;
		if (!regionShape._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				regionShape._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)regionShape).SetValue(StrokeEndLineCapProperty, e.OldValue);
				regionShape._privateBackingFieldForProperty_StrokeEndLineCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeEndLineCap'.", newValue);
			}
		}
	}

	private static void StrokeStartLineCapChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RegionShape regionShape = (RegionShape)(object)d;
		if (!regionShape._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineCap>(newValue))
			{
				regionShape._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)regionShape).SetValue(StrokeStartLineCapProperty, e.OldValue);
				regionShape._privateBackingFieldForProperty_StrokeStartLineCap_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeStartLineCap'.", newValue);
			}
		}
	}

	private static void StrokeLineJoinChangedShim(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		RegionShape regionShape = (RegionShape)(object)d;
		if (!regionShape._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL)
		{
			object newValue = e.NewValue;
			if (!DependencyPropertyCallbacks.IsValidEnum<PenLineJoin>(newValue))
			{
				regionShape._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = true;
				((DependencyObject)regionShape).SetValue(StrokeLineJoinProperty, e.OldValue);
				regionShape._privateBackingFieldForProperty_StrokeLineJoin_RevertingDependencyPropertyChange_SL = false;
				newValue.GuardParam("value").Satisfies(false, "'{0}' is not a valid value for property 'StrokeLineJoin'.", newValue);
			}
		}
	}

	protected virtual void OnInvalidated(RegionLayoutInvalidatedEventArgs e)
	{
		e.GuardParam("e").NotNull();
		EventHandler<RegionLayoutInvalidatedEventArgs> eventHandler = Interlocked.CompareExchange(ref _privateBackingFieldForEvent_Invalidated, null, null);
		if (!object.ReferenceEquals(eventHandler, null))
		{
			eventHandler(this, e);
		}
	}
}
