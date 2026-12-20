using System;
using System.Windows.Input;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class ForLoopControl : UserControl, ISelectableItem
{
	private ForLoopEditor _editor;




	public ForLoop Model => ((FrameworkElement)this).DataContext as ForLoop;

	public ForLoopEditor Editor
	{
		get
		{
			return _editor;
		}
		private set
		{
			if (Editor != null)
			{
				((UIElement)(object)this).GetCommandBindings().Clear();
			}
			_editor = value;
			if (Editor != null)
			{
				Editor.AddCommandBindings((UIElement)(object)this);
			}
		}
	}

	public bool ShowStandardSelectionAdorner => true;

	public ForLoopControl()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		InitializeComponent();
		UIHelpers.SetClipToBounds((DependencyObject)(object)_diagram, clipToBounds: true);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Editor = new ForLoopEditor(Model);
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		Editor = null;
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
		list.Add(new RibbonCommandInstance(VIDiagramNodeCommands.LoopAddShiftRegisterCommand));
		dynamicButtonToolbar.ButtonItems = list;
		floatingToolBar.ToolBar = (UIElement)(object)dynamicButtonToolbar;
		ControlAdorner item = new ControlAdorner((UIElement)(object)this, (FrameworkElement)(object)floatingToolBar, Placement.NearMouse);
		collection.Add(item);
		return collection;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		ResizeAdorner item = new ResizeAdorner((UIElement)(object)this, softSelect: true, ResizeDirection.All);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
	}

}
