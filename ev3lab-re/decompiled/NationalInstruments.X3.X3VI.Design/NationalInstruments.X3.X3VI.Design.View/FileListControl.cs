using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.X3.Base.View;

namespace NationalInstruments.X3.X3VI.Design.View;

public partial class FileListControl : UserControl
{
	public static readonly DependencyProperty DateColumnEnabledProperty = DependencyProperty.Register("DateColumnEnabled", typeof(bool), typeof(FileListControl), new PropertyMetadata((object)true, (PropertyChangedCallback)OnDateColumnEnabledChanged));

	private DataGridColumn _dateColumn;





	public bool DateColumnEnabled
	{
		get
		{
			return (bool)((DependencyObject)this).GetValue(DateColumnEnabledProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DateColumnEnabledProperty, (object)value);
		}
	}

	public bool WhiteArrowOn { get; set; }

	private static void OnDateColumnEnabledChanged(DependencyObject source, DependencyPropertyChangedEventArgs e)
	{
		FileListControl fileListControl = (FileListControl)(object)source;
		fileListControl.ShowHideDateColumn((bool)e.NewValue);
	}

	private void ShowHideDateColumn(bool show)
	{
		if (show)
		{
			_dateColumn.Visibility = (Visibility)0;
		}
		else
		{
			_dateColumn.Visibility = (Visibility)1;
		}
	}

	public FileListControl()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		InitializeComponent();
		_dateColumn = DataGrid.Columns[DataGrid.Columns.Count - 1];
		((FrameworkElement)DataGrid).DataContext = this;
		((FrameworkElement)this).Loaded += FileListControl_Loaded;
	}

	private void FileListControl_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Expected Obj, but got Unknown
		if (WhiteArrowOn)
		{
			DataGrid.RowStyle = (Style)((FrameworkElement)this).Resources[(object)"FileListDataGridRowWhiteArrowStyle"];
		}
		else
		{
			DataGrid.RowStyle = (Style)((FrameworkElement)this).Resources[(object)"FileListDataGridRowStyle"];
		}
	}

	[DebuggerNonUserCode]
	static FileListControl()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
	}
}
