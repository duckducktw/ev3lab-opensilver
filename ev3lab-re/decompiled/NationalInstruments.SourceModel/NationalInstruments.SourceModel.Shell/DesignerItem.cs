using System.Windows;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Shell;

public class DesignerItem : IDesignerItem
{
	public Element Model { get; private set; }

	public IElementViewModel ViewModel { get; private set; }

	public FrameworkElement View { get; private set; }

	public FrameworkElement ContentPresenter { get; private set; }

	public DesignerItem(Element model, DesignerEditControl designerEditControl)
	{
		Model = model;
		View = designerEditControl.TryGetVisualForModel(model);
		Init();
	}

	public DesignerItem(Element model, FrameworkElement view)
	{
		Model = model;
		View = view;
		Init();
	}

	public DesignerItem(FrameworkElement view)
	{
		Model = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)view);
		View = view;
		Init();
	}

	public T QueryService<T>() where T : class
	{
		return DesignerNodeHelpers.GetNonInheritedInterface<T>((DependencyObject)(object)View);
	}

	private void Init()
	{
		DependencyObject editingElementForVisual = DesignerNodeHelpers.GetEditingElementForVisual((DependencyObject)(object)View);
		ContentPresenter = (FrameworkElement)(object)((editingElementForVisual is FrameworkElement) ? editingElementForVisual : null);
		View = DesignerNodeHelpers.ModeledVisualFromElement(View);
		ViewModel = ElementViewModel.GetViewModel((DependencyObject)(object)View);
	}
}
