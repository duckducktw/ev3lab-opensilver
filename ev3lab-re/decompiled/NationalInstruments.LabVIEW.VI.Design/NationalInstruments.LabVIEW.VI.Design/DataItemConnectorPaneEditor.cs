using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class DataItemConnectorPaneEditor : UserControl
{



	private DataItemEditor Editor => ((FrameworkElement)this).DataContext as DataItemEditor;

	public DataItemConnectorPaneEditor()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Expected Obj, but got Unknown
		InitializeComponent();
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataItemNotConnectedCommand, HandleDisconnect, HandleCanDisconnect));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.DataItemConnectedCommand, HandleConnect, HandleCanConnect));
		((FrameworkElement)this).Loaded += HandleLoaded;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		if (Editor != null)
		{
			((ToggleButton)_connected).IsChecked = !Editor.IsDisconnected;
		}
	}

	public DataItemConnectorPaneEditor(DataItemEditor editor)
		: this()
	{
		((FrameworkElement)this).DataContext = editor;
	}

	private void HandleHyperlinkButton_Click(object sender, RoutedEventArgs e)
	{
		DocumentEditSite.GetEditSite((DependencyObject)(object)this)?.SwitchToEditor(typeof(VIIconEditorControl));
	}

	private void HandleDisconnect(object sender, ExecutedRoutedEventArgs e)
	{
		Editor.HandleDisconnect(sender, e);
	}

	private void HandleCanDisconnect(object sender, CanExecuteRoutedEventArgs e)
	{
		if (Editor == null)
		{
			e.CanExecute = false;
		}
		else
		{
			Editor.HandleCanDisconnect(sender, e);
		}
	}

	private void HandleConnect(object sender, ExecutedRoutedEventArgs e)
	{
		Editor.HandleConnect(sender, e);
	}

	private void HandleCanConnect(object sender, CanExecuteRoutedEventArgs e)
	{
		if (Editor == null)
		{
			e.CanExecute = false;
		}
		else
		{
			Editor.HandleCanConnect(sender, e);
		}
	}

	private void CheckBox_Checked(object sender, RoutedEventArgs e)
	{
		VIDiagramNodeCommands.DataItemConnectedCommand.Execute(null, null);
	}

	private void CheckBox_Unchecked(object sender, RoutedEventArgs e)
	{
		VIDiagramNodeCommands.DataItemNotConnectedCommand.Execute(null, null);
	}

}
