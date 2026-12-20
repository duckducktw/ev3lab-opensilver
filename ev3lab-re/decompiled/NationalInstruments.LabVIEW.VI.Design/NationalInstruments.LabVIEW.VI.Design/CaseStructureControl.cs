using System;
using System.Windows.Input;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.CoreRuntime;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class CaseStructureControl : UserControl, ISelectableItem, IElementPresentation, ISearchablePresentation, ITextEditable
{
	private BindingHelper _activeChildBinding;








	private bool InTextEdit { get; set; }

	public CaseStructure Model => ((FrameworkElement)this).DataContext as CaseStructure;

	public CaseDiagram ActiveCase => Model.SelectedCase;

	public CaseStructureEditor Editor { get; private set; }

	public bool ShowStandardSelectionAdorner => true;

	public CaseStructureControl()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Expected Obj, but got Unknown
		InitializeComponent();
		_activeChildBinding = new BindingHelper();
		_activeChildBinding.PropertyChanged += ActiveChildBinding_PropertyChanged;
		((FrameworkElement)this).Loaded += CaseStructureControl_Loaded;
		((FrameworkElement)this).SizeChanged += HandleSizeChanged;
		((FrameworkElement)_userSelector).SizeChanged += HandleSelectorSizeChanged;
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	private void CaseStructureControl_Loaded(object sender, RoutedEventArgs e)
	{
		UpdatePattern();
	}

	public void Deselect()
	{
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
	}

	public FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	public Collection<Adorner> GetHardSelectAdorners()
	{
		Collection<Adorner> collection = new Collection<Adorner>();
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		DynamicButtonToolbar dynamicButtonToolbar = new DynamicButtonToolbar();
		floatingToolBar.Orientation = (Orientation)1;
		dynamicButtonToolbar.Orientation = (Orientation)1;
		List<RibbonCommandInstance> list = new List<RibbonCommandInstance>();
		list.Add(new RibbonCommandInstance(VIDiagramNodeCommands.CaseAddCaseBeforeCommand));
		list.Add(new RibbonCommandInstance(VIDiagramNodeCommands.CaseAddCaseAfterCommand));
		list.Add(new RibbonCommandInstance(VIDiagramNodeCommands.CaseDuplicateCaseCommand));
		list.Add(new RibbonCommandInstance(VIDiagramNodeCommands.CaseDeleteCaseCommand));
		dynamicButtonToolbar.ButtonItems = list;
		floatingToolBar.ToolBar = (UIElement)(object)dynamicButtonToolbar;
		ControlAdorner controlAdorner = new ControlAdorner((UIElement)(object)this, (FrameworkElement)(object)floatingToolBar, Placement.NearMouse);
		collection.Add(controlAdorner);
		Editor.AddCommandBindings((UIElement)(object)controlAdorner);
		return collection;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		ResizeAdorner item = new ResizeAdorner((UIElement)(object)this, softSelect: true, ResizeDirection.All);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		CaseStructure caseStructure = element as CaseStructure;
		((FrameworkElement)this).DataContext = element;
		Editor = new CaseStructureEditor(caseStructure);
		Binding val = new Binding("SelectedCase");
		((FrameworkElement)Diagram).SetBinding(FrameworkElement.DataContextProperty, val);
		((FrameworkElement)BorderNodeDiagram).DataContext = caseStructure;
		return null;
	}

	public void InitializeElement(Element element)
	{
	}

	private void TransactionManager_TransactionEnded(object sender, TransactionEventArgs e)
	{
		if (InTextEdit && Model.TransactionManager != null)
		{
			InTextEdit = false;
			UpdatePattern();
		}
	}

	private void ActiveChildBinding_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Pattern")
		{
			UpdatePattern();
		}
	}

	private void CaseBinding_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedCase")
		{
			_activeChildBinding.Value = ActiveCase;
			UpdatePattern();
		}
	}

	private void HandleSizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateSelectorBounds();
	}

	private void HandleSelectorSizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateSelectorBounds();
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		Model.PropertyChanged -= CaseBinding_PropertyChanged;
		_activeChildBinding.Value = null;
		if (Model.TransactionManager != null)
		{
			Model.TransactionManager.TransactionEnded -= TransactionManager_TransactionEnded;
		}
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Model.PropertyChanged += CaseBinding_PropertyChanged;
		_activeChildBinding.Value = Model.SelectedCase;
		if (Model.TransactionManager != null)
		{
			UpdatePattern();
			Model.TransactionManager.TransactionEnded += TransactionManager_TransactionEnded;
		}
	}

	private void UpdateSelectorBounds()
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		Rect userSelectorRect = new Rect(((UIElement)(object)_userSelector).TranslatePoint(default, (UIElement)(object)this), new Size(((FrameworkElement)_userSelector).ActualWidth, ((FrameworkElement)_userSelector).ActualHeight));
		Model.UserSelectorRect = userSelectorRect;
	}

	private void UpdatePattern()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected Obj, but got Unknown
		if (Model.TransactionManager == null || InTextEdit)
		{
			return;
		}
		((PresentationFrameworkCollection<Inline>)(object)_caseText.Inlines).Clear();
		InTextEdit = false;
		IDataType dataType = Model.Selector.PrimaryOuterTerminal.DataType;
		bool flag = true;
		foreach (DataRange range in ActiveCase.Ranges)
		{
			if (!flag)
			{
				Run val = new Run();
				val.Text = ", ";
				((PresentationFrameworkCollection<Inline>)(object)_caseText.Inlines).Add((Inline)(object)val);
			}
			flag = false;
			Run val2 = new Run();
			string text = ActiveCase.RangeToString(range);
			val2.Text = text;
			if (range.DataType != dataType && (dataType != BuiltinDataType.FromType(typeof(Error)) || range.DataType != BuiltinDataType.Boolean))
			{
				((TextElement)val2).Foreground = (Brush)(object)Brushes.Red;
			}
			((PresentationFrameworkCollection<Inline>)(object)_caseText.Inlines).Add((Inline)(object)val2);
		}
		if (ActiveCase == Model.DefaultCase && dataType != BuiltinDataType.Boolean)
		{
			string text2 = string.Empty;
			if (!flag)
			{
				text2 = ", ";
			}
			text2 += "Default";
			Run val3 = new Run();
			val3.Text = text2;
			((PresentationFrameworkCollection<Inline>)(object)_caseText.Inlines).Add((Inline)(object)val3);
		}
	}

	internal void FocusText()
	{
		TextTool.GetTextTool((DependencyObject)(object)this)?.EditText((FrameworkElement)(object)_caseText);
	}

	public virtual bool EditsModelElement(Element modelElement)
	{
		return Model.IsAncestorOf(modelElement);
	}

	public void FindFrameworkElementForModelElement(Element modelElement, bool select, bool clearSelectionFirst, bool highlight, Action<FrameworkElement> findComplete)
	{
		DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
		if (designer != null)
		{
			foreach (NestedDiagram nestedDiagram in Model.NestedDiagrams)
			{
				if (nestedDiagram.GetDescendantsBreadthFirst(null).Contains(modelElement))
				{
					Model.SelectedCase = nestedDiagram as CaseDiagram;
					((UIElement)this).UpdateLayout();
					break;
				}
			}
		}
		findComplete?.Invoke(designer.TryGetVisualForModel(modelElement));
	}

	public bool CanEditText(FrameworkElement source)
	{
		if ((object)source != _caseText)
		{
			return ((DependencyObject)(object)_caseText).IsAncestorOf((DependencyObject)(object)source);
		}
		return true;
	}

	private void StartEdit()
	{
		((PresentationFrameworkCollection<Inline>)(object)_caseText.Inlines).Clear();
		InTextEdit = true;
	}

	public FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate)
	{
		if (navigate == TextEditorNavigation.StartEditFromKey)
		{
			StartEdit();
			return (FrameworkElement)(object)_caseText;
		}
		return null;
	}

	public FrameworkElement EditText(FrameworkElement source)
	{
		StartEdit();
		return (FrameworkElement)(object)_caseText;
	}

	public void CustomizeTextBox(TextBox box)
	{
	}

	public void FinishEdit(FrameworkElement source)
	{
		InTextEdit = false;
		UpdatePattern();
	}

	public string GetText(FrameworkElement source)
	{
		return Model.SelectedCase.Pattern;
	}

	public void SetText(FrameworkElement source, string value)
	{
		Model.SelectedCase.Pattern = value;
	}

	private void HandleNextCase(object sender, RoutedEventArgs e)
	{
		Editor.ViewNextCase();
	}

	private void HandlePreviousCase(object sender, RoutedEventArgs e)
	{
		Editor.ViewPreviousCase();
	}

}
