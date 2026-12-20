using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.Controls.LabVIEW.Design;

public partial class GridLengthEditor : UserControl
{
	private readonly GridLengthData _gridLengthData;

	public static readonly DependencyProperty GridLengthProperty = DependencyProperty.Register("GridLength", typeof(GridLength), typeof(GridLengthEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is GridLengthEditor gridLengthEditor)
		{
			gridLengthEditor.OnGridLengthChanged();
		}
	})));




	public GridLength GridLength
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (GridLength)((DependencyObject)this).GetValue(GridLengthProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(GridLengthProperty, (object)value);
		}
	}

	public GridLengthEditor()
	{
		InitializeComponent();
		_gridLengthData = new GridLengthData();
		_gridLengthData.PropertyChanged += OnGridLengthDataPropertyChanged;
		((ItemsControl)_unitSelector).ItemsSource = new List<GridUnitType>
		{
			(GridUnitType)1,
			(GridUnitType)2,
			(GridUnitType)0
		};
		((FrameworkElement)LayoutRoot).DataContext = _gridLengthData;
	}

	private void OnGridLengthDataPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		GridLength = _gridLengthData.CreateGridLength();
	}

	private void OnGridLengthChanged()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		_gridLengthData.PropertyChanged -= OnGridLengthDataPropertyChanged;
		_gridLengthData.InitFromGridLength(GridLength);
		_gridLengthData.PropertyChanged += OnGridLengthDataPropertyChanged;
	}

	[DebuggerNonUserCode]
	static GridLengthEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
