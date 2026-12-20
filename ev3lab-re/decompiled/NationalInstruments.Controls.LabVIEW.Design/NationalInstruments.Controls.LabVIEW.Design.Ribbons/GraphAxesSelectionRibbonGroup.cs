using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class GraphAxesSelectionRibbonGroup : RibbonGroup, IWeakEventListener
{
	public static readonly DependencyProperty GraphAxesViewModelProperty = DependencyProperty.Register("GraphAxesViewModel", typeof(GraphAxesViewModel), typeof(GraphAxesSelectionRibbonGroup), new PropertyMetadata((PropertyChangedCallback)OnGraphAxesVMChanged));




	public GraphAxesViewModel GraphAxesViewModel
	{
		get
		{
			return (GraphAxesViewModel)((DependencyObject)this).GetValue(GraphAxesViewModelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GraphAxesViewModelProperty, (object)value);
		}
	}

	public GraphAxesSelectionRibbonGroup(GraphAxesViewModel graphAxesVM)
	{
		InitializeComponent();
		((ComboBox)_AxesList).DropDownOpened += _AxesList_DropDownOpened;
		GraphAxesViewModel = graphAxesVM;
	}

	private void SetupBindings()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		((DependencyObject)_AxesList).ClearValue(Selector.SelectedItemProperty);
		((DependencyObject)_AxesList).ClearValue(ItemsControl.ItemsSourceProperty);
		Binding val = new Binding();
		val.Source = ((FrameworkElement)this).DataContext;
		val.Path = new PropertyPath("Collection", new object[0]);
		((FrameworkElement)_AxesList).SetBinding(ItemsControl.ItemsSourceProperty, val);
		Binding val2 = new Binding();
		val2.Source = ((FrameworkElement)this).DataContext;
		val2.Path = new PropertyPath("SelectedItem", new object[0]);
		val2.Mode = (BindingMode)3;
		((FrameworkElement)_AxesList).SetBinding(Selector.SelectedItemProperty, val2);
	}

	private void _AxesList_DropDownOpened(object sender, EventArgs e)
	{
		((Control)_AxesList).Focus();
	}

	private static void OnGraphAxesVMChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is GraphAxesSelectionRibbonGroup graphAxesSelectionRibbonGroup)
		{
			((FrameworkElement)graphAxesSelectionRibbonGroup).DataContext = e.NewValue;
			graphAxesSelectionRibbonGroup.SetupBindings();
			if (e.OldValue is GraphPlotsViewModel sender2)
			{
				PropertyChangedEventManager.RemoveListener(sender2, graphAxesSelectionRibbonGroup, "Collection");
				PropertyChangedEventManager.RemoveListener(sender2, graphAxesSelectionRibbonGroup, "SelectedItem");
			}
			PropertyChangedEventManager.AddListener(graphAxesSelectionRibbonGroup.GraphAxesViewModel, graphAxesSelectionRibbonGroup, "Collection");
			PropertyChangedEventManager.AddListener(graphAxesSelectionRibbonGroup.GraphAxesViewModel, graphAxesSelectionRibbonGroup, "SelectedItem");
		}
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = false;
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "Collection" || e2.PropertyName == "SelectedItem")
			{
				SetupBindings();
			}
		}
		return result;
	}

	[DebuggerNonUserCode]
	static GraphAxesSelectionRibbonGroup()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
