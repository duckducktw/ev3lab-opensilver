using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Divelements.SandRibbon;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class DataItemsGrid : UserControl, IProvideToolWindowRibbonContent, ISearchablePresentation
{
	public static readonly Guid WindowID = new Guid("{AA15CFF7-94D8-4e23-9D47-1BC157B3DFE7}");

	private bool _registeredDocumentChanged;

	private VirtualInstrumentEditor _editor;





	private VirtualInstrumentEditor ActiveVIEditor
	{
		get
		{
			return _editor;
		}
		set
		{
			_editor = value;
			if (_editor != null)
			{
				_grid.ItemsSource = _editor.DataItems;
			}
			else
			{
				_grid.ItemsSource = null;
			}
			DocumentEditSite.GetEditSite((DependencyObject)(object)this)?.RefreshToolWindowRibbonContextGroup();
		}
	}

	private VIDocument VIDoc
	{
		get
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			if (editSite != null)
			{
				return editSite.UserInterface.ActiveDocument as VIDocument;
			}
			return null;
		}
	}

	public DataItemsGrid()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataTerminalFindControlsCommand, HandleFindControls, HandleCanFindControls));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataTerminalFindTerminalsCommand, HandleFindTerminals));
		PlatformInit();
		Binding val = new Binding("SelectedItem");
		val.Converter = (IValueConverter)(object)new SelectedItemConverter();
		((FrameworkElement)_findTerminals).DataContext = _grid;
		((FrameworkElement)_findTerminals).SetBinding(Control.IsEnabledProperty, val);
		((FrameworkElement)_findControls).DataContext = _grid;
		((FrameworkElement)_findControls).SetBinding(Control.IsEnabledProperty, val);
		_grid.AutoGenerateColumns = false;
		_grid.CanUserSortColumns = false;
		_grid.CanUserReorderColumns = false;
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		if (!_registeredDocumentChanged)
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			if (editSite != null)
			{
				_registeredDocumentChanged = true;
				editSite.UserInterface.ActiveDocumentChanged += HandleActiveDocumentChanged;
			}
		}
		UpdateActiveDocument();
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		ActiveVIEditor = null;
	}

	private void HandleActiveDocumentChanged(object sender, ActiveDocumentChangedArgs e)
	{
		UpdateActiveDocument();
	}

	private void UpdateActiveDocument()
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		if (editSite != null)
		{
			if (VIDoc != null)
			{
				ActiveVIEditor = new VirtualInstrumentEditor(VIDoc.VirtualInstrument);
			}
			else
			{
				ActiveVIEditor = null;
			}
		}
	}

	private void FindControls()
	{
		if (_grid.SelectedItem is DataItemEditor dataItemEditor)
		{
			dataItemEditor.FindControls((FrameworkElement)(object)this);
		}
	}

	private void FindTerminals()
	{
		if (_grid.SelectedItem is DataItemEditor dataItemEditor)
		{
			dataItemEditor.FindTerminals((FrameworkElement)(object)this);
		}
	}

	private void OnSelectionChanged()
	{
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner((DependencyObject)(object)this);
		if (editSite != null)
		{
			SelectionTool.GetSelectionTool((DependencyObject)(object)activeDesigner)?.DeselectAll();
			editSite.RefreshToolWindowRibbonContextGroup();
		}
	}

	private DataItemEditor GetEditorForItem(DataItem dataItem)
	{
		if (_grid.ItemsSource != null)
		{
			return _grid.ItemsSource.OfType<DataItemEditor>().FirstOrDefault((DataItemEditor editor) => editor.DataItem == dataItem);
		}
		return null;
	}

	private void HandleFindControls(object sender, ExecutedRoutedEventArgs e)
	{
		FindControls();
	}

	private void HandleFindTerminals(object sender, ExecutedRoutedEventArgs e)
	{
		FindTerminals();
	}

	private void HandleCanFindControls(object sender, CanExecuteRoutedEventArgs e)
	{
		if (_grid.SelectedItem is DataItemEditor dataItemEditor)
		{
			e.CanExecute = dataItemEditor.CanFindControls;
		}
	}

	public IEnumerable<Control> CreateRibbonContent()
	{
		List<Control> list = new List<Control>();
		if (_grid.SelectedItem is DataItemEditor dataItemEditor)
		{
			NationalInstruments.ShellControls.Ribbon.RibbonGroup ribbonGroup = new NationalInstruments.ShellControls.Ribbon.RibbonGroup();
			RibbonPlacementProperties.SetContextualTabName((DependencyObject)(object)ribbonGroup, "VIDataEditingContext");
			ribbonGroup.Header = "Find";
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)ribbonGroup).Items).Add((object)RibbonButton.Create(RibbonItemSize.Medium, VIDiagramNodeCommands.DataTerminalFindControlsCommand));
			((PresentationFrameworkCollection<object>)(object)((ItemsControl)ribbonGroup).Items).Add((object)RibbonButton.Create(RibbonItemSize.Medium, VIDiagramNodeCommands.DataTerminalFindTerminalsCommand));
			list.Add((Control)(object)ribbonGroup);
			ribbonGroup = new DataItemRibbonGroup(dataItemEditor.DataItem);
			RibbonPlacementProperties.SetContextualTabName((DependencyObject)(object)ribbonGroup, "VIDataEditingContext");
			list.Add((Control)(object)ribbonGroup);
		}
		return list;
	}

	public bool EditsModelElement(Element modelElement)
	{
		return modelElement is DataItem;
	}

	public void FindFrameworkElementForModelElement(Element modelElement, bool select, bool clearSelectionFirst, bool highlight, Action<FrameworkElement> findComplete)
	{
		if (modelElement is DataItem dataItem)
		{
			DataItemEditor editor = GetEditorForItem(dataItem);
			if (editor != null && _grid.SelectedItem != editor)
			{
				_grid.SelectedItem = editor;
			}
			else
			{
				OnSelectionChanged();
			}
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				_grid.ScrollIntoView(editor, _grid.Columns.FirstOrDefault());
				DesignerNodeHelpers.FlashFrameworkElement((FrameworkElement)(object)_grid, null);
			}));
		}
	}

	private void PlatformInit()
	{
	}

	private void Find_Controls(object sender, ActivateEventArgs e)
	{
		FindControls();
	}

	private void Find_Terminals(object sender, ActivateEventArgs e)
	{
		FindTerminals();
	}

	private void HandleGridSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		OnSelectionChanged();
	}

}
