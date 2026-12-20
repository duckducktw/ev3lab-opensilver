using System;
using System.Windows.Input;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls.Ribbon;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class AdvancedDataAccessorDataItemOptions : Grid
{
	private List<DataItem> _dataItems = new List<DataItem>();

	private DataItemEditor _editor;








	public DataItemEditor Editor
	{
		get
		{
			return _editor;
		}
		set
		{
			if (_editor != null)
			{
				((UIElement)(object)this).GetCommandBindings().Clear();
			}
			_editor = value;
			if (_editor != null)
			{
				_editor.AddCommandBindings((UIElement)(object)this);
				((FrameworkElement)this).DataContext = _editor;
				_instructions.Text = "Changes to any of these options will affect all terminals for " + _editor.DataItemName;
			}
		}
	}

	public DataItem Model => _dataItems.First();

	public AdvancedDataAccessorDataItemOptions(IEnumerable<DataItem> dataItems)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		InitializeComponent();
		_dataItems.AddRange(dataItems);
		_deleteControlOnly.Command = VIDiagramNodeCommands.DataItemDeleteControlOnlyCommand;
		_deleteTerminalsOnly.Command = VIDiagramNodeCommands.DataItemDeleteTerminalsOnlyCommand;
		if (dataItems.Count() > 1)
		{
			((Control)_bindings).IsEnabled = false;
			((Control)_merge).IsEnabled = false;
		}
		else
		{
			CreateMergeWithContent();
		}
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	private void CreateMergeWithContent()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		RibbonPopup ribbonPopup = new RibbonPopup();
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(Model);
		if (virtualInstrument != null)
		{
			foreach (DataItem item in virtualInstrument.DataItems.Where((DataItem d) => d.DataType == Model.DataType))
			{
				if (item != Model)
				{
					RibbonMenuItem ribbonMenuItem = new RibbonMenuItem();
					ribbonMenuItem.Text = item.Name.ToString();
					((FrameworkElement)ribbonMenuItem).Tag = item;
					((PresentationFrameworkCollection<object>)(object)((ItemsControl)ribbonPopup).Items).Add((object)ribbonMenuItem);
					ribbonMenuItem.Click += HandleMergeWith;
				}
			}
		}
		((Control)_merge).IsEnabled = ((PresentationFrameworkCollection<object>)(object)((ItemsControl)ribbonPopup).Items).Count > 0;
		((ContentControl)_merge).Content = ribbonPopup;
	}

	private void HandleMergeWith(object sender, RoutedEventArgs e)
	{
		if (sender is RibbonMenuItem ribbonMenuItem)
		{
			Editor.MergeWithDataItem(((FrameworkElement)ribbonMenuItem).Tag as DataItem);
		}
		CreateMergeWithContent();
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Editor = new DataItemEditor(_dataItems);
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		Editor = null;
	}

}
