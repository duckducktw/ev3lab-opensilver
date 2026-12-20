using System;
using System.Windows.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class LoopTunnelControl : UserControl, ISelectableItem, IElementPresentation
{
	private LoopTunnelEditor _editor;


	public LoopTunnelEditor Editor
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

	public LoopTunnel Tunnel => ((FrameworkElement)this).DataContext as LoopTunnel;

	public bool ShowStandardSelectionAdorner => true;

	public LoopTunnelControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Editor = new LoopTunnelEditor(Tunnel);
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
		LoopTunnelAdorner toolBar = new LoopTunnelAdorner(this);
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		floatingToolBar.ToolBar = (UIElement)(object)toolBar;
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
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		((FrameworkElement)this).DataContext = element;
		Editor = new LoopTunnelEditor(Tunnel);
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
