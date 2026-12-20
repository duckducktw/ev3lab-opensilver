using System;
using System.Windows.Input;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Designer.CommandBar;

public partial class FrontPanelIORibbonGroup : RibbonGroup
{
	private DataItemEditor _dataItemEditor;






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

	private DataItemEditor DefaultDataItemEditor
	{
		get
		{
			return _dataItemEditor;
		}
		set
		{
			_dataItemEditor = value;
			((FrameworkElement)_connectorPane).DataContext = value;
		}
	}

	public FrontPanelIORibbonGroup()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataItemConnectorPaneCommand, CommandHelpers.HandleNoop));
		_connectorPane.Command = VIDiagramNodeCommands.DataItemConnectorPaneCommand;
		_switchControlToIndicator.Command = FrontPanelHelpers.SwitchControlToIndicatorCommand;
		_switchIndicatorToControl.Command = FrontPanelHelpers.SwitchIndicatorToControlCommand;
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		DefaultDataItemEditor = null;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		if (VisualTreeHelper.GetParent((DependencyObject)(object)this) != null)
		{
			SetupConnectorPane();
		}
	}

	public void Initialize(DependencyObject element)
	{
		((FrameworkElement)this).DataContext = element;
		Proxy = DesignerNodeHelpers.GetModelForVisual(element) as XamlElement;
		DefaultDataItem = Proxy.GetDefaultPropertyDataItem();
		SetupConnectorPane();
	}

	private void SetupConnectorPane()
	{
		if (DefaultDataItem != null)
		{
			DefaultDataItemEditor = new DataItemEditor(DefaultDataItem);
		}
		else
		{
			((Control)_connectorPane).IsEnabled = false;
		}
	}

}
