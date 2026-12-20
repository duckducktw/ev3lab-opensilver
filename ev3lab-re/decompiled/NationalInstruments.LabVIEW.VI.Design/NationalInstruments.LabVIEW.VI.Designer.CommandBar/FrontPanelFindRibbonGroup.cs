using System;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Divelements.SandRibbon;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Designer.CommandBar;

public partial class FrontPanelFindRibbonGroup : NationalInstruments.ShellControls.Ribbon.RibbonGroup
{
	public static readonly RibbonCommand FindTerminalsCommand = DocumentCommands.CreateRibbonCommand("Find Terminal(s)", typeof(DataAccessorControl), "Designer/Resources/FindTerminals_32x32.png", "Designer/Resources/FindTerminals_16x16.png");

	public static readonly RibbonCommand FindDataItemCommand = DocumentCommands.CreateRibbonCommand("Find Data Item", typeof(DataAccessorControl), "Designer/Resources/BlockDiagram/find_data_item16.png", "Designer/Resources/BlockDiagram/find_data_item16.png");

	private FrameworkElement _element;




	public FrameworkElement Visual
	{
		get
		{
			object dataContext = ((FrameworkElement)this).DataContext;
			return (FrameworkElement)((dataContext is FrameworkElement) ? dataContext : null);
		}
	}

	public XamlElement Proxy { get; private set; }

	public DataItem DefaultDataItem { get; private set; }

	public FrontPanelFindRibbonGroup()
	{
		InitializeComponent();
		_findTerminalsList.Command = FindTerminalsCommand;
		_findTerminals.Command = FindTerminalsCommand;
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(FindTerminalsCommand, OnFindTerminals, OnCanFindTerminals));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(FindDataItemCommand, OnFindDataItem, OnCanFindDataItem));
	}

	public void Initialize(FrameworkElement element)
	{
		_element = element;
		((FrameworkElement)this).DataContext = _element;
		Proxy = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_element) as XamlElement;
		DefaultDataItem = Proxy.GetDefaultPropertyDataItem();
		SetupFind();
	}

	private void SetupFind()
	{
		if (DefaultDataItem != null && Proxy.BoundProperties().Count() == 1)
		{
			((UIElement)_findTerminalsList).Visibility = (Visibility)1;
			((UIElement)_findTerminals).Visibility = (Visibility)0;
			return;
		}
		((UIElement)_findTerminals).Visibility = (Visibility)1;
		((UIElement)_findTerminalsList).Visibility = (Visibility)0;
		((PresentationFrameworkCollection<object>)(object)_findTerminalsList.Items).Clear();
		VirtualInstrument virtualInstrument = VirtualInstrument.GetVirtualInstrument(Proxy);
		if (virtualInstrument == null)
		{
			throw new InvalidOperationException("Cannot show ribbon group for control not in a vi.");
		}
		foreach (DataItemBinding item in from val in Proxy.BoundProperties()
			orderby val.Property.Name
			select val)
		{
			RibbonMenuItem ribbonMenuItem = new RibbonMenuItem();
			string name = item.Property.Name;
			ribbonMenuItem.Text = name;
			ribbonMenuItem.Activate += HandleFindSpecificTerminal;
			((FrameworkElement)ribbonMenuItem).DataContext = Proxy.GetDataItemForBoundProperty(item.Property);
			((PresentationFrameworkCollection<object>)(object)_findTerminalsList.Items).Add((object)ribbonMenuItem);
		}
	}

	public void FindSpecificTerminal(object sender)
	{
		RibbonMenuItem ribbonMenuItem = sender as RibbonMenuItem;
		DataItemEditor dataItemEditor = new DataItemEditor(((FrameworkElement)ribbonMenuItem).DataContext as DataItem);
		dataItemEditor.FindTerminals((FrameworkElement)(object)this);
	}

	private void HandleFindSpecificTerminal(object sender, ActivateEventArgs e)
	{
		FindSpecificTerminal(sender);
	}

	private void OnFindTerminals(object sender, ExecutedRoutedEventArgs e)
	{
		if (sender != _findTerminalsList)
		{
			DataItemEditor dataItemEditor = new DataItemEditor(DefaultDataItem);
			dataItemEditor.FindTerminals((FrameworkElement)(object)this);
		}
	}

	private void OnFindDataItem(object sender, ExecutedRoutedEventArgs e)
	{
		DataItemEditor dataItemEditor = new DataItemEditor(DefaultDataItem);
		dataItemEditor.FindDataItem((FrameworkElement)(object)this);
	}

	private void OnCanFindTerminals(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = DefaultDataItem != null || (VirtualInstrument.GetVirtualInstrument(Proxy) != null && Proxy.BoundProperties().Any());
	}

	private void OnCanFindDataItem(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = DefaultDataItem != null;
	}

}
