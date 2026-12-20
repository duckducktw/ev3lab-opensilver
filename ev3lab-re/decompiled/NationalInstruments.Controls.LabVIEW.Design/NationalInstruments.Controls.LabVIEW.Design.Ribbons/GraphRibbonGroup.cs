using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class GraphRibbonGroup : RibbonGroup
{
	private DataItem _dataItem;

	public static readonly DependencyProperty GraphModelProperty = DependencyProperty.Register("GraphModel", typeof(GraphModelElement), typeof(GraphRibbonGroup), new PropertyMetadata((PropertyChangedCallback)OnGraphChanged));




	public GraphModelElement GraphModel
	{
		get
		{
			return (GraphModelElement)((DependencyObject)this).GetValue(GraphModelProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(GraphModelProperty, (object)value);
		}
	}

	public GraphRibbonGroup(GraphModelElement graphModel)
	{
		InitializeComponent();
		((FrameworkElement)this).DataContext = this;
		GraphModel = graphModel;
		Refresh();
	}

	private void Refresh()
	{
		_historySize.ValueChanged -= HistorySize_ValueChanged;
		ShowOrHideHistoryInfo();
		_historySize.ValueChanged += HistorySize_ValueChanged;
	}

	private void HistorySize_ValueChanged(object sender, ValueChangedEventArgs<int> e)
	{
		using IActiveTransaction activeTransaction = _dataItem.TransactionManager.BeginTransaction("Set buffer size", TransactionPurpose.User);
		_dataItem.BufferSize = e.NewValue;
		activeTransaction.Commit();
	}

	private void ShowOrHideHistoryInfo()
	{
		DataItemBinding dataItemBinding = GraphModel.BoundProperties().FirstOrDefault((DataItemBinding tuple) => string.Equals(tuple.Property.Name, "DataSource"));
		if (dataItemBinding != null)
		{
			_dataItem = dataItemBinding.DataItem;
			if (_dataItem != null && _dataItem.IsBuffered)
			{
				((UIElement)this).Visibility = (Visibility)0;
				((UIElement)_historySize).Visibility = (Visibility)0;
				_historySize.Value = _dataItem.BufferSize;
				((UIElement)_historyText).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)this).Visibility = (Visibility)1;
			}
		}
		else
		{
			((UIElement)this).Visibility = (Visibility)1;
		}
	}

	private static void OnGraphChanged(DependencyObject sender, DependencyPropertyChangedEventArgs args)
	{
		GraphRibbonGroup graphRibbonGroup = sender as GraphRibbonGroup;
		graphRibbonGroup.Refresh();
	}

	[DebuggerNonUserCode]
	static GraphRibbonGroup()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
