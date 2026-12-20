using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;
using NationalInstruments.Core.Platform;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class GraphPlotsConfigureRibbonGroup : RibbonGroup, IAsyncTransactionCreator, IWeakEventListener
{
	private EditPlotDialog _dlg;

	private GraphModelElement _graphModel;

	public static readonly DependencyProperty PlotsViewModelProperty = DependencyProperty.Register("PlotsViewModel", typeof(GraphPlotsViewModel), typeof(GraphPlotsConfigureRibbonGroup), new PropertyMetadata((PropertyChangedCallback)OnPlotsViewModelChanged));






	public GraphModelElement GraphModel
	{
		get
		{
			return _graphModel;
		}
		set
		{
			if (_graphModel != null)
			{
				PropertyChangedEventManager.RemoveListener(_graphModel, this, "SelectedPlot");
			}
			if (_graphModel != value)
			{
				_graphModel = value;
				PropertyChangedEventManager.AddListener(_graphModel, this, "SelectedPlot");
			}
		}
	}

	public GraphPlotsViewModel PlotsViewModel
	{
		get
		{
			return (GraphPlotsViewModel)((DependencyObject)this).GetValue(PlotsViewModelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(PlotsViewModelProperty, (object)value);
		}
	}

	public ITransactionManager TransactionManager
	{
		get
		{
			if (GraphModel != null)
			{
				return GraphModel.TransactionManager;
			}
			return null;
		}
	}

	public GraphPlotsConfigureRibbonGroup(GraphModelElement graphModel, GraphPlotsViewModel graphPlotsVM)
	{
		GraphModel = graphModel;
		PropertyChangedEventManager.RemoveListener(GraphModel, this, string.Empty);
		PropertyChangedEventManager.AddListener(GraphModel, this, string.Empty);
		InitializeComponent();
		PlotsViewModel = graphPlotsVM;
	}

	private void SetupBindings()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Expected Obj, but got Unknown
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Expected Obj, but got Unknown
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Expected Obj, but got Unknown
		((DependencyObject)_xAxesList).ClearValue(Selector.SelectedItemProperty);
		((DependencyObject)_xAxesList).ClearValue(ItemsControl.ItemsSourceProperty);
		((DependencyObject)_yAxesList).ClearValue(Selector.SelectedItemProperty);
		((DependencyObject)_yAxesList).ClearValue(ItemsControl.ItemsSourceProperty);
		Binding val = new Binding();
		val.Source = PlotsViewModel.XAxes;
		((FrameworkElement)_xAxesList).SetBinding(ItemsControl.ItemsSourceProperty, val);
		Binding val2 = new Binding();
		val2.Source = PlotsViewModel.SelectedItem;
		val2.Path = new PropertyPath("XScale", new object[0]);
		val2.Mode = (BindingMode)3;
		((FrameworkElement)_xAxesList).SetBinding(Selector.SelectedItemProperty, val2);
		Binding val3 = new Binding();
		val3.Source = PlotsViewModel.YAxes;
		((FrameworkElement)_yAxesList).SetBinding(ItemsControl.ItemsSourceProperty, val3);
		Binding val4 = new Binding();
		val4.Source = PlotsViewModel.SelectedItem;
		val4.Path = new PropertyPath("YScale", new object[0]);
		val4.Mode = (BindingMode)3;
		((FrameworkElement)_yAxesList).SetBinding(Selector.SelectedItemProperty, val4);
	}

	private void RibbonGroupLaunchDialog(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		_ = (FrameworkElement)sender;
		if (GraphModel != null)
		{
			GraphModel.TransactionManager.BeginAsyncTransaction("Configuring plot options through ribbon", this);
			_dlg = new EditPlotDialog(GraphModel.SelectedPlot);
			_dlg.ShowModal((DependencyObject)(object)this, PlotDialogCloseHandler, GraphModel.SelectedPlot);
		}
	}

	private void PlotDialogCloseHandler(BaseWindow who, object userState)
	{
		if (!_dlg.DialogOK)
		{
			CompleteTransaction(cancel: true);
		}
		else
		{
			CompleteTransaction(cancel: false);
		}
	}

	private static void OnPlotsViewModelChanged(object sender, DependencyPropertyChangedEventArgs e)
	{
		if (sender is GraphPlotsConfigureRibbonGroup graphPlotsConfigureRibbonGroup)
		{
			((FrameworkElement)graphPlotsConfigureRibbonGroup).DataContext = graphPlotsConfigureRibbonGroup.PlotsViewModel;
			graphPlotsConfigureRibbonGroup.SetupBindings();
		}
	}

	public void CompleteTransaction(bool cancel)
	{
		ITransactionManager transactionManager = TransactionManager;
		if (transactionManager.ActiveTransactionOwner == this)
		{
			transactionManager.EndAsyncTransaction(this, cancel);
		}
	}

	public TransactionTransferPolicy NewTransactionStarting(IAsyncTransactionCreator newTransaction)
	{
		return TransactionTransferPolicy.CommitCurrent;
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		bool result = false;
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "SelectedPlot")
			{
				SetupBindings();
			}
		}
		return result;
	}

	[DebuggerNonUserCode]
	static GraphPlotsConfigureRibbonGroup()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
