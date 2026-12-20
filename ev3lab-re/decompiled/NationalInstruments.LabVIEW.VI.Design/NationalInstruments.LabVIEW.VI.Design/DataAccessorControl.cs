using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Shapes;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.LabVIEW.VI.ViewModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class DataAccessorControl : UserControl, ISelectableItem, IElementPresentation, IPlacementNotify, ITextEditable
{
	private DataAccessorEditor _editor;









	public DataAccessorEditor Editor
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
			if (_editor != null)
			{
				_editor.AddCommandBindings((UIElement)(object)this);
			}
		}
	}

	public bool ShowText
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000c: Invalid comparison between Unknown and I4
			return (int)((UIElement)_name).Visibility == 0;
		}
		set
		{
			((UIElement)_name).Visibility = (!value ? Visibility.Collapsed : Visibility.Visible);
		}
	}

	public bool ShowStandardSelectionAdorner => true;

	public DataAccessor Model => ((FrameworkElement)this).DataContext as DataAccessor;

	public DataAccessorControl()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		((FrameworkElement)this).SizeChanged += DataAccessorControl_SizeChanged;
		InitializeComponent();
		DesigntimeCanvas.AddPreviewMouseDoubleClick((DependencyObject)(object)this, HandleMouseDoubleClick);
		((FrameworkElement)this).Loaded += HandleLoaded;
		((FrameworkElement)this).Unloaded += HandleUnloaded;
		TextBlock locals = _locals;
		DependencyProperty visibilityProperty = UIElement.VisibilityProperty;
		Binding val = new Binding();
		val.Converter = (IValueConverter)(object)new OtherTerminalsGlyphVisibilityConverter();
		((FrameworkElement)locals).SetBinding(visibilityProperty, val);
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		Editor = new DataAccessorEditor(Model);
	}

	private void HandleUnloaded(object sender, RoutedEventArgs e)
	{
		Editor = null;
	}

	private void DataAccessorControl_SizeChanged(object sender, SizeChangedEventArgs e)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (Model != null && Model.Width != ((FrameworkElement)this).ActualWidth)
		{
			UpdateGeometry();
			if ((int)((UIElement)_inputGlyph).Visibility == 0 || (int)((UIElement)_outputGlyph).Visibility == 0 || (int)((UIElement)_usageGlyph).Visibility == 0 || (int)((UIElement)_locals).Visibility == 0)
			{
				((UIElement)_glyphBorder).Visibility = (Visibility)0;
			}
			else
			{
				((UIElement)_glyphBorder).Visibility = (Visibility)1;
			}
		}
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
		DataAccessorAdorner toolBar = new DataAccessorAdorner(Editor);
		FloatingToolBar floatingToolBar = new FloatingToolBar();
		floatingToolBar.ToolBar = (UIElement)(object)toolBar;
		ControlAdorner item = new ControlAdorner((UIElement)(object)this, (FrameworkElement)(object)floatingToolBar);
		Collection<Adorner> collection = new Collection<Adorner>();
		collection.Add(item);
		return collection;
	}

	public Collection<Adorner> GetSoftSelectAdorners()
	{
		return null;
	}

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		((FrameworkElement)this).DataContext = element;
		Editor = new DataAccessorEditor(Model);
		return null;
	}

	public void InitializeElement(Element element)
	{
	}

	private void UpdateGeometry()
	{
		if (Model.TransactionManager == null || Model.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.CannotBeginOne || !(((FrameworkElement)this).ActualWidth > 0.0))
		{
			return;
		}
		using IActiveTransaction activeTransaction = Model.TransactionManager.BeginTransaction("Update Size", TransactionPurpose.NonUser);
		if (Model.Direction == Direction.Output)
		{
			double num = ((FrameworkElement)this).ActualWidth - Model.Width;
			Model.Left -= num;
		}
		Model.Width = ((FrameworkElement)this).ActualWidth;
		Model.Terminal.Width = Model.Width;
		activeTransaction.Commit();
	}

	protected override Size MeasureOverride(Size availableSize)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		base.MeasureOverride(availableSize);
		return DesignerSurfaceProperties.RoundToGrid((DependencyObject)(object)this, ((UIElement)_root).DesiredSize, 1);
	}

	private void HandleMouseDoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (Editor.DataItemEditor.CanFindControls)
		{
			Editor.DataItemEditor.FindControls((FrameworkElement)(object)this);
			e.Handled = true;
		}
	}

	public bool CanEditText(FrameworkElement source)
	{
		if ((object)_name != source)
		{
			return ((DependencyObject)(object)_name).IsAncestorOf((DependencyObject)(object)source);
		}
		return true;
	}

	public FrameworkElement EditText(FrameworkElement source, TextEditorNavigation navigate)
	{
		if (navigate == TextEditorNavigation.StartEditFromKey)
		{
			return (FrameworkElement)(object)_name;
		}
		return null;
	}

	public FrameworkElement EditText(FrameworkElement source)
	{
		return (FrameworkElement)(object)_name;
	}

	public void CustomizeTextBox(TextBox box)
	{
	}

	public void FinishEdit(FrameworkElement source)
	{
	}

	public string GetText(FrameworkElement source)
	{
		return Model.DataItemName;
	}

	public void SetText(FrameworkElement source, string value)
	{
		Model.DataItemName = value;
	}

	public void Placed(PlacementReleaseEventArgs args)
	{
		UpdateGeometry();
		if (args.Status != PlacementStatus.Placed || args.NewItems.Count() != 1 || args.IsPaste || Model.DataItem.DPBindings().Any())
		{
			return;
		}
		TextTool textTool = TextTool.GetTextTool((DependencyObject)(object)this);
		if (textTool != null)
		{
			((DependencyObject)this).Dispatcher.BeginInvoke((Action)(() =>
			{
				textTool.EditText((FrameworkElement)(object)_name);
			}));
		}
	}

}
