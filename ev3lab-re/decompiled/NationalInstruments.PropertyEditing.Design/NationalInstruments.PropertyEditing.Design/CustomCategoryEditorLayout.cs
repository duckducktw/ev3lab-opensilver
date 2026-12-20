using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.Core.Restricted;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.PropertyEditing.Design;

public class CustomCategoryEditorLayout : ItemsControl
{
	protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		base.PrepareContainerForItemOverride(element, item);
		ContentPresenter val = (ContentPresenter)(object)((element is ContentPresenter) ? element : null);
		CategoryEditor categoryEditor = item as CategoryEditor;
		if (val != null && categoryEditor != null)
		{
			Binding val2 = new Binding("Category");
			val2.Source = VisualTreeWalker.FindAncestorOfType<CategoryContainer>((DependencyObject)(object)this);
			((FrameworkElement)val).SetBinding(FrameworkElement.DataContextProperty, val2);
			((FrameworkElement)val).SetBinding(ContentPresenter.ContentProperty, val2);
			val.ContentTemplate = categoryEditor.EditorTemplate;
		}
	}
}
