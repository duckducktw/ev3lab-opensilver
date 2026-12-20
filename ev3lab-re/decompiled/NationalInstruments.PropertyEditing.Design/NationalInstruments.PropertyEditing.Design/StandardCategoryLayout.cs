using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

public class StandardCategoryLayout : ItemsControl
{
	public static readonly DependencyProperty PropertyEditorProperty = DependencyProperty.Register("PropertyEditor", typeof(PropertyEditor), typeof(StandardCategoryLayout), (PropertyMetadata)null);

	public PropertyEditor PropertyEditor
	{
		get
		{
			return (PropertyEditor)((DependencyObject)this).GetValue(PropertyEditorProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PropertyEditorProperty, (object)value);
		}
	}

	public StandardCategoryLayout()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).Loaded += OnLoaded;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		PropertyEditor = VisualTreeWalker.FindAncestorOfType<PropertyEditor>((DependencyObject)(object)this);
	}

	protected override DependencyObject GetContainerForItemOverride()
	{
		return (DependencyObject)(object)new PropertyContainer();
	}

	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		base.PrepareContainerForItemOverride(element, item);
		PropertyValue propertyValue = item as PropertyValue;
		PropertyContainer propertyContainer = element as PropertyContainer;
		if (item != null && propertyContainer != null)
		{
			InitPropertyContainerStyle(propertyContainer, propertyValue.Parent);
			AttachContainerToValue(propertyContainer, propertyValue);
		}
	}

	private void InitPropertyContainerStyle(PropertyContainer container, PropertyEntry entry)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		Binding val = new Binding("PropertyEditor.PropertyContainerStyle");
		val.Source = this;
		((FrameworkElement)container).SetBinding(FrameworkElement.StyleProperty, val);
		if (entry.PropertyValueEditor is ExtendedPropertyValueEditor { ExtendedEditorTemplate: not null })
		{
			container.ActiveEditMode = PropertyContainerEditMode.ExtendedPinned;
		}
		else
		{
			container.ActiveEditMode = PropertyContainerEditMode.Inline;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void AttachContainerToValue(PropertyContainer container, PropertyValue value)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		((FrameworkElement)container).DataContext = value;
		((FrameworkElement)container).SetBinding(PropertyContainer.PropertyValueProperty, new Binding());
		Binding val = new Binding("Parent.MatchesFilter");
		val.Converter = (IValueConverter)(object)new BooleanToVisibilityConverter();
		((FrameworkElement)container).SetBinding(UIElement.VisibilityProperty, val);
	}
}
