using System;
using System.Windows.Input;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using Divelements.SandRibbon;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.PropertyEditing;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class DataAccessorRibbon : NationalInstruments.ShellControls.Ribbon.RibbonTab, IRibbonSelectionChanged
{
	private DataAccessorEditor _editor;

	private DataTypeGallery _typeGallery;
















	public DataAccessorEditor Editor
	{
		get
		{
			return _editor;
		}
		set
		{
			if (_editor != value)
			{
				if (_editor != null)
				{
					((UIElement)(object)this).GetCommandBindings().Clear();
				}
				_editor = value;
				((FrameworkElement)this).DataContext = _editor;
				if (_editor != null)
				{
					_editor.AddCommandBindings((UIElement)(object)this);
				}
			}
		}
	}

	public DataAccessorRibbon()
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Expected Obj, but got Unknown
		InitializeComponent();
		((PresentationFrameworkCollection<object>)(object)((ItemsControl)_createGroup).Items).Add((object)RibbonButton.Create(RibbonItemSize.Large, VIDiagramNodeCommands.DataTerminalDuplicateTerminalCommand));
		_connectorPane.Command = VIDiagramNodeCommands.DataItemConnectorPaneCommand;
		_findControls.Command = VIDiagramNodeCommands.DataTerminalFindControlsCommand;
		_findTerminals.Command = VIDiagramNodeCommands.DataTerminalFindTerminalsCommand;
		_read.Command = VIDiagramNodeCommands.DataTerminalMakeReadCommand;
		_write.Command = VIDiagramNodeCommands.DataTerminalMakeWriteCommand;
		_replaceWithTerminal.Command = VIDiagramNodeCommands.DataTerminalChangeToConstantCommand;
		_type.Command = VIDiagramNodeCommands.DataItemDataTypeCommand;
		_typeGallery = new DataTypeGallery();
		((FrameworkElement)_typeGallery).SetBinding(FrameworkElement.DataContextProperty, new Binding("DataItemEditor"));
		((FrameworkElement)_typeGallery).SetBinding(DataTypeGallery.GalleryEditorProperty, new Binding("GalleryEditor"));
		ItemCollection items = ((ItemsControl)_emptyProperties).Items;
		RibbonComboBoxItem ribbonComboBoxItem = new RibbonComboBoxItem();
		((ContentControl)ribbonComboBoxItem).Content = "Value";
		((PresentationFrameworkCollection<object>)(object)items).Add((object)ribbonComboBoxItem);
		((Selector)_emptyProperties).SelectedIndex = 0;
		_selectTypePanel.Child = (UIElement)(object)_typeGallery;
		_terminalGroup.LaunchDialog += HandleAdvancedDialog;
		Binding val = new Binding("DataItemEditor.AllModelsDataType");
		val.Converter = (IValueConverter)(object)new DataTypeToImageConverter();
		((FrameworkElement)_type).SetBinding(Divelements.SandRibbon.Button.LargeImageProperty, val);
		((System.Windows.Controls.ComboBox)_linkTo).DropDownOpened += HandleLinkToDropDownOpened;
		((System.Windows.Controls.ComboBox)_linkTo).DropDownClosed += HandleLinkToDropDownClosed;
	}

	public void SelectionChanged(IEnumerable<IDesignerItem> selectedItems)
	{
		IEnumerable<DataAccessor> enumerable = selectedItems.Select((IDesignerItem v) => v.Model).OfType<DataAccessor>();
		if (enumerable.Any())
		{
			_createGroup.InputTerminal = enumerable.First().Terminal;
			_createGroup.OutputTerminal = enumerable.First().Terminal;
			Editor = new DataAccessorEditor(enumerable);
			_terminalGroup.ShowDialogLauncher = true;
			DefaultLinkToBinding();
			bool isSingleViewModel = Editor.IsSingleViewModel;
			((Control)_linkTo).IsEnabled = isSingleViewModel;
			((Control)_properties).IsEnabled = isSingleViewModel;
			((Control)_emptyProperties).IsEnabled = isSingleViewModel;
		}
	}

	public void Detach()
	{
		Editor = null;
	}

	private void HandleLinkToDropDownOpened(object sender, EventArgs e)
	{
		IEnumerable<LinkToItem> linkToItems = Editor.GetLinkToItems();
		((ItemsControl)_linkTo).ItemsSource = linkToItems;
		((Selector)_linkTo).SelectedItem = linkToItems.First((LinkToItem l) => l.Equals(Editor.LinkTo));
	}

	private void HandleLinkToDropDownClosed(object sender, EventArgs e)
	{
		DefaultLinkToBinding();
	}

	private void DefaultLinkToBinding()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		Binding val = new Binding("LinkTo");
		val.Converter = (IValueConverter)(object)new PropertyToEnumerationConverter();
		((FrameworkElement)_linkTo).SetBinding(ItemsControl.ItemsSourceProperty, val);
		val = new Binding("LinkTo");
		val.Mode = (BindingMode)3;
		((FrameworkElement)_linkTo).SetBinding(Selector.SelectedItemProperty, val);
	}

	private void HandlePropertyOpened(object sender, EventArgs e)
	{
		System.Windows.Controls.ComboBox val = (System.Windows.Controls.ComboBox)((sender is System.Windows.Controls.ComboBox) ? sender : null);
		DataItemDPBinding binding = Editor.DataItemEditor.SingleBinding;
		if (binding != null)
		{
			List<PropertyEntry> list = (from p in DataItemEditor.GetBindablePropertyList(binding.Control)
				orderby FrontPanelExtensions.MakeUserVisiblePropertyName(p.PropertyName)
				select p).ToList();
			object obj = ((FrameworkElement)this).Resources[(object)"PropertyEntryTemplate"];
			((ItemsControl)val).ItemTemplate = (DataTemplate)((obj is DataTemplate) ? obj : null);
			((ItemsControl)val).ItemsSource = list;
			((Selector)val).SelectedItem = list.FirstOrDefault((PropertyEntry p) => p.PropertyName == binding.PropertyIdentifier.ToString());
		}
	}

	private void HandlePropertyClosed(object sender, EventArgs e)
	{
		SetPropertyBinding((System.Windows.Controls.ComboBox)((sender is System.Windows.Controls.ComboBox) ? sender : null));
	}

	private void HandlePropertyLoaded(object sender, RoutedEventArgs e)
	{
		SetPropertyBinding((System.Windows.Controls.ComboBox)((sender is System.Windows.Controls.ComboBox) ? sender : null));
	}

	private void SetPropertyBinding(System.Windows.Controls.ComboBox control)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		object obj = ((FrameworkElement)this).Resources[(object)"DPBindingTemplate"];
		((ItemsControl)control).ItemTemplate = (DataTemplate)((obj is DataTemplate) ? obj : null);
		Binding val = new Binding("DataItemEditor.SingleBinding");
		val.Converter = (IValueConverter)(object)new PropertyToEnumerationConverter();
		((FrameworkElement)control).SetBinding(ItemsControl.ItemsSourceProperty, val);
		val = new Binding("DataItemEditor.SingleBinding");
		val.Mode = (BindingMode)3;
		((FrameworkElement)control).SetBinding(Selector.SelectedItemProperty, val);
	}

	private void HandlePropertyChanged(object sender, SelectionChangedEventArgs e)
	{
		if (Editor == null)
		{
			return;
		}
		DataItemDPBinding singleBinding = Editor.DataItemEditor.SingleBinding;
		if (e.AddedItems.Count > 0 && singleBinding != null && ((Selector)_properties).SelectedItem is PropertyEntry entry)
		{
			PropertyIdentifier propertyIdentifier = singleBinding.Control.PropertyIdentifierFromPropertyEntry(entry);
			if (propertyIdentifier != null)
			{
				Editor.SetSingleBinding(singleBinding.Control, propertyIdentifier);
			}
		}
	}

	private void HandleAdvancedDialog(object sender, EventArgs e)
	{
		AdvancedDataAccessorDataItemOptions content = new AdvancedDataAccessorDataItemOptions(Editor.DataItemEditor.DataItems);
		AdornerPopupPanel adornerPopupPanel = new AdornerPopupPanel();
		((ContentControl)adornerPopupPanel).Content = content;
		adornerPopupPanel.Title = "Advanced Data Item Options";
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		editSite.ShowPopup((UIElement)(object)adornerPopupPanel, (UIElement)(object)_terminalGroup, Placement.BelowBottomRight);
	}

}
