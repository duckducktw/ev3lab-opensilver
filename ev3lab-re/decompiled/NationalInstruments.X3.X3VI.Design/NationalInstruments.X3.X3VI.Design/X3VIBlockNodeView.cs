using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.Composition;
using NationalInstruments.ContextHelp;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.X3VI.Design.View.Block;
using NationalInstruments.X3.X3VI.Design.ViewModel.Block;

namespace NationalInstruments.X3.X3VI.Design;

public sealed class X3VIBlockNodeView : BlockNodeView, IElementPresentation, IProvideTerminalVisuals, ISelectableItem, ISelectableChildItem, IWeakEventListener
{
	private bool _needsVisualUpdate;

	public static readonly string ConfigurableMethodCallTerminalResourceName = "ConfigurableMethodCallTerminalVisual";

	public MEFPerformanceCache MEFPerformanceCache { get; set; }

	public IClient Client { get; set; }

	public ICompositionHost Host { get; set; }

	public BlockNodeViewModel ViewModel => (BlockNodeViewModel)((FrameworkElement)this).DataContext;

	public bool ShouldShowTerminalNames => false;

	public bool ShouldShowTerminalOptions => false;

	private SelectionTool SelectionTool => SelectionTool.GetSelectionTool((DependencyObject)(object)this);

	private bool IsSlave => ViewModel.Model is PairedConfigurableMethodCall;

	private ConfigurableCaseStructure PairedConfigurableCaseStructure
	{
		get
		{
			if (!IsSlave)
			{
				return null;
			}
			return ((PairedConfigurableMethodCall)ViewModel.Model).PairedStructure;
		}
	}

	private bool IsChild => ViewModel.Model is BuiltInConfigurableMethodCall;

	private ConfigurableWhileLoop OwningConfigurableWhileLoop
	{
		get
		{
			if (!IsChild)
			{
				return null;
			}
			return (ConfigurableWhileLoop)((BuiltInConfigurableMethodCall)ViewModel.Model).StructureBuiltInHelper.Structure;
		}
	}

	public bool ShowStandardSelectionAdorner => false;

	public Element SelectableParentElement => OwningConfigurableWhileLoop;

	private void InitializeFromMEFPerformanceCache(MEFPerformanceCache mefPerformanceCache)
	{
		MEFPerformanceCache = mefPerformanceCache;
		Client = MEFPerformanceCache.Client;
		Host = MEFPerformanceCache.Host;
	}

	public override void OnApplyTemplate()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		((FrameworkElement)BlockGrid).SizeChanged += BlockNodeView_SizeChanged;
		UpdateGeometry();
		((FrameworkElement)TerminalListElement).LayoutUpdated += TerminalListElement_LayoutUpdated;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		if (MEFPerformanceCache == null)
		{
			MEFPerformanceCache exportedValue = editControl.Host.GetExportedValue<MEFPerformanceCache>();
			InitializeFromMEFPerformanceCache(exportedValue);
		}
		if (((FrameworkElement)this).DataContext == null)
		{
			((FrameworkElement)this).DataContext = new BlockNodeViewModel(MEFPerformanceCache, (ConfigurableMethodCall)element);
		}
		PropertyChangedEventManager.AddListener(ViewModel, this, string.Empty);
		PropertyChangedEventManager.AddListener(ViewModel, this, "Terminals");
		RefreshContextHelp();
		return (IElementViewModel)((FrameworkElement)this).DataContext;
	}

	private void TerminalListElement_LayoutUpdated(object sender, EventArgs e)
	{
		if (_needsVisualUpdate)
		{
			_needsVisualUpdate = false;
			UpdateGeometry();
		}
	}

	private void RefreshContextHelp()
	{
		AttachedProperties.SetHelpId((DependencyObject)(object)this, ViewModel.BlockHelpId);
	}

	public bool ReceiveWeakEvent(Type managerType, object sender, EventArgs e)
	{
		if ((object)managerType == typeof(PropertyChangedEventManager))
		{
			string propertyName = ((PropertyChangedEventArgs)e).PropertyName;
			if (sender == ViewModel)
			{
				if (propertyName == "Terminals")
				{
					_needsVisualUpdate = true;
				}
				else if (propertyName == "BlockDefinition")
				{
					RefreshContextHelp();
				}
				return true;
			}
		}
		return true;
	}

	private void BlockNodeView_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		UpdateGeometry();
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "Idon'twantthisonanyDependencyObject")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public void GetTerminalControls(UIElement parent, ref List<BlockTerminalDockView> items)
	{
		int childrenCount = VisualTreeHelper.GetChildrenCount((DependencyObject)(object)parent);
		if (childrenCount <= 0)
		{
			return;
		}
		for (int i = 0; i < childrenCount; i++)
		{
			DependencyObject child = VisualTreeHelper.GetChild((DependencyObject)(object)parent, i);
			UIElement val = (UIElement)(object)((child is UIElement) ? child : null);
			if (val is BlockTerminalDockView)
			{
				items.Add((BlockTerminalDockView)(object)val);
			}
			GetTerminalControls(val, ref items);
		}
	}

	private void UpdateGeometry()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<Terminal, Rect> dictionary = new Dictionary<Terminal, Rect>();
		if (TerminalListElement != null)
		{
			List<BlockTerminalDockView> items = new List<BlockTerminalDockView>();
			GetTerminalControls((UIElement)(object)TerminalListElement, ref items);
			foreach (BlockTerminalDockView item in items)
			{
				Rect value = default;
				if (item.ViewModel != null && !item.ViewModel.Hidden)
				{
					value = UIHelpers.GetVisualRect((UIElement)(object)item.ValueVisualElement, (FrameworkElement)(object)BlockGrid);
				}
				dictionary[item.ViewModel.Model] = value;
			}
		}
		Rect? sequenceInTerminal = null;
		Rect? sequenceOutTerminal = null;
		if (SeqInputVisual != null)
		{
			sequenceInTerminal = (ViewModel.HideSequenceIn ? (Rect?)null : (Rect?)UIHelpers.GetVisualRect((UIElement)(object)SeqInputVisual, (FrameworkElement)(object)BlockGrid));
		}
		if (SeqOutputVisual != null)
		{
			sequenceOutTerminal = (ViewModel.HideSequenceOut ? (Rect?)null : (Rect?)UIHelpers.GetVisualRect((UIElement)(object)SeqOutputVisual, (FrameworkElement)(object)BlockGrid));
		}
		((BlockNodeViewModel)((FrameworkElement)this).DataContext).UpdateLayout(((FrameworkElement)BlockGrid).ActualWidth, ((FrameworkElement)BlockGrid).ActualHeight, dictionary, sequenceInTerminal, sequenceOutTerminal);
	}

	public void InitializeElement(Element element)
	{
		DesignerNodeProperties.SetModelElement((DependencyObject)(object)this, element);
	}

	public FrameworkElement CreateTerminalVisual(Terminal terminal)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		TerminalWiringControl terminalWiringControl = null;
		object obj = ((FrameworkElement)(object)this).TryFindResource(ConfigurableMethodCallTerminalResourceName);
		DataTemplate val = (DataTemplate)((obj is DataTemplate) ? obj : null);
		if (val != null)
		{
			terminalWiringControl = (TerminalWiringControl)(object)val.LoadContent();
		}
		if (terminal == ViewModel.Model.SequenceOutTerminal)
		{
			terminalWiringControl.OverrideTerminalSizing((FrameworkElement)(object)SeqOutputVisual.WireableRegion);
		}
		if (terminal is NodeTerminal { Bounds: var bounds } nodeTerminal && bounds.Width == 0.0)
		{
			Rect bounds2 = nodeTerminal.Bounds;
			if (bounds2.Height == 0.0)
			{
				((UIElement)terminalWiringControl.entireVisualGrid).Visibility = (Visibility)1;
			}
		}
		return (FrameworkElement)(object)terminalWiringControl;
	}

	public void Deselect()
	{
		ViewModel.IsSelected = false;
		if (IsSlave && SelectionTool != null && SelectionTool.SelectedElements.Contains(PairedConfigurableCaseStructure))
		{
			SelectionTool.DeselectItem((Element)PairedConfigurableCaseStructure);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public Adorner GetShowsSelectionAdorner()
	{
		return null;
	}

	public Collection<Adorner> GetHardSelectAdorners()
	{
		return null;
	}

	public FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		return null;
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
		if (hardSelect)
		{
			ViewModel.IsSelected = true;
			if (IsSlave && !SelectionTool.SelectedElements.Contains(PairedConfigurableCaseStructure))
			{
				SelectionTool.SelectItem((Element)PairedConfigurableCaseStructure, false);
			}
		}
	}
}
