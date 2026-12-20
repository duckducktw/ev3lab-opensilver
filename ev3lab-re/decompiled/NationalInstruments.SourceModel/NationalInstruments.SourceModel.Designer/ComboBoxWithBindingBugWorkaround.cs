using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;

namespace NationalInstruments.SourceModel.Designer;

public class ComboBoxWithBindingBugWorkaround : ComboBox
{
	private bool _resettingSelectedValueBindingExpression;

	protected override void OnItemsChanged(NotifyCollectionChangedEventArgs e)
	{
		BindingExpression bindingExpression = ((FrameworkElement)this).GetBindingExpression(Selector.SelectedValueProperty);
		if (bindingExpression != null)
		{
			((DependencyObject)this).ClearValue(Selector.SelectedValueProperty);
		}
		base.OnItemsChanged(e);
		if (bindingExpression != null && !_resettingSelectedValueBindingExpression)
		{
			_resettingSelectedValueBindingExpression = true;
			((FrameworkElement)this).SetBinding(Selector.SelectedValueProperty, bindingExpression.ParentBinding);
			_resettingSelectedValueBindingExpression = false;
		}
	}
}
