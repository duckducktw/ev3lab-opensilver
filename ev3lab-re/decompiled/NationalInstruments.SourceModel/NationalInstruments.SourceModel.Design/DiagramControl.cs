using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Design;

public class DiagramControl : Control, IElementPresentation, ISelectableItem, IProvideRibbonContent
{
	private IElementViewModel _viewModel;

	public static readonly DependencyProperty ViewSizeModeProperty = DependencyProperty.Register("ViewSizeMode", typeof(ViewSizeMode), typeof(DiagramControl), new PropertyMetadata((object)ViewSizeMode.StaticSized, (PropertyChangedCallback)OnViewUpdatesModelSizeChanged));

	public ViewSizeMode ViewSizeMode
	{
		get
		{
			return (ViewSizeMode)((DependencyObject)this).GetValue(ViewSizeModeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ViewSizeModeProperty, (object)value);
		}
	}

	public Element Model => _viewModel.Element;

	public IElementViewModel ViewModel => _viewModel;

	public virtual bool ShowStandardSelectionAdorner => true;

	public DiagramControl()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((FrameworkElement)this).SizeChanged += HandleSizeChanged;
	}

	public virtual void Select(bool hardSelect, FrameworkElement source, ElementSelection elementSelection)
	{
	}

	public virtual void Deselect()
	{
	}

	public virtual FrameworkElement GetSelectionVisual()
	{
		return null;
	}

	public virtual Collection<Adorner> GetSoftSelectAdorners()
	{
		return null;
	}

	public virtual Collection<Adorner> GetHardSelectAdorners()
	{
		return null;
	}

	public virtual IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		if (_viewModel == null)
		{
			_viewModel = CreateViewModel(editControl, element);
			((FrameworkElement)this).DataContext = _viewModel;
			if (_viewModel is ElementViewModel elementViewModel)
			{
				elementViewModel.AddCommandBindings((UIElement)(object)this);
			}
		}
		return _viewModel;
	}

	public virtual void InitializeElement(Element element)
	{
	}

	public virtual IEnumerable<Control> CreateRibbonContent(IEnumerable<IDesignerItem> selection)
	{
		return null;
	}

	public virtual IEnumerable<string> GetEditingContexts(IEnumerable<IDesignerItem> selection)
	{
		return null;
	}

	protected virtual IElementViewModel CreateViewModel(DesignerEditControl editControl, Element element)
	{
		return new ElementPositionViewModel(element);
	}

	private void HandleSizeChanged(object sender, SizeChangedEventArgs e)
	{
		Element modelForVisual = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)this);
		IViewElement viewElement = modelForVisual as IViewElement;
		if (ViewSizeMode != ViewSizeMode.ViewControlsSize || viewElement == null || (viewElement.Width == ((FrameworkElement)this).ActualWidth && viewElement.Height == ((FrameworkElement)this).ActualHeight) || modelForVisual.TransactionManager == null)
		{
			return;
		}
		using IActiveTransaction activeTransaction = modelForVisual.TransactionManager.BeginTransaction("Stuff", TransactionPurpose.NonUser);
		if (((FrameworkElement)this).ActualWidth > 0.0)
		{
			viewElement.Width = ((FrameworkElement)this).ActualWidth;
		}
		if (((FrameworkElement)this).ActualHeight > 0.0)
		{
			viewElement.Height = ((FrameworkElement)this).ActualHeight;
		}
		activeTransaction.Commit();
	}

	private static void OnViewUpdatesModelSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		DiagramControl diagramControl = d as DiagramControl;
		diagramControl.ViewUpdatesModelSizeChanged((ViewSizeMode)e.OldValue);
	}

	private void ViewUpdatesModelSizeChanged(ViewSizeMode oldValue)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		if (oldValue == ViewSizeMode.ModelControlsSize)
		{
			((DependencyObject)this).ClearValue(FrameworkElement.WidthProperty);
			((DependencyObject)this).ClearValue(FrameworkElement.HeightProperty);
		}
		if (ViewSizeMode == ViewSizeMode.ModelControlsSize)
		{
			((FrameworkElement)this).SetBinding(FrameworkElement.WidthProperty, new Binding("Width"));
			((FrameworkElement)this).SetBinding(FrameworkElement.HeightProperty, new Binding("Height"));
		}
	}

	static DiagramControl()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Expected Obj, but got Unknown
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
	}
}
