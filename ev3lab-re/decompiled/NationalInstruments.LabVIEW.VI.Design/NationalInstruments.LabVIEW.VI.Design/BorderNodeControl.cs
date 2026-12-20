using System.Windows;
using System.Windows.Controls;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.LabVIEW.VI.Design;

public class BorderNodeControl : Control, IElementPresentation
{
	private BorderNodeViewModel _viewModel;

	public IElementViewModel BindToElement(DesignerEditControl editControl, Element element)
	{
		if (_viewModel == null)
		{
			_viewModel = CreateViewModel(element);
			((FrameworkElement)this).DataContext = _viewModel;
		}
		DesignerNodeProperties.SetModelElement((DependencyObject)(object)this, element);
		return _viewModel;
	}

	public void InitializeElement(Element element)
	{
	}

	protected virtual BorderNodeViewModel CreateViewModel(Element element)
	{
		return new BorderNodeViewModel(element);
	}
}
