using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

public class PropertyContainer : Control
{
	public static readonly DependencyProperty PropertyValueProperty = DependencyProperty.Register("PropertyValue", typeof(PropertyValue), typeof(PropertyContainer), new PropertyMetadata((object)null, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is PropertyContainer propertyContainer)
		{
			propertyContainer.OnPropertyValueChanged();
		}
	})));

	public static readonly DependencyProperty InlineRowTemplateProperty = DependencyProperty.Register("InlineRowTemplate", typeof(ControlTemplate), typeof(PropertyContainer), (PropertyMetadata)null);

	public static readonly DependencyProperty ExtendedPinnedRowTemplateProperty = DependencyProperty.Register("ExtendedPinnedRowTemplate", typeof(ControlTemplate), typeof(PropertyContainer), (PropertyMetadata)null);

	public static readonly DependencyProperty ActiveEditModeProperty = DependencyProperty.Register("ActiveEditMode", typeof(PropertyContainerEditMode), typeof(PropertyContainer), new PropertyMetadata((object)PropertyContainerEditMode.Inline, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is PropertyContainer propertyContainer)
		{
			propertyContainer.OnActiveEditModeChanged();
		}
	})));

	private static readonly DependencyProperty _inlineRowEditorTemplateKey = DependencyProperty.Register("InlineRowEditorTemplate", typeof(DataTemplate), typeof(PropertyContainer), (PropertyMetadata)null);

	public static readonly DependencyProperty InlineRowEditorTemplateProperty = _inlineRowEditorTemplateKey;

	private static readonly DependencyProperty _extendedEditorTemplateKey = DependencyProperty.Register("ExtendedEditorTemplate", typeof(DataTemplate), typeof(PropertyContainer), (PropertyMetadata)null);

	public static readonly DependencyProperty ExtendedEditorTemplateProperty = _extendedEditorTemplateKey;

	public PropertyValue PropertyValue
	{
		get
		{
			return (PropertyValue)((DependencyObject)this).GetValue(PropertyValueProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PropertyValueProperty, (object)value);
		}
	}

	public DataTemplate InlineRowEditorTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(InlineRowEditorTemplateProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(_inlineRowEditorTemplateKey, (object)value);
		}
	}

	public DataTemplate ExtendedEditorTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (DataTemplate)((DependencyObject)this).GetValue(ExtendedEditorTemplateProperty);
		}
		private set
		{
			((DependencyObject)this).SetValue(_extendedEditorTemplateKey, (object)value);
		}
	}

	public ControlTemplate InlineRowTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ControlTemplate)((DependencyObject)this).GetValue(InlineRowTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(InlineRowTemplateProperty, (object)value);
		}
	}

	public ControlTemplate ExtendedPinnedRowTemplate
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (ControlTemplate)((DependencyObject)this).GetValue(ExtendedPinnedRowTemplateProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ExtendedPinnedRowTemplateProperty, (object)value);
		}
	}

	public PropertyContainerEditMode ActiveEditMode
	{
		get
		{
			return (PropertyContainerEditMode)((DependencyObject)this).GetValue(ActiveEditModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ActiveEditModeProperty, (object)value);
		}
	}

	public PropertyContainer()
	{
		SelectTemplate();
		((Control)this).IsTabStop = false;
	}

	private void OnPropertyValueChanged()
	{
		DataTemplate inlineRowEditorTemplate = null;
		DataTemplate extendedEditorTemplate = null;
		if (PropertyValue != null && PropertyValue.Parent.PropertyValueEditor != null)
		{
			PropertyValueEditor propertyValueEditor = PropertyValue.Parent.PropertyValueEditor;
			inlineRowEditorTemplate = propertyValueEditor.InlineEditorTemplate;
			if (propertyValueEditor is ExtendedPropertyValueEditor extendedPropertyValueEditor)
			{
				extendedEditorTemplate = extendedPropertyValueEditor.ExtendedEditorTemplate;
			}
		}
		InlineRowEditorTemplate = inlineRowEditorTemplate;
		ExtendedEditorTemplate = extendedEditorTemplate;
	}

	private void OnActiveEditModeChanged()
	{
		SelectTemplate();
	}

	private void SelectTemplate()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		Binding val = new Binding();
		val.Source = this;
		switch (ActiveEditMode)
		{
		case PropertyContainerEditMode.Inline:
			val.Path = new PropertyPath("InlineRowTemplate", new object[0]);
			break;
		case PropertyContainerEditMode.ExtendedPopup:
			throw new NotSupportedException();
		case PropertyContainerEditMode.ExtendedPinned:
			val.Path = new PropertyPath("ExtendedPinnedRowTemplate", new object[0]);
			break;
		case PropertyContainerEditMode.Dialog:
			throw new NotSupportedException();
		}
		((FrameworkElement)this).SetBinding(Control.TemplateProperty, val);
	}

	static PropertyContainer()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
	}
}
