using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class GraphCursorsSelectionRibbonGroup : RibbonGroup, IWeakEventListener
{
	public static readonly DependencyProperty GraphCursorsViewModelProperty = DependencyProperty.Register("GraphCursorsViewModel", typeof(GraphCursorsViewModel), typeof(GraphCursorsSelectionRibbonGroup), new PropertyMetadata((PropertyChangedCallback)OnGraphCursorViewModelChanged));




	public GraphCursorsViewModel GraphCursorsViewModel
	{
		get
		{
			return (GraphCursorsViewModel)((DependencyObject)this).GetValue(GraphCursorsViewModelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GraphCursorsViewModelProperty, (object)value);
		}
	}

	public GraphCursorsSelectionRibbonGroup(GraphCursorsViewModel graphCursorsVM)
	{
		InitializeComponent();
		((ComboBox)_CursorsList).DropDownOpened += _CursorsList_DropDownOpened;
		GraphCursorsViewModel = graphCursorsVM;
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
		((DependencyObject)_CursorsList).ClearValue(Selector.SelectedItemProperty);
		((DependencyObject)_CursorsList).ClearValue(ItemsControl.ItemsSourceProperty);
		Binding val = new Binding();
		val.Source = ((FrameworkElement)this).DataContext;
		val.Path = new PropertyPath("Collection", new object[0]);
		((FrameworkElement)_CursorsList).SetBinding(ItemsControl.ItemsSourceProperty, val);
		Binding val2 = new Binding();
		val2.Source = ((FrameworkElement)this).DataContext;
		val2.Path = new PropertyPath("SelectedItem", new object[0]);
		val2.Mode = (BindingMode)3;
		((FrameworkElement)_CursorsList).SetBinding(Selector.SelectedItemProperty, val2);
	}

	private void _CursorsList_DropDownOpened(object sender, EventArgs e)
	{
		((Control)_CursorsList).Focus();
	}

	private static void OnGraphCursorViewModelChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		if (sender is GraphCursorsSelectionRibbonGroup graphCursorsSelectionRibbonGroup)
		{
			((FrameworkElement)graphCursorsSelectionRibbonGroup).DataContext = args.NewValue;
			graphCursorsSelectionRibbonGroup.SetupBindings();
			if (args.OldValue is GraphCursorsViewModel sender2)
			{
				PropertyChangedEventManager.RemoveListener(sender2, graphCursorsSelectionRibbonGroup, "Collection");
				PropertyChangedEventManager.RemoveListener(sender2, graphCursorsSelectionRibbonGroup, "SelectedItem");
			}
			if (graphCursorsSelectionRibbonGroup.GraphCursorsViewModel.SelectedItem == null)
			{
				((Control)graphCursorsSelectionRibbonGroup._CursorsList).IsEnabled = false;
			}
			else
			{
				((Control)graphCursorsSelectionRibbonGroup._CursorsList).IsEnabled = true;
			}
			PropertyChangedEventManager.AddListener(graphCursorsSelectionRibbonGroup.GraphCursorsViewModel, graphCursorsSelectionRibbonGroup, "Collection");
			PropertyChangedEventManager.AddListener(graphCursorsSelectionRibbonGroup.GraphCursorsViewModel, graphCursorsSelectionRibbonGroup, "SelectedItem");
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
				if (GraphCursorsViewModel != null && GraphCursorsViewModel.SelectedItem != null)
				{
					((Control)_CursorsList).IsEnabled = true;
				}
				else
				{
					((Control)_CursorsList).IsEnabled = false;
				}
			}
		}
		return result;
	}

	[DebuggerNonUserCode]
	static GraphCursorsSelectionRibbonGroup()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
