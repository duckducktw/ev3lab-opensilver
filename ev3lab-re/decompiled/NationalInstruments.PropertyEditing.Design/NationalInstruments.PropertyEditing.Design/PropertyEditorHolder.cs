using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.PropertyEditing;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PropertyEditing.Design;

public partial class PropertyEditorHolder : UserControl, IPartImportsSatisfiedNotification, IWeakEventListener
{
	private bool _handlersInstalled;

	private IEnumerable<FrameworkElement> _pendingSelection;

	private DesignerEditControl _activeDesigner;

	private readonly PropertyEditorModel _propertyEditorModel = new PropertyEditorModel();






	private DesignerEditControl ActiveDesigner
	{
		get
		{
			return _activeDesigner;
		}
		set
		{
			if (_activeDesigner != value)
			{
				if (_activeDesigner != null)
				{
					PropertyChangedEventManager.RemoveListener(_activeDesigner, this, string.Empty);
				}
				_activeDesigner = value;
				OnActiveDesignerChanged();
				if (_activeDesigner != null)
				{
					PropertyChangedEventManager.AddListener(_activeDesigner, this, string.Empty);
				}
			}
		}
	}

	[Import]
	public ICompositionHost Host { get; set; }

	public PropertyEditorHolder()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)_propertyEditor).DataContext = _propertyEditorModel;
		((FrameworkElement)this).Loaded += OnLoaded;
	}

	private void OnActiveDesignerChanged()
	{
		_propertyEditor.SelectionRoot = (FrameworkElement)(object)ActiveDesigner;
		UpdatePropertyEditorText(ActiveDesigner);
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		if (!_handlersInstalled)
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			ICompositionHost host = editSite.Host;
			IUserInterface exportedValue = host.CompositionContainer.GetExportedValue<IUserInterface>();
			exportedValue.SelectedChanged += OnApplicationSelectionChanged;
			exportedValue.ActiveEditorChanged += OnActiveEditorChanged;
			_handlersInstalled = true;
			UpdateSelectedProperties(exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View));
			ActiveDesigner = DesignerEditControl.GetActiveDesigner((DependencyObject)(object)this);
		}
		if (_pendingSelection != null)
		{
			UpdateSelectedProperties(_pendingSelection);
			_pendingSelection = null;
		}
	}

	private List<IPropertyEdit> GetIPropertyEditsFromSelection(IEnumerable<FrameworkElement> selectedItems)
	{
		List<IPropertyEdit> list = new List<IPropertyEdit>();
		if (selectedItems != null && selectedItems.Any())
		{
			foreach (FrameworkElement selectedItem in selectedItems)
			{
				IPropertyEdit propertyEdit = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedItem) as IPropertyEdit;
				if (propertyEdit == null)
				{
					propertyEdit = selectedItem as IPropertyEdit;
				}
				if (propertyEdit != null)
				{
					list.Add(propertyEdit);
				}
			}
		}
		else
		{
			DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner((DependencyObject)(object)this);
			if (activeDesigner != null && activeDesigner.EditPanel != null && !activeDesigner.IsReadOnly)
			{
				Panel editPanel = activeDesigner.EditPanel;
				if (DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)editPanel) is IPropertyEdit item)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private bool ConditionalPropertyEditFilter(IPropertyEdit target, IEnumerable<IPropertyEdit> targets)
	{
		if (target is IConditionalPropertyEdit conditionalPropertyEdit)
		{
			return conditionalPropertyEdit.ShouldPropertyEdit(targets);
		}
		return true;
	}

	private void OnActiveEditorChanged(object sender, ActiveEditorChangedArgs e)
	{
		IEnumerable<FrameworkElement> selectedItems = null;
		DesignerEditControl designerEditControl = null;
		if (e.ActiveEditor != null)
		{
			designerEditControl = e.ActiveEditor.Designer;
		}
		if (designerEditControl != null)
		{
			SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)designerEditControl);
			if (selectionTool != null)
			{
				selectedItems = selectionTool.SelectedItems.Select((IDesignerItem item) => item.View);
			}
		}
		UpdateSelectedProperties(selectedItems);
		ActiveDesigner = designerEditControl;
	}

	private void OnEditPanelChanged()
	{
		if (_activeDesigner == null)
		{
			return;
		}
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)_activeDesigner);
		if (selectionTool != null)
		{
			UpdateSelectedProperties(selectionTool.SelectedItems.Select((IDesignerItem item) => item.View));
			UpdatePropertyEditorText(_activeDesigner);
		}
	}

	private void UpdatePropertyEditorText(DesignerEditControl editor)
	{
		Document document = null;
		if (editor != null)
		{
			document = Document.GetDocument((DependencyObject)(object)editor);
		}
		((UIElement)_documentRunModeReadOnlyText).Visibility = (Visibility)1;
		((UIElement)_noActiveDocumentText).Visibility = (Visibility)1;
		((UIElement)_nothingToEditText).Visibility = (Visibility)1;
		((UIElement)_propertyEditor).Visibility = (Visibility)1;
		if (editor != null && editor.IsReadOnly)
		{
			((UIElement)_documentRunModeReadOnlyText).Visibility = (Visibility)0;
		}
		else if (document == null)
		{
			((UIElement)_noActiveDocumentText).Visibility = (Visibility)0;
		}
		else if (_propertyEditorModel.InspectedObjects == null || _propertyEditorModel.InspectedObjects.Count() == 0)
		{
			((UIElement)_nothingToEditText).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_propertyEditor).Visibility = (Visibility)0;
		}
	}

	private void OnApplicationSelectionChanged(object sender, SelectedChangedArgs e)
	{
		if (e != null)
		{
			UpdateSelectedProperties(e.SelectedItems.Select((IDesignerItem item) => item.View));
			UpdatePropertyEditorText(DesignerEditControl.GetActiveDesigner(Host));
		}
	}

	private void UpdateSelectedProperties(IEnumerable<FrameworkElement> selectedItems)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!UIHelpers.IsRooted((DependencyObject)(object)this) || (int)((UIElement)this).Visibility != 0)
		{
			_pendingSelection = selectedItems ?? new Collection<FrameworkElement>();
			return;
		}
		IEnumerable<IPropertyEdit> propertyTargets = GetIPropertyEditsFromSelection(selectedItems);
		_propertyEditorModel.InspectedObjects = propertyTargets.Where((IPropertyEdit target) => ConditionalPropertyEditFilter(target, propertyTargets));
	}

	public void SetSelectedItem(FrameworkElement selectedItem)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (!UIHelpers.IsRooted((DependencyObject)(object)this) || (int)((UIElement)this).Visibility != 0)
		{
			_pendingSelection = new Collection<FrameworkElement> { selectedItem } ?? new Collection<FrameworkElement>();
			return;
		}
		IEnumerable<IPropertyEdit> propertyTargets = GetIPropertyEditsFromSelection(new List<FrameworkElement> { selectedItem });
		_propertyEditorModel.InspectedObjects = propertyTargets.Where((IPropertyEdit target) => ConditionalPropertyEditFilter(target, propertyTargets));
		((UIElement)_documentRunModeReadOnlyText).Visibility = (Visibility)1;
		((UIElement)_noActiveDocumentText).Visibility = (Visibility)1;
		((UIElement)_nothingToEditText).Visibility = (Visibility)1;
		((UIElement)_propertyEditor).Visibility = (Visibility)1;
		if (_propertyEditorModel.InspectedObjects == null || _propertyEditorModel.InspectedObjects.Count() == 0)
		{
			((UIElement)_nothingToEditText).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_propertyEditor).Visibility = (Visibility)0;
		}
	}

	public void OnImportsSatisfied()
	{
		CompositionBatch batch = new CompositionBatch();
		batch.AddPart(_propertyEditorModel);
		Host.CompositionContainer.Compose(batch);
		Host.CompositionContainer.SatisfyImportsOnce(_propertyEditor);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			PropertyChangedEventArgs e2 = (PropertyChangedEventArgs)e;
			if (e2.PropertyName == "ActiveTool")
			{
				OnActiveDesignerChanged();
			}
			else if (e2.PropertyName == "EditPanel")
			{
				OnEditPanelChanged();
			}
		}
		return true;
	}

}
