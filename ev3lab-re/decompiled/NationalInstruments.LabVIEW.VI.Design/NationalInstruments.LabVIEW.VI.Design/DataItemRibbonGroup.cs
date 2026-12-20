using System;
using System.Windows.Input;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Divelements.SandRibbon;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class DataItemRibbonGroup : NationalInstruments.ShellControls.Ribbon.RibbonGroup
{
	private DataTypeGallery _typeGallery;

	private DataItemEditor _editor;

	private DataItem _dataItem;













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
			}
		}
	}

	public DataItem Model => Editor.DataItem;

	public DataItemRibbonGroup(DataItem dataItem)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Expected Obj, but got Unknown
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Expected Obj, but got Unknown
		InitializeComponent();
		_dataItem = dataItem;
		Editor = new DataItemEditor(dataItem);
		_connectorPane.Command = VIDiagramNodeCommands.DataItemConnectorPaneCommand;
		_deleteControlOnly.Command = VIDiagramNodeCommands.DataItemDeleteControlOnlyCommand;
		_deleteTerminalsOnly.Command = VIDiagramNodeCommands.DataItemDeleteTerminalsOnlyCommand;
		_typeGallery = new DataTypeGallery();
		((FrameworkElement)_typeGallery).SetBinding(DataTypeGallery.GalleryEditorProperty, new Binding("GalleryEditor"));
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)_selectTypePanel).Items).Clear();
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)_selectTypePanel).Items).Add((object)_typeGallery);
		Binding val = new Binding("AllModelsDataType");
		val.Converter = (IValueConverter)(object)new DataTypeToImageConverter();
		((FrameworkElement)_type).SetBinding(Divelements.SandRibbon.Button.LargeImageProperty, val);
		CreateMergeWithContent();
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Editor = new DataItemEditor(_dataItem);
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		Editor = null;
	}

	private void CreateMergeWithContent()
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		NationalInstruments.ShellControls.Ribbon.RibbonPopup ribbonPopup = new NationalInstruments.ShellControls.Ribbon.RibbonPopup();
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

	private void FindControls_Activate(object sender, ActivateEventArgs e)
	{
		Editor.FindControls((FrameworkElement)(object)this);
	}

	private void FindTerminals_Activate(object sender, ActivateEventArgs e)
	{
		Editor.FindTerminals((FrameworkElement)(object)this);
	}

	private void FindDataItem_Activate(object sender, ActivateEventArgs e)
	{
		Editor.FindDataItem((FrameworkElement)(object)this);
	}

}
