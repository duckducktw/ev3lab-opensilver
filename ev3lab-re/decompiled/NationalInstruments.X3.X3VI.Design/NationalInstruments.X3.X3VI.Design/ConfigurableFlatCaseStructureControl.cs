using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Divelements.SandRibbon;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.X3VI.Design.View.Block;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design;

public partial class ConfigurableFlatCaseStructureControl : UserControl, IElementPresentation, ISelectableItem, IProvideTerminalVisuals
{
	private MultiFrameStructureResizeAdorner<ConfigurableFlatCaseStructureFrame> _resizeAdorner;

	public static readonly string SequenceTerminalResourceName = "SequenceTerminalVisual";





	public ConfigurableFlatCaseStructure Model => (ConfigurableFlatCaseStructure)ViewModel.Element;

	private ConfigurableFlatCaseStructureEditor Editor { get; set; }

	public ConfigurableCaseStructureViewModel ViewModel => ((FrameworkElement)this).DataContext as ConfigurableCaseStructureViewModel;

	public NestedDiagram SelectedDiagram
	{
		get
		{
			return Editor.SelectedDiagram;
		}
		set
		{
			if (Editor.SelectedDiagram != value)
			{
				Editor.SelectedDiagram = value;
				if (value == null)
				{
					RemoveResizeAdorner();
				}
			}
		}
	}

	private SelectionTool SelectionTool => SelectionTool.GetSelectionTool((DependencyObject)(object)this);

	private PairedConfigurableMethodCall PairedConfigurableMethodCall => ViewModel.ConfigurableCaseStructure.PairedConfigurableMethodCall;

	public bool ShowStandardSelectionAdorner => false;

	public bool ShouldShowTerminalNames => false;

	public bool ShouldShowTerminalOptions => true;

	public ConfigurableFlatCaseStructureControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	private void AddButton_Activate(object sender, ActivateEventArgs e)
	{
		ViewModel.CasePickerViewModel.AddDiagram();
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		if (((FrameworkElement)this).DataContext == null)
		{
			((FrameworkElement)this).DataContext = new ConfigurableCaseStructureViewModel(editControl.Host, element);
		}
		Editor = new ConfigurableFlatCaseStructureEditor(Model);
		return (IElementViewModel)((FrameworkElement)this).DataContext;
	}

	private void ConfigurableCaseStructureBump_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateGeometry();
	}

	private void UpdateGeometry()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Expected Obj, but got Unknown
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		Rect visualRect = UIHelpers.GetVisualRect((UIElement)(object)_outerSequenceOutWiringBump, (FrameworkElement)(object)this);
		if (visualRect.Width > 0.0 && visualRect.Height > 0.0 && !double.IsNaN(((FrameworkElement)this).ActualWidth) && !double.IsNaN(((FrameworkElement)this).ActualHeight))
		{
			((FrameworkElement)_outerSequenceOutWiringBump).SizeChanged -= ConfigurableCaseStructureBump_SizeChanged;
			((FrameworkElement)this).SizeChanged -= ConfigurableCaseStructureBump_SizeChanged;
			using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("SizeAndPlaceTunnelsAndTerminals", TransactionPurpose.NonUser);
			Model.SequenceOutTerminal.Left = visualRect.Left;
			Model.SequenceOutTerminal.Width = visualRect.Width;
			Model.SequenceOutTerminal.Height = visualRect.Height;
			activeTransaction.Commit();
		}
	}

	public void InitializeElement(Element element)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected Obj, but got Unknown
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		((FrameworkElement)_outerSequenceOutWiringBump).SizeChanged += ConfigurableCaseStructureBump_SizeChanged;
		((FrameworkElement)this).SizeChanged += ConfigurableCaseStructureBump_SizeChanged;
		UpdateGeometry();
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		Editor.ChildrenCollectionChanged -= HandleEditor_CollectionChanged;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Editor.ChildrenCollectionChanged += HandleEditor_CollectionChanged;
	}

	private void HandleEditor_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (Editor.SelectedDiagram == null || Model.Children.Contains(Editor.SelectedDiagram))
		{
			return;
		}
		ConfigurableCaseDiagram d = Model.Children.OfType<ConfigurableCaseDiagram>().First();
		if (e.Action == NotifyCollectionChangedAction.Remove && e.OldItems[0] == Editor.SelectedDiagram)
		{
			for (int i = 0; i < e.OldStartingIndex && i < Model.Children.Count; i++)
			{
				if (Model.Children[i] is ConfigurableCaseDiagram)
				{
					d = (ConfigurableCaseDiagram)Model.Children[i];
				}
			}
		}
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)this);
		if (selectionTool != null)
		{
			FrameworkElement source = (FrameworkElement)(object)GetFrameFromDiagram(d);
			if (source == null)
			{
				source = (FrameworkElement)(object)this;
			}
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				selectionTool.SelectItem(source, deselectOthers: false);
			}));
		}
	}

	private void RemoveResizeAdorner()
	{
		if (_resizeAdorner != null)
		{
			AdornerManager.GetAdornerManager((DependencyObject)(object)this).RemoveAdorner(this, _resizeAdorner);
			_resizeAdorner = null;
		}
	}

	private NestedDiagram DiagramFromSource(FrameworkElement source)
	{
		NestedDiagram nestedDiagram = null;
		if (Enumerable.Count(Model.NestedDiagrams) == 1)
		{
			nestedDiagram = Model.NestedDiagrams.First();
		}
		if (nestedDiagram == null && source != null)
		{
			nestedDiagram = ((!(source.DataContext is CasePickerItemViewModel)) ? (source.DataContext as CaseDiagram) : ((CasePickerItemViewModel)source.DataContext).Model);
		}
		return nestedDiagram;
	}

	public void Deselect()
	{
		ViewModel.IsSelected = false;
		SelectedDiagram = null;
		if (SelectionTool != null && SelectionTool.SelectedElements.Contains(PairedConfigurableMethodCall))
		{
			SelectionTool.DeselectItem((Element)PairedConfigurableMethodCall);
		}
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
		if (hardSelect)
		{
			ViewModel.IsSelected = true;
			if (!SelectionTool.SelectedElements.Contains(PairedConfigurableMethodCall))
			{
				SelectionTool.SelectItem((Element)PairedConfigurableMethodCall, false);
			}
		}
		NestedDiagram nestedDiagram = DiagramFromSource(source);
		ConfigurableFlatCaseStructureFrame frameFromDiagram = GetFrameFromDiagram(nestedDiagram);
		if (frameFromDiagram != null)
		{
			SelectedDiagram = nestedDiagram;
			if (_resizeAdorner != null && (object)_resizeAdorner.AdornedElement == frameFromDiagram && hardSelect)
			{
				_resizeAdorner.UpdateToHardSelection();
				return;
			}
			RemoveResizeAdorner();
			_resizeAdorner = new MultiFrameStructureResizeAdorner<ConfigurableFlatCaseStructureFrame>(frameFromDiagram, !hardSelect);
			AdornerManager.GetAdornerManager((DependencyObject)(object)this).AddActiveAdorner(this, (FrameworkElement)(object)frameFromDiagram, _resizeAdorner);
		}
	}

	public FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	public Collection<Adorner> GetHardSelectAdorners()
	{
		return null;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		return null;
	}

	private ConfigurableFlatCaseStructureFrame GetFrameFromDiagram(Diagram d)
	{
		if (d != null)
		{
			CasePickerItemViewModel casePickerItemViewModel = ViewModel.CasePickerViewModel.Items.Where((CasePickerItemViewModel t) => t.Model == d).First();
			DependencyObject val = _Frames.ItemContainerGenerator.ContainerFromItem((object)casePickerItemViewModel);
			if (val != null)
			{
				return VisualTreeHelper.GetChild(val, 0) as ConfigurableFlatCaseStructureFrame;
			}
		}
		return null;
	}

	public FrameworkElement CreateTerminalVisual(Terminal terminal)
	{
		if (terminal.Parent == Model)
		{
			TerminalWiringControl terminalWiringControl = null;
			object obj = ((FrameworkElement)(object)this).TryFindResource(SequenceTerminalResourceName);
			DataTemplate val = (DataTemplate)((obj is DataTemplate) ? obj : null);
			if (val != null)
			{
				terminalWiringControl = (TerminalWiringControl)(object)val.LoadContent();
			}
			if (terminal == Model.SequenceOutTerminal)
			{
				terminalWiringControl.OverrideTerminalSizing((FrameworkElement)(object)_outerSequenceOutWiringBump.WireableRegion);
			}
			return (FrameworkElement)(object)terminalWiringControl;
		}
		return null;
	}

}
