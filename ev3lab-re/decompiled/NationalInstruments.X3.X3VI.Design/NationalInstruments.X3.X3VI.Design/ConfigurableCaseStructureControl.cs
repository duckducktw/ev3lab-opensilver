using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.X3VI.Design.View.Block;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design;

public partial class ConfigurableCaseStructureControl : UserControl, ISelectableItem, IElementPresentation, IProvideTerminalVisuals
{
	public static readonly string SequenceTerminalResourceName = "SequenceTerminalVisual";






	public ConfigurableCaseStructure Model => (ConfigurableCaseStructure)ViewModel.Element;

	public CaseDiagram ActiveCase => Model.SelectedCase;

	public ConfigurableCaseStructureViewModel ViewModel => (ConfigurableCaseStructureViewModel)((FrameworkElement)this).DataContext;

	private SelectionTool SelectionTool => SelectionTool.GetSelectionTool((DependencyObject)(object)this);

	private PairedConfigurableMethodCall PairedConfigurableMethodCall => ViewModel.ConfigurableCaseStructure.PairedConfigurableMethodCall;

	public bool ShowStandardSelectionAdorner => false;

	public bool ShouldShowTerminalNames => false;

	public bool ShouldShowTerminalOptions => true;

	public ConfigurableCaseStructureControl()
	{
		InitializeComponent();
	}

	public void Deselect()
	{
		ViewModel.IsSelected = false;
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
		ResizeAdorner item = new ResizeAdorner((UIElement)(object)this, softSelect: true, ResizeDirection.All);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		if (((FrameworkElement)this).DataContext == null)
		{
			((FrameworkElement)this).DataContext = new ConfigurableCaseStructureViewModel(editControl.Host, element);
		}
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
