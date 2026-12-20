using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Controls.Internal;

namespace NationalInstruments.Controls.Primitives;

[TemplatePart(Name = "PART_ContentPresenter", Type = typeof(ContentPresenter))]
public class ComboBoxContentDisplay : Control
{
	public static readonly DependencyProperty SelectionContentProperty;

	public static readonly DependencyProperty ItemContentProperty;

	private ContentPresenter _privateBackingFieldForProperty_ContentPresenter;

	public object SelectionContent
	{
		get
		{
			return ((DependencyObject)this).GetValue(SelectionContentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SelectionContentProperty, value);
		}
	}

	public object ItemContent
	{
		get
		{
			return ((DependencyObject)this).GetValue(ItemContentProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ItemContentProperty, value);
		}
	}

	private ContentPresenter ContentPresenter => _privateBackingFieldForProperty_ContentPresenter;

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static ComboBoxContentDisplay()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		SelectionContentProperty = DependencyProperty.Register("SelectionContent", typeof(object), typeof(ComboBoxContentDisplay), new PropertyMetadata((object)null));
		ItemContentProperty = DependencyProperty.Register("ItemContent", typeof(object), typeof(ComboBoxContentDisplay), new PropertyMetadata((object)null));
	}

	public ComboBoxContentDisplay()
	{
		base.DefaultStyleKey = typeof(ComboBoxContentDisplay);
		((Control)this).IsTabStop = false;
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		ContentPresenter contentPresenter = ContentPresenter;
		DependencyObject templateChild = base.GetTemplateChild("PART_ContentPresenter");
		_privateBackingFieldForProperty_ContentPresenter = (ContentPresenter)(object)((templateChild is ContentPresenter) ? templateChild : null);
		InitializeContentPresenter(contentPresenter, ContentPresenter);
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM009:ConsiderUsingWeakEventRegistration", Justification = "Template parts are guaranteed to be local to the control.")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", Justification = "Partial method definitions are not required to use method parameters.")]
	private void InitializeContentPresenter(ContentPresenter oldContentPresenter, ContentPresenter newContentPresenter)
	{
		if (oldContentPresenter != null)
		{
			((DependencyObject)(object)oldContentPresenter).ClearBinding(ContentPresenter.ContentProperty);
		}
		if (newContentPresenter != null)
		{
			DependencyProperty property = (((DependencyObject)(object)this).GetAncestorsInclusive<DependencyObject>().TakeWhile((DependencyObject parent) => !(parent is ComboBox)).OfType<ComboBoxItem>()
				.Any() ? ItemContentProperty : SelectionContentProperty);
			Binding val = this.CreateBinding(property);
			((FrameworkElement)newContentPresenter).SetBinding(ContentPresenter.ContentProperty, val);
		}
	}
}
