using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace NationalInstruments.PropertyEditing.Design;

public partial class CategoryContainer : UserControl
{
	private readonly CategoryView _categoryView = new CategoryView();

	public static readonly DependencyProperty CategoryProperty = DependencyProperty.Register("Category", typeof(Category), typeof(CategoryContainer), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is CategoryContainer categoryContainer)
		{
			categoryContainer.OnCategoryChanged();
		}
	})));



	public Category Category
	{
		get
		{
			return (Category)((DependencyObject)this).GetValue(CategoryProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CategoryProperty, (object)value);
		}
	}

	public CategoryContainer()
	{
		InitializeComponent();
		((FrameworkElement)_layoutRoot).DataContext = _categoryView;
	}

	private void OnCategoryChanged()
	{
		_categoryView.Category = Category;
	}

	[DebuggerNonUserCode]
	static CategoryContainer()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
