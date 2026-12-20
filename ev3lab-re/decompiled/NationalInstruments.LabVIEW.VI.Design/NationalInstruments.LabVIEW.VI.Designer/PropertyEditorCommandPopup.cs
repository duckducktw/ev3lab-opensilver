using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Core.Restricted;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

public partial class PropertyEditorCommandPopup : UserControl
{
	private PropertyEditorCommandPopupView _view;

	public static readonly DependencyProperty PropertyValueProperty = DependencyProperty.Register("PropertyValue", typeof(PropertyValue), typeof(PropertyEditorCommandPopup), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is PropertyEditorCommandPopup { _view: var view })
		{
			view.PropertyEntry = ((e.NewValue != null) ? ((PropertyValue)e.NewValue).Parent : null);
		}
	})));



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

	private IEnumerable<IPropertyEdit> SelectedObjects
	{
		get
		{
			PropertyEditor propertyEditor = VisualTreeWalker.FindAncestorOfType<PropertyEditor>((DependencyObject)(object)this);
			if (propertyEditor != null)
			{
				return propertyEditor.InspectedObjects;
			}
			return Enumerable.Empty<IPropertyEdit>();
		}
	}

	public PropertyEditorCommandPopup()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		_view = new PropertyEditorCommandPopupView();
		InitializeComponent();
		((FrameworkElement)_layoutRoot).DataContext = _view;
		((FrameworkElement)this).Loaded += OnLoaded;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		_view.Sources = SelectedObjects;
	}

	private void BuildPopup(ItemsControl menu)
	{
		PropertyCommandTarget target = new PropertyCommandTarget(SelectedObjects, PropertyValue);
		IEnumerable<IPropertyCommandView> enumerable = _view.Commands.Where((IPropertyCommandView command) => command.AppliesToProperty(target));
		((PresentationFrameworkCollection<object>)(object)menu.Items).Clear();
		foreach (IPropertyCommandView item in enumerable)
		{
			item.SetTarget(target);
			AddMenuItem(menu, item);
		}
	}

	private void AddMenuItem(ItemsControl menu, IPropertyCommandView view)
	{
		((PresentationFrameworkCollection<object>)(object)menu.Items).Add((object)view);
	}

	private void ComboBox_DropDownOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		BuildPopup((ItemsControl)(object)val);
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)val).Items).Count == 0)
		{
			val.IsDropDownOpen = false;
		}
	}

	private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.AddedItems.Count != 0)
		{
			IPropertyCommandView propertyCommandView = e.AddedItems[0] as IPropertyCommandView;
			propertyCommandView.Command.Execute(null);
		}
	}

	[DebuggerNonUserCode]
	static PropertyEditorCommandPopup()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
