using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls;

[DefaultProperty("Opacity")]
public class Grouper : Panel
{
	private delegate void ListenerAction(string key);

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty LeftProperty = DependencyProperty.RegisterAttached("Left", typeof(double), typeof(Grouper), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnLeftChanged));

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty TopProperty = DependencyProperty.RegisterAttached("Top", typeof(double), typeof(Grouper), new PropertyMetadata((object)0.0));

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty RelativeWidthProperty = DependencyProperty.RegisterAttached("RelativeWidth", typeof(double), typeof(Grouper), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnRelativeWidthChanged));

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static readonly DependencyProperty RelativeHeightProperty = DependencyProperty.RegisterAttached("RelativeHeight", typeof(double), typeof(Grouper), new PropertyMetadata((object)0.0, (PropertyChangedCallback)OnRelativeHeightChanged));

	private FrameworkElement _foundShape;

	private FrameworkElement _foundControl;

	private FrameworkElement _foundElement;

	private int _lastChildrenCount;

	private List<string> _propertyFilterList = new List<string>
	{
		"BackgroundProperty", "DataContextProperty", "NameProperty", "WidthProperty", "HeightProperty", "RenderTransformProperty", "RenderTransformOriginProperty", "TemplateProperty", "MarginProperty", "HorizontalAlignmentProperty",
		"VerticalAlignmentProperty", "MaxWidthProperty", "MaxHeightProperty", "MinWidthProperty", "MinHeightProperty", "VisibilityProperty", "OpacityProperty", "IsHitTestVisibleProperty"
	};

	public static readonly DependencyProperty NoStretchProperty = DependencyProperty.Register("NoStretch", typeof(bool), typeof(Grouper), (PropertyMetadata)null);

	private Dictionary<string, DependencyPropertyListener> _listeners = new Dictionary<string, DependencyPropertyListener>();

	public static readonly DependencyProperty BackgroundProperty = DependencyProperty.Register("Background", typeof(Brush), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty BindableChildrenProperty = DependencyProperty.Register("BindableChildren", typeof(UIElementCollection), typeof(Grouper), new PropertyMetadata((PropertyChangedCallback)OnBindableChildrenChanged));

	public static readonly DependencyProperty FillProperty = DependencyProperty.Register("Fill", typeof(Brush), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty StrokeDashArrayProperty = DependencyProperty.Register("StrokeDashArray", typeof(DoubleCollection), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty StrokeProperty = DependencyProperty.Register("Stroke", typeof(Brush), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty StrokeThicknessProperty = DependencyProperty.Register("StrokeThickness", typeof(double), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty BorderBrushProperty = DependencyProperty.Register("BorderBrush", typeof(Brush), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty BorderThicknessProperty = DependencyProperty.Register("BorderThickness", typeof(Thickness), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty FontFamilyProperty = DependencyProperty.Register("FontFamily", typeof(FontFamily), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty FontSizeProperty = DependencyProperty.Register("FontSize", typeof(double), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty FontStretchProperty = DependencyProperty.Register("FontStretch", typeof(FontStretch), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty FontStyleProperty = DependencyProperty.Register("FontStyle", typeof(FontStyle), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty FontWeightProperty = DependencyProperty.Register("FontWeight", typeof(FontWeight), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty ForegroundProperty = DependencyProperty.Register("Foreground", typeof(Brush), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty HorizontalContentAlignmentProperty = DependencyProperty.Register("HorizontalContentAlignment", typeof(HorizontalAlignment), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty IsTabStopProperty = DependencyProperty.Register("IsTabStop", typeof(bool), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty PaddingProperty = DependencyProperty.Register("Padding", typeof(Thickness), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty TabIndexProperty = DependencyProperty.Register("TabIndex", typeof(int), typeof(Grouper), (PropertyMetadata)null);

	public static readonly DependencyProperty VerticalContentAlignmentProperty = DependencyProperty.Register("VerticalContentAlignment", typeof(VerticalAlignment), typeof(Grouper), (PropertyMetadata)null);

	public bool NoStretch
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(NoStretchProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(NoStretchProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush Background
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BackgroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BackgroundProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Needs to be read/write for the binding")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public UIElementCollection BindableChildren
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (UIElementCollection)((DependencyObject)this).GetValue(BindableChildrenProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BindableChildrenProperty, (object)value);
		}
	}

	[Category("Appearance")]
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

	[Category("Appearance")]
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

	[SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly", Justification = "Must match standard property")]
	[Category("Appearance")]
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

	[Category("Appearance")]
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

	[Category("Appearance")]
	public Brush BorderBrush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BorderBrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BorderBrushProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Thickness BorderThickness
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Thickness)((DependencyObject)this).GetValue(BorderThicknessProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(BorderThicknessProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public FontFamily FontFamily
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (FontFamily)((DependencyObject)this).GetValue(FontFamilyProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FontFamilyProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public double FontSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(FontSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(FontSizeProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public FontStretch FontStretch
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (FontStretch)((DependencyObject)this).GetValue(FontStretchProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(FontStretchProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public FontStyle FontStyle
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (FontStyle)((DependencyObject)this).GetValue(FontStyleProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(FontStyleProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public FontWeight FontWeight
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (FontWeight)((DependencyObject)this).GetValue(FontWeightProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(FontWeightProperty, (object)value);
		}
	}

	[Category("Appearance")]
	public Brush Foreground
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(ForegroundProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ForegroundProperty, (object)value);
		}
	}

	[Category("Layout")]
	public HorizontalAlignment HorizontalContentAlignment
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (HorizontalAlignment)((DependencyObject)this).GetValue(HorizontalContentAlignmentProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(HorizontalContentAlignmentProperty, (object)value);
		}
	}

	[Category("Behavior")]
	public bool IsTabStop
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(IsTabStopProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(IsTabStopProperty, (object)value);
		}
	}

	[Category("Layout")]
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

	[Category("Behavior")]
	public int TabIndex
	{
		get
		{
			return (int)((DependencyObject)this).GetValue(TabIndexProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(TabIndexProperty, (object)value);
		}
	}

	[Category("Layout")]
	public VerticalAlignment VerticalContentAlignment
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (VerticalAlignment)((DependencyObject)this).GetValue(VerticalContentAlignmentProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(VerticalContentAlignmentProperty, (object)value);
		}
	}

	public Grouper()
	{
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Expected Obj, but got Unknown
		((Panel)this).Background = (Brush)new SolidColorBrush(Colors.Transparent);
		Binding val = new Binding("Children");
		val.Mode = (BindingMode)1;
		((FrameworkElement)this).SetBinding(BindableChildrenProperty, val);
	}

	private static void UpdateGrouperLayout(object sender)
	{
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		if (val != null && val.Parent != null && val.Parent is Grouper)
		{
			((UIElement)(Grouper)(object)val.Parent).InvalidateMeasure();
		}
	}

	public static double GetLeft(DependencyObject obj)
	{
		return (double)obj.GetValue(LeftProperty);
	}

	public static void SetLeft(DependencyObject obj, double value)
	{
		obj.SetValue(LeftProperty, (object)value);
	}

	private static void OnLeftChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		UpdateGrouperLayout(sender);
	}

	public static double GetTop(DependencyObject obj)
	{
		return (double)obj.GetValue(TopProperty);
	}

	public static void SetTop(DependencyObject obj, double value)
	{
		obj.SetValue(TopProperty, (object)value);
	}

	private static void OnTopChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		UpdateGrouperLayout(sender);
	}

	public static double GetRelativeWidth(DependencyObject obj)
	{
		return (double)obj.GetValue(RelativeWidthProperty);
	}

	public static void SetRelativeWidth(DependencyObject obj, double value)
	{
		obj.SetValue(RelativeWidthProperty, (object)value);
	}

	private static void OnRelativeWidthChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		UpdateGrouperLayout(sender);
	}

	public static double GetRelativeHeight(DependencyObject obj)
	{
		return (double)obj.GetValue(RelativeHeightProperty);
	}

	public static void SetRelativeHeight(DependencyObject obj, double value)
	{
		obj.SetValue(RelativeHeightProperty, (object)value);
	}

	private static void OnRelativeHeightChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		UpdateGrouperLayout(sender);
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count == 0)
		{
			return new Size(0.0, 0.0);
		}
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count != _lastChildrenCount && (_foundElement == null || _foundShape == null || _foundControl == null))
		{
			RemovePropertyChanged();
			AttachToChildren();
			AddPropertyChanged();
			_lastChildrenCount = ((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count;
		}
		Size val = default;
		val.Width = Math.Min(((FrameworkElement)this).Width, availableSize.Width);
		val.Height = Math.Min(((FrameworkElement)this).Height, availableSize.Height);
		foreach (FrameworkElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			FrameworkElement val2 = item;
			Size val3 = default;
			val3.Width = val.Width * GetRelativeWidth((DependencyObject)(object)val2);
			val3.Height = val.Height * GetRelativeHeight((DependencyObject)(object)val2);
			if (double.IsNaN(val3.Width))
			{
				val3.Width = double.PositiveInfinity;
			}
			if (double.IsNaN(val3.Height))
			{
				val3.Height = double.PositiveInfinity;
			}
			((UIElement)val2).Measure(val3);
		}
		return new Size(double.IsNaN(((FrameworkElement)this).Width) ? ((FrameworkElement)this).MinWidth : ((FrameworkElement)this).Width, double.IsNaN(((FrameworkElement)this).Height) ? ((FrameworkElement)this).MinHeight : ((FrameworkElement)this).Height);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Expected Obj, but got Unknown
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			FrameworkElement val = (FrameworkElement)(object)((item is FrameworkElement) ? item : null);
			if (val != null)
			{
				double num = GetLeft((DependencyObject)(object)val) * finalSize.Width;
				double num2 = GetTop((DependencyObject)(object)val) * finalSize.Height;
				double num3 = GetRelativeWidth((DependencyObject)(object)val) * finalSize.Width;
				double num4 = GetRelativeHeight((DependencyObject)(object)val) * finalSize.Height;
				((UIElement)val).Arrange(new Rect(num, num2, num3, num4));
				Grid val2 = (Grid)(object)((val is Grid) ? val : null);
				if (val2 != null && double.IsNaN(val.Width) && double.IsNaN(val.Height) && ((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children).Count == 1)
				{
					val = (FrameworkElement)((PresentationFrameworkCollection<UIElement>)(object)((Panel)val2).Children)[0];
					val.Width = num3;
					val.Height = num4;
				}
				else
				{
					val.Width = num3;
					val.Height = num4;
				}
			}
		}
		return finalSize;
	}

	private static bool HasSetter(FieldInfo field)
	{
		int num = field.Name.LastIndexOf("Property", StringComparison.Ordinal);
		if (num == -1)
		{
			return false;
		}
		string text = field.Name.Substring(0, num);
		string name = "set_" + text;
		MethodInfo method = field.DeclaringType.GetMethod(name);
		return (object)method != null;
	}

	public void AttachToChildren()
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected Obj, but got Unknown
		BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
		FieldInfo[] fields = ((object)this).GetType().GetFields(bindingAttr);
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count == 0)
		{
			return;
		}
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			FrameworkElement val = (FrameworkElement)(object)((item is FrameworkElement) ? item : null);
			if (val != null)
			{
				if (_foundElement == null)
				{
					SetFromChildsBaseProperties(val, fields);
					_foundElement = val;
				}
				if (((object)val).GetType().IsSubclassOf(typeof(Shape)) && _foundShape == null)
				{
					SetFromChildsShapeProperties((Shape)val, fields);
					_foundShape = val;
				}
				if (((object)val).GetType().IsSubclassOf(typeof(Control)) && _foundControl == null)
				{
					SetFromChildsControlProperties((Control)val, fields);
					_foundControl = val;
				}
			}
		}
	}

	private void SetPropertiesFromChildsFields(FrameworkElement f, FieldInfo[] fields, FieldInfo[] grouperFields)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		foreach (FieldInfo field in fields)
		{
			if (_propertyFilterList.Contains(field.Name) || (object)field.FieldType != typeof(DependencyProperty))
			{
				continue;
			}
			FieldInfo fieldInfo = grouperFields.Where((FieldInfo d) => d.Name == field.Name).FirstOrDefault();
			if ((object)fieldInfo == null)
			{
				continue;
			}
			DependencyProperty val = (DependencyProperty)fieldInfo.GetValue(this);
			DependencyProperty val2 = (DependencyProperty)field.GetValue(f);
			if (HasSetter(field))
			{
				object value = ((DependencyObject)f).GetValue(val2);
				try
				{
					((DependencyObject)this).SetValue(val, value);
				}
				catch (ArgumentException)
				{
				}
			}
		}
	}

	private void SetFromChildsBaseProperties(FrameworkElement f, FieldInfo[] grouperFields)
	{
		BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
		FieldInfo[] fields = typeof(FrameworkElement).GetFields(bindingAttr);
		if (fields != null)
		{
			SetPropertiesFromChildsFields(f, fields, grouperFields);
		}
		if (f is Control)
		{
			object value = ((DependencyObject)f).GetValue(Control.BackgroundProperty);
			((DependencyObject)this).SetValue(BackgroundProperty, value);
		}
	}

	private void SetFromChildsShapeProperties(Shape sh, FieldInfo[] grouperFields)
	{
		BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
		FieldInfo[] fields = typeof(Shape).GetFields(bindingAttr);
		if (fields != null)
		{
			SetPropertiesFromChildsFields((FrameworkElement)(object)sh, fields, grouperFields);
		}
	}

	private void SetFromChildsControlProperties(Control control, FieldInfo[] grouperFields)
	{
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
		FieldInfo[] fields = typeof(Control).GetFields(bindingAttr);
		if (fields != null)
		{
			SetPropertiesFromChildsFields((FrameworkElement)(object)control, fields, grouperFields);
		}
	}

	private void HandlePropertyChangedHandler(FieldInfo[] fields, ListenerAction a)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		foreach (FieldInfo fieldInfo in fields)
		{
			if (!_propertyFilterList.Contains(fieldInfo.Name) && (object)fieldInfo.FieldType == typeof(DependencyProperty))
			{
				_ = (DependencyProperty)fieldInfo.GetValue(this);
				if (HasSetter(fieldInfo))
				{
					string key = fieldInfo.Name.Substring(0, fieldInfo.Name.Length - 8);
					a(key);
				}
			}
		}
	}

	private void PropertyChanged(object sender, DependencyPropertyListenerChangedEventArgs e)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Expected Obj, but got Unknown
		if (((PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children).Count == 0 || _propertyFilterList.Contains(e.PropertyName))
		{
			return;
		}
		foreach (UIElement item in (PresentationFrameworkCollection<UIElement>)(object)((Panel)this).Children)
		{
			FrameworkElement val = (FrameworkElement)(object)((item is FrameworkElement) ? item : null);
			if (val == null)
			{
				continue;
			}
			FieldInfo field = ((object)val).GetType().GetField(e.PropertyName + "Property", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			if ((object)field != null)
			{
				DependencyProperty val2 = (DependencyProperty)field.GetValue(val);
				try
				{
					((DependencyObject)val).SetValue(val2, e.NewValue);
				}
				catch (ArgumentException)
				{
				}
			}
		}
	}

	private void AddPropertyChanged()
	{
		BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
		FieldInfo[] fields = ((object)this).GetType().GetFields(bindingAttr);
		if (fields != null)
		{
			HandlePropertyChangedHandler(fields, (string key) =>
			{
				DependencyPropertyListener dependencyPropertyListener = new DependencyPropertyListener((DependencyObject)(object)this, key);
				dependencyPropertyListener.Changed += PropertyChanged;
				_listeners.Add(key, dependencyPropertyListener);
			});
		}
	}

	private void RemovePropertyChanged()
	{
		BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy;
		FieldInfo[] fields = ((object)this).GetType().GetFields(bindingAttr);
		if (fields == null)
		{
			return;
		}
		HandlePropertyChangedHandler(fields, (string key) =>
		{
			DependencyPropertyListener value = null;
			if (_listeners.TryGetValue(key, out value))
			{
				value.Changed -= PropertyChanged;
				_listeners.Remove(key);
			}
		});
	}

	private static void OnBindableChildrenChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		Grouper grouper = (Grouper)sender;
		_ = (UIElementCollection)args.NewValue;
		grouper.AttachToChildren();
	}

	static Grouper()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f7: Expected Obj, but got Unknown
		//IL_0164: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Expected Obj, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Expected Obj, but got Unknown
	}
}
