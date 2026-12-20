using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.Core.Restricted;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ArrayConstantControl : Control, IElementPresentation, ISelectableItem, ITextEditable
{
	private string _currentText = string.Empty;

	private ArrayConstantViewModel _viewModel;

	private ControlAdorner _textEditAdorner;

	private ItemsControl ItemsControl { get; set; }

	private Grid Root { get; set; }

	public bool ShowStandardSelectionAdorner => true;

	public ArrayConstantControl()
	{
		((FrameworkElement)this).MinWidth = 14.0;
		((FrameworkElement)this).MinHeight = 14.0;
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.ArrayConstantDeleteElement, HandleDeleteElement));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.ArrayConstantInsertAfterElement, HandleInsertElementAfter));
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(VIDiagramNodeCommands.ArrayConstantInsertBeforeElement, HandleInsertElementBefore));
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		ItemsControl = (ItemsControl)base.GetTemplateChild("_itemsControl");
		Root = (Grid)base.GetTemplateChild("_root");
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		base.MeasureOverride(availableSize);
		return DesignerSurfaceProperties.RoundToGrid((DependencyObject)(object)this, ((UIElement)Root).DesiredSize, 1);
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		_viewModel = new ArrayConstantViewModel(element);
		((FrameworkElement)this).DataContext = _viewModel;
		return _viewModel;
	}

	public void InitializeElement(Element element)
	{
	}

	private void CreateTextEditingAdorner(FrameworkElement source)
	{
		TextBlock val = (TextBlock)(object)((source is TextBlock) ? source : null);
		if (val == null)
		{
			val = VisualTreeWalker.FindVisualChild<TextBlock>((DependencyObject)(object)this);
		}
		if (val != null)
		{
			FloatingToolBar floatingToolBar = new FloatingToolBar();
			floatingToolBar.ToolBar = (UIElement)(object)new ArrayConstantAdorner();
			floatingToolBar.Orientation = (Orientation)0;
			_textEditAdorner = new ControlAdorner((UIElement)(object)val, (FrameworkElement)(object)floatingToolBar, Placement.LeftOfCenterLeft);
			AdornerLayer.GetAdornerLayer((UIElement)(object)this)?.Add(_textEditAdorner);
		}
	}

	public bool CanEditText(FrameworkElement source)
	{
		if ((object)source != this && (object)ItemsControl != source)
		{
			return ((DependencyObject)(object)ItemsControl).IsAncestorOf((DependencyObject)(object)source);
		}
		return true;
	}

	public FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate)
	{
		return null;
	}

	public FrameworkElement EditText(FrameworkElement source)
	{
		int index = GetIndex(source);
		if (index >= 0 && index < _viewModel.VisibleArrayElements.Count())
		{
			_currentText = _viewModel.VisibleArrayElements.ElementAt(index).TextToDisplay;
		}
		else if (_viewModel.VisibleArrayElements.Any())
		{
			_currentText = _viewModel.VisibleArrayElements.First().TextToDisplay;
		}
		else
		{
			_currentText = string.Empty;
		}
		CreateTextEditingAdorner(source);
		return source;
	}

	public void CustomizeTextBox(TextBox box)
	{
	}

	public void FinishEdit(FrameworkElement source)
	{
		int index = GetIndex(source);
		if (index >= 0 && index < _viewModel.VisibleArrayElements.Count())
		{
			_viewModel.ConvertStringAndSetValue(_currentText, index);
		}
		if (_textEditAdorner != null)
		{
			AdornerLayer.GetAdornerLayer((UIElement)(object)_textEditAdorner)?.Remove(_textEditAdorner);
		}
	}

	public string GetText(FrameworkElement source)
	{
		return _currentText;
	}

	public void SetText(FrameworkElement source, string value)
	{
		_currentText = value;
	}

	public void Deselect()
	{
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

	public void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
	}

	public int GetIndex(FrameworkElement source)
	{
		for (int i = 0; i < ((PresentationFrameworkCollection<object>)(object)ItemsControl.Items).Count; i++)
		{
			DependencyObject val = ItemsControl.ItemContainerGenerator.ContainerFromIndex(i);
			FrameworkElement val2 = (FrameworkElement)(object)((val is FrameworkElement) ? val : null);
			if (val2 != null && (val2 == source || ((DependencyObject)(object)val2).IsAncestorOf((DependencyObject)(object)source)))
			{
				return i;
			}
		}
		return -1;
	}

	private void HandleDeleteElement(object sender, ExecutedRoutedEventArgs args)
	{
		UIElement adornedElement = _textEditAdorner.AdornedElement;
		DeleteElement(GetIndex((FrameworkElement)(object)((adornedElement is TextBlock) ? adornedElement : null)));
	}

	private void HandleInsertElementAfter(object sender, ExecutedRoutedEventArgs args)
	{
		UIElement adornedElement = _textEditAdorner.AdornedElement;
		InsertElementBeforeOrAfter(GetIndex((FrameworkElement)(object)((adornedElement is TextBlock) ? adornedElement : null)), insertAfter: true);
	}

	private void HandleInsertElementBefore(object sender, ExecutedRoutedEventArgs args)
	{
		UIElement adornedElement = _textEditAdorner.AdornedElement;
		InsertElementBeforeOrAfter(GetIndex((FrameworkElement)(object)((adornedElement is TextBlock) ? adornedElement : null)), insertAfter: false);
	}

	public void InsertElementBeforeOrAfter(int index, bool insertAfter)
	{
		if (insertAfter)
		{
			index++;
		}
		_viewModel.Model.TransactionManager.CommitAsyncTransactions();
		index = Math.Min(index, _viewModel.ArrayLength);
		_viewModel.AddElement(index);
	}

	public void DeleteElement(int index)
	{
		_viewModel.DeleteElement(index);
	}
}
