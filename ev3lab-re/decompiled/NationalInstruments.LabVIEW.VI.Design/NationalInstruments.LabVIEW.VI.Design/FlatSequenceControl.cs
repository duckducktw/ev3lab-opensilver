using System;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class FlatSequenceControl : UserControl, IElementPresentation, ISelectableItem
{
	private ControlAdorner _selectAdorner;

	private MultiFrameStructureResizeAdorner<FlatSequenceFrame> _resizeAdorner;

	private FlatSequenceEditor _editor;

	private bool _hardSelected;




	private FlatSequence Model => ((FrameworkElement)this).DataContext as FlatSequence;

	internal FlatSequenceEditor Editor
	{
		get
		{
			return _editor;
		}
		set
		{
			if (_editor != null)
			{
				((UIElement)(object)this).GetCommandBindings().Clear();
			}
			_editor = value;
		}
	}

	public FlatSequenceDiagram SelectedDiagram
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
					RemoveSelectAdorner();
					RemoveResizeAdorner();
				}
			}
		}
	}

	public bool ShowStandardSelectionAdorner => true;

	public FlatSequenceControl()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		InitializeComponent();
		DesigntimeCanvas.AddPreviewMouseMove((DependencyObject)(object)this, HandleMouseMove);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		((FrameworkElement)this).DataContext = element;
		Editor = new FlatSequenceEditor(Model);
		Editor.AddCommandBindings((UIElement)(object)this);
		return null;
	}

	public void InitializeElement(Element element)
	{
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
		FlatSequenceDiagram d = Model.Children.OfType<FlatSequenceDiagram>().First();
		if (e.Action == NotifyCollectionChangedAction.Remove && e.OldItems[0] == Editor.SelectedDiagram)
		{
			for (int i = 0; i < e.OldStartingIndex && i < Model.Children.Count; i++)
			{
				if (Model.Children[i] is FlatSequenceDiagram)
				{
					d = (FlatSequenceDiagram)Model.Children[i];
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

	private void RemoveSelectAdorner()
	{
		if (_selectAdorner != null)
		{
			AdornerManager.GetAdornerManager((DependencyObject)(object)this).RemoveAdorner(this, _selectAdorner);
			_selectAdorner = null;
		}
	}

	private FlatSequenceDiagram DiagramFromSource(FrameworkElement source)
	{
		FlatSequenceDiagram flatSequenceDiagram = null;
		if (Enumerable.Count(Model.NestedDiagrams) == 1)
		{
			flatSequenceDiagram = Model.NestedDiagrams.First() as FlatSequenceDiagram;
		}
		if (flatSequenceDiagram == null && source != null)
		{
			flatSequenceDiagram = source.DataContext as FlatSequenceDiagram;
		}
		return flatSequenceDiagram;
	}

	public void Deselect()
	{
		SelectedDiagram = null;
		_hardSelected = false;
	}

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
		FlatSequenceDiagram flatSequenceDiagram = DiagramFromSource(source);
		FlatSequenceFrame frameFromDiagram = GetFrameFromDiagram(flatSequenceDiagram);
		if (frameFromDiagram == null)
		{
			return;
		}
		bool flag = SelectedDiagram == flatSequenceDiagram && hardSelect == _hardSelected;
		_hardSelected = hardSelect;
		SelectedDiagram = flatSequenceDiagram;
		if (hardSelect)
		{
			if (flag && _selectAdorner != null)
			{
				_selectAdorner.Reselect();
			}
			else
			{
				RemoveSelectAdorner();
				FloatingToolBar floatingToolBar = new FloatingToolBar();
				floatingToolBar.ToolBar = (UIElement)(object)new FlatSequenceFrameAdorner(Editor, SelectedDiagram);
				_selectAdorner = new ControlAdorner((UIElement)(object)frameFromDiagram, (FrameworkElement)(object)floatingToolBar, Placement.NearMouse);
				AdornerManager.GetAdornerManager((DependencyObject)(object)this).AddActiveAdorner(this, (FrameworkElement)(object)frameFromDiagram, _selectAdorner);
			}
		}
		if (_resizeAdorner != null && (object)_resizeAdorner.AdornedElement == frameFromDiagram && hardSelect)
		{
			_resizeAdorner.UpdateToHardSelection();
			return;
		}
		RemoveResizeAdorner();
		_resizeAdorner = new MultiFrameStructureResizeAdorner<FlatSequenceFrame>(frameFromDiagram, !hardSelect);
		AdornerManager.GetAdornerManager((DependencyObject)(object)this).AddActiveAdorner(this, (FrameworkElement)(object)frameFromDiagram, _resizeAdorner);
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

	private void HandleMouseMove(object sender, MouseEventArgs e)
	{
		ProcessMouseMove(new UIPosition((FrameworkElement)(object)this, e));
	}

	internal void ProcessMouseMove(UIPosition position)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement frameworkElementAtPosition = DesignerNodeHelpers.GetFrameworkElementAtPosition((UIElement)(object)this, position.GetPosition((UIElement)(object)this), null);
		FlatSequenceDiagram flatSequenceDiagram = DiagramFromSource(frameworkElementAtPosition);
		FlatSequenceFrame frameFromDiagram = GetFrameFromDiagram(flatSequenceDiagram);
		if (frameFromDiagram == null || SelectedDiagram == null || flatSequenceDiagram == SelectedDiagram || _hardSelected)
		{
			return;
		}
		if (flatSequenceDiagram != null && frameworkElementAtPosition.Name == "_between")
		{
			int num = Model.NestedDiagrams.IndexOf(SelectedDiagram);
			int num2 = Model.NestedDiagrams.IndexOf(flatSequenceDiagram);
			if (num == num2 - 1)
			{
				return;
			}
		}
		Select(hardSelect: false, frameworkElementAtPosition, null);
	}

	internal FlatSequenceFrame GetFrameFromDiagram(Diagram d)
	{
		if (d != null)
		{
			DependencyObject val = _Frames.ItemContainerGenerator.ContainerFromItem((object)d);
			if (val != null)
			{
				return VisualTreeHelper.GetChild(val, 0) as FlatSequenceFrame;
			}
		}
		return null;
	}

	private void FlatSequenceFrame_Loaded(object sender, RoutedEventArgs e)
	{
		FrameworkElement val = (FrameworkElement)((sender is FrameworkElement) ? sender : null);
		if (val != null && val.DataContext is IList list)
		{
			val.DataContext = list[0];
		}
	}

}
