using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class DataItemBindingEditorUI : UserControl
{

	public DataItemEditor Editor
	{
		get
		{
			if (((FrameworkElement)this).DataContext != null)
			{
				return ((FrameworkElement)this).DataContext as DataItemEditor;
			}
			return null;
		}
		set
		{
			((FrameworkElement)this).DataContext = value;
		}
	}

	public event EventHandler PropertySelected;

	public DataItemBindingEditorUI()
	{
		InitializeComponent();
	}

	private void OnControlChanged(object sender, SelectionChangedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		DataItemDPBinding binding = ((FrameworkElement)sender).DataContext as DataItemDPBinding;
		if (e.AddedItems.Count > 0)
		{
			ProcessControlChanged(binding, e.AddedItems[0] as string);
		}
	}

	internal void ProcessControlChanged(DataItemDPBinding binding, string controlName)
	{
		XamlElement xamlElement = DataItemEditor.FindControl(Editor.DataItem.VirtualInstrument, controlName);
		if (xamlElement != null)
		{
			bool flag = false;
			if ((binding == null) ? Editor.AddBinding(xamlElement) : Editor.ChangeControl(binding, xamlElement))
			{
				((Control)this).Focus();
			}
		}
	}

	private void OnPropertyChanged(object sender, SelectionChangedEventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		DataItemDPBinding dataItemDPBinding = ((FrameworkElement)val).DataContext as DataItemDPBinding;
		if (e.AddedItems.Count > 0 && dataItemDPBinding != null && e.AddedItems[0] is PropertyEntry propertyEntry)
		{
			ProcessPropertyChanged(val, dataItemDPBinding, propertyEntry.PropertyName);
		}
	}

	internal void ProcessPropertyChanged(ComboBox combo, DataItemDPBinding binding, string propertyName)
	{
		if (Editor.ChangeProperty(binding, propertyName))
		{
			PropertyIdentifier prop = binding.Control.PropertyIdentifierFromString(propertyName);
			((FrameworkElement)combo).DataContext = Editor.DataItem.DPBindings().First((DataItemDPBinding b) => b.PropertyIdentifier.Equals(prop));
			((Control)this).Focus();
			if (PropertySelected != null)
			{
				PropertySelected(this, EventArgs.Empty);
			}
		}
	}

	private void OnDeleteClick(object sender, RoutedEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		DataItemDPBinding bindingToRemove = (DataItemDPBinding)((FrameworkElement)sender).DataContext;
		Editor.RemoveBinding(bindingToRemove);
	}

	internal void HandleControlOpened(object sender, EventArgs e)
	{
		ComboBox val = (ComboBox)((sender is ComboBox) ? sender : null);
		DataItemDPBinding dataItemDPBinding = ((FrameworkElement)val).DataContext as DataItemDPBinding;
		((ItemsControl)val).ItemsSource = Editor.GetIndentedControls();
		if (dataItemDPBinding != null)
		{
			((Selector)val).SelectedItem = dataItemDPBinding.Control.IndentedControlName();
		}
	}

	internal void HandleControlClosed(object sender, EventArgs e)
	{
		SetControlBinding((ComboBox)((sender is ComboBox) ? sender : null));
	}

	internal void HandleControlLoaded(object sender, RoutedEventArgs e)
	{
		SetControlBinding((ComboBox)((sender is ComboBox) ? sender : null));
	}

	private void SetControlBinding(ComboBox control)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		Binding val = new Binding("Control.Name");
		val.Mode = (BindingMode)1;
		val.Converter = (IValueConverter)(object)new PropertyToEnumerationConverter();
		((FrameworkElement)control).SetBinding(ItemsControl.ItemsSourceProperty, val);
		val = new Binding("Control.Name");
		val.Mode = (BindingMode)1;
		((FrameworkElement)control).SetBinding(Selector.SelectedItemProperty, val);
	}

	internal void HandlePropertyOpened(object sender, EventArgs e)
	{
		UpdatePropertyControl((ComboBox)((sender is ComboBox) ? sender : null));
	}

	internal void HandlePropertyClosed(object sender, EventArgs e)
	{
		UpdatePropertyControl((ComboBox)((sender is ComboBox) ? sender : null));
	}

	internal void HandlePropertyLoaded(object sender, RoutedEventArgs e)
	{
		UpdatePropertyControl((ComboBox)((sender is ComboBox) ? sender : null));
	}

	private void UpdatePropertyControl(ComboBox combo)
	{
		DataItemDPBinding binding = ((FrameworkElement)combo).DataContext as DataItemDPBinding;
		if (binding != null)
		{
			IOrderedEnumerable<PropertyEntry> source = (IOrderedEnumerable<PropertyEntry>)(((ItemsControl)combo).ItemsSource = from p in Editor.GetAvailablePropertiesForBinding(binding)
				orderby FrontPanelExtensions.MakeUserVisiblePropertyName(p.PropertyName)
				select p);
			((Selector)combo).SelectedItem = source.FirstOrDefault((PropertyEntry p) => p.PropertyName == binding.PropertyIdentifier.ToString());
		}
	}

}
