using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class RightShiftRegisterControl : UserControl, ISelectableItem, IElementPresentation
{

	public RightShiftRegister Model => ((FrameworkElement)this).DataContext as RightShiftRegister;

	public bool ShowStandardSelectionAdorner => true;

	public RightShiftRegisterControl()
	{
		InitializeComponent();
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.ShiftRegisterAddHistoryCommand, HandleAddHistory));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.ShiftRegisterRemoveHistoryCommand, HandleRemoveHistory, HandleCanRemoveHistory));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.ShiftRegisterConvertToTunnelsCommand, HandleConvertToTunnels, HandleCanConvertToTunnels));
	}

	private void HandleCanConvertToTunnels(object sender, CanExecuteRoutedEventArgs e)
	{
		_ = e.Parameter;
		e.CanExecute = Model.LeftShiftRegister.HistoryDepth == 1;
	}

	private void HandleCanRemoveHistory(object sender, CanExecuteRoutedEventArgs e)
	{
		_ = e.Parameter;
		e.CanExecute = Model.LeftShiftRegister.HistoryDepth > 1;
	}

	private void HandleConvertToTunnels(object sender, ExecutedRoutedEventArgs e)
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Convert to tunnels", TransactionPurpose.User);
		Model.ConvertToTunnels();
		activeTransaction.Commit();
	}

	private void HandleAddHistory(object sender, ExecutedRoutedEventArgs e)
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Add history", TransactionPurpose.User);
		Model.LeftShiftRegister.AddHistory();
		activeTransaction.Commit();
	}

	private void HandleRemoveHistory(object sender, ExecutedRoutedEventArgs e)
	{
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Remove history", TransactionPurpose.User);
		Model.LeftShiftRegister.RemoveHistory();
		activeTransaction.Commit();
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
		list.Add(new RibbonCommandInstance(VIDiagramNodeCommands.ShiftRegisterConvertToTunnelsCommand));
		dynamicButtonToolbar.ButtonItems = list;
		floatingToolBar.ToolBar = (UIElement)(object)dynamicButtonToolbar;
		ControlAdorner item = new ControlAdorner((UIElement)(object)this, (FrameworkElement)(object)floatingToolBar);
		collection.Add(item);
		return collection;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		return null;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		((FrameworkElement)this).DataContext = element;
		Point offset = new Point(-7.0, -7.0);
		if (element.Parent is ForLoop)
		{
			offset = new Point(1.0, 1.0);
		}
		DesignerNodeProperties.SetSnapToGridOffset((DependencyObject)(object)this, offset);
		return null;
	}

	public void InitializeElement(Element element)
	{
	}

}
