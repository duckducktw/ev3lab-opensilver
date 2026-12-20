using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Microsoft.Silverlight.Testing.Controls;

[StyleTypedProperty(Property = "ItemContainerStyle", StyleTargetType = typeof(ContentPresenter))]
public class HeaderedItemsControl : ItemsControl
{
	public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register("Header", typeof(object), typeof(HeaderedItemsControl), new PropertyMetadata((PropertyChangedCallback)OnHeaderPropertyChanged));

	public static readonly DependencyProperty HeaderTemplateProperty = DependencyProperty.Register("HeaderTemplate", typeof(DataTemplate), typeof(HeaderedItemsControl), new PropertyMetadata((PropertyChangedCallback)OnHeaderTemplatePropertyChanged));

	public static readonly DependencyProperty ItemContainerStyleProperty = DependencyProperty.Register("ItemContainerStyle", typeof(Style), typeof(HeaderedItemsControl), new PropertyMetadata((object)null, (PropertyChangedCallback)OnItemContainerStylePropertyChanged));

	internal bool HeaderIsItem { get; set; }

	public object Header
	{
		get
		{
			return ((DependencyObject)this).GetValue(HeaderProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderProperty, value);
		}
	}

	public DataTemplate HeaderTemplate
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(HeaderTemplateProperty);
			return (DataTemplate)((value is DataTemplate) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(HeaderTemplateProperty, (object)value);
		}
	}

	public Style ItemContainerStyle
	{
		get
		{
			object value = ((DependencyObject)this).GetValue(ItemContainerStyleProperty);
			return (Style)((value is Style) ? value : null);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemContainerStyleProperty, (object)value);
		}
	}

	internal ItemsControlHelper ItemsControlHelper { get; private set; }

	private static void OnHeaderPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		HeaderedItemsControl headeredItemsControl = d as HeaderedItemsControl;
		headeredItemsControl.OnHeaderChanged(e.OldValue, e.NewValue);
	}

	private static void OnHeaderTemplatePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		HeaderedItemsControl headeredItemsControl = d as HeaderedItemsControl;
		object oldValue = e.OldValue;
		DataTemplate oldHeaderTemplate = (DataTemplate)((oldValue is DataTemplate) ? oldValue : null);
		object newValue = e.NewValue;
		DataTemplate newHeaderTemplate = (DataTemplate)((newValue is DataTemplate) ? newValue : null);
		headeredItemsControl.OnHeaderTemplateChanged(oldHeaderTemplate, newHeaderTemplate);
	}

	private static void OnItemContainerStylePropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		HeaderedItemsControl headeredItemsControl = d as HeaderedItemsControl;
		object newValue = e.NewValue;
		Style itemContainerStyle = (Style)((newValue is Style) ? newValue : null);
		headeredItemsControl.ItemsControlHelper.UpdateItemContainerStyle(itemContainerStyle);
	}

	public HeaderedItemsControl()
	{
		base.DefaultStyleKey = typeof(HeaderedItemsControl);
		ItemsControlHelper = new ItemsControlHelper((ItemsControl)(object)this);
	}

	protected virtual void OnHeaderChanged(object oldHeader, object newHeader)
	{
	}

	protected virtual void OnHeaderTemplateChanged(DataTemplate oldHeaderTemplate, DataTemplate newHeaderTemplate)
	{
	}

	public override void OnApplyTemplate()
	{
		ItemsControlHelper.OnApplyTemplate();
		base.OnApplyTemplate();
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		ItemsControlHelper.PrepareContainerForItemOverride(element, ItemContainerStyle);
		PreparePrepareHeaderedItemsControlContainerForItemOverride(element, item, (ItemsControl)(object)this, ItemContainerStyle);
		base.PrepareContainerForItemOverride(element, item);
	}

	internal static void PreparePrepareHeaderedItemsControlContainerForItemOverride(DependencyObject element, object item, ItemsControl parent, Style parentItemContainerStyle)
	{
		if (element is HeaderedItemsControl control)
		{
			PrepareHeaderedItemsControlContainer(control, item, parent, parentItemContainerStyle);
		}
	}

	private static void PrepareHeaderedItemsControlContainer(HeaderedItemsControl control, object item, ItemsControl parentItemsControl, Style parentItemContainerStyle)
	{
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		if (control == item)
		{
			return;
		}
		DataTemplate itemTemplate = parentItemsControl.ItemTemplate;
		if (itemTemplate != null)
		{
			((DependencyObject)control).SetValue(ItemsControl.ItemTemplateProperty, (object)itemTemplate);
		}
		if (parentItemContainerStyle != null && HasDefaultValue((Control)(object)control, ItemContainerStyleProperty))
		{
			((DependencyObject)control).SetValue(ItemContainerStyleProperty, (object)parentItemContainerStyle);
		}
		if (control.HeaderIsItem || HasDefaultValue((Control)(object)control, HeaderProperty))
		{
			control.Header = item;
			control.HeaderIsItem = true;
		}
		if (itemTemplate != null)
		{
			((DependencyObject)control).SetValue(HeaderTemplateProperty, (object)itemTemplate);
		}
		if (parentItemContainerStyle != null && ((FrameworkElement)control).Style == null)
		{
			((DependencyObject)control).SetValue(FrameworkElement.StyleProperty, (object)parentItemContainerStyle);
		}
		if (!(itemTemplate is HierarchicalDataTemplate hierarchicalDataTemplate))
		{
			return;
		}
		if (hierarchicalDataTemplate.ItemsSource != null && HasDefaultValue((Control)(object)control, ItemsControl.ItemsSourceProperty))
		{
			DependencyProperty itemsSourceProperty = ItemsControl.ItemsSourceProperty;
			Binding val = new Binding();
			val.Converter = hierarchicalDataTemplate.ItemsSource.Converter;
			val.ConverterCulture = hierarchicalDataTemplate.ItemsSource.ConverterCulture;
			val.ConverterParameter = hierarchicalDataTemplate.ItemsSource.ConverterParameter;
			val.Mode = hierarchicalDataTemplate.ItemsSource.Mode;
			val.NotifyOnValidationError = hierarchicalDataTemplate.ItemsSource.NotifyOnValidationError;
			val.Path = hierarchicalDataTemplate.ItemsSource.Path;
			val.Source = control.Header;
			val.ValidatesOnExceptions = hierarchicalDataTemplate.ItemsSource.ValidatesOnExceptions;
			((FrameworkElement)control).SetBinding(itemsSourceProperty, val);
		}
		if (hierarchicalDataTemplate.IsItemTemplateSet && ((ItemsControl)control).ItemTemplate == itemTemplate)
		{
			((DependencyObject)control).ClearValue(ItemsControl.ItemTemplateProperty);
			if (hierarchicalDataTemplate.ItemTemplate != null)
			{
				((ItemsControl)control).ItemTemplate = hierarchicalDataTemplate.ItemTemplate;
			}
		}
		if (hierarchicalDataTemplate.IsItemContainerStyleSet && control.ItemContainerStyle == parentItemContainerStyle)
		{
			((DependencyObject)control).ClearValue(ItemContainerStyleProperty);
			if (hierarchicalDataTemplate.ItemContainerStyle != null)
			{
				control.ItemContainerStyle = hierarchicalDataTemplate.ItemContainerStyle;
			}
		}
	}

	private static bool HasDefaultValue(Control control, DependencyProperty property)
	{
		return ((DependencyObject)control).ReadLocalValue(property) == DependencyProperty.UnsetValue;
	}

	static HeaderedItemsControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Expected Obj, but got Unknown
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Expected Obj, but got Unknown
	}
}
