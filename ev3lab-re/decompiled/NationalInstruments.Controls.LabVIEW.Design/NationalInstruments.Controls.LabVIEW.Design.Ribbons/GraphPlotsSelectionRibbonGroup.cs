using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class GraphPlotsSelectionRibbonGroup : RibbonGroup, IWeakEventListener
{
	public static readonly DependencyProperty GraphPlotsViewModelProperty = DependencyProperty.Register("GraphPlotsViewModel", typeof(GraphPlotsViewModel), typeof(GraphPlotsSelectionRibbonGroup), new PropertyMetadata((PropertyChangedCallback)OnGraphCursorViewModelChanged));




	public GraphPlotsViewModel GraphPlotsViewModel
	{
		get
		{
			return (GraphPlotsViewModel)((DependencyObject)this).GetValue(GraphPlotsViewModelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GraphPlotsViewModelProperty, (object)value);
		}
	}

	public GraphPlotsSelectionRibbonGroup(GraphPlotsViewModel graphPlotsVM)
	{
		InitializeComponent();
		((ComboBox)_PlotsList).DropDownOpened += _PlotsList_DropDownOpened;
		GraphPlotsViewModel = graphPlotsVM;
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
		((DependencyObject)_PlotsList).ClearValue(Selector.SelectedItemProperty);
		((DependencyObject)_PlotsList).ClearValue(ItemsControl.ItemsSourceProperty);
		Binding val = new Binding();
		val.Source = ((FrameworkElement)this).DataContext;
		val.Path = new PropertyPath("Collection", new object[0]);
		((FrameworkElement)_PlotsList).SetBinding(ItemsControl.ItemsSourceProperty, val);
		Binding val2 = new Binding();
		val2.Source = ((FrameworkElement)this).DataContext;
		val2.Path = new PropertyPath("SelectedItem", new object[0]);
		val2.Mode = (BindingMode)3;
		((FrameworkElement)_PlotsList).SetBinding(Selector.SelectedItemProperty, val2);
	}

	private void _PlotsList_DropDownOpened(object sender, EventArgs e)
	{
		((Control)_PlotsList).Focus();
	}

	private static void OnGraphCursorViewModelChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		if (sender is GraphPlotsSelectionRibbonGroup graphPlotsSelectionRibbonGroup)
		{
			((FrameworkElement)graphPlotsSelectionRibbonGroup).DataContext = args.NewValue;
			graphPlotsSelectionRibbonGroup.SetupBindings();
			if (args.OldValue is GraphPlotsViewModel sender2)
			{
				PropertyChangedEventManager.RemoveListener(sender2, graphPlotsSelectionRibbonGroup, "Collection");
				PropertyChangedEventManager.RemoveListener(sender2, graphPlotsSelectionRibbonGroup, "SelectedItem");
			}
			PropertyChangedEventManager.AddListener(graphPlotsSelectionRibbonGroup.GraphPlotsViewModel, graphPlotsSelectionRibbonGroup, "Collection");
			PropertyChangedEventManager.AddListener(graphPlotsSelectionRibbonGroup.GraphPlotsViewModel, graphPlotsSelectionRibbonGroup, "SelectedItem");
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
	static GraphPlotsSelectionRibbonGroup()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
