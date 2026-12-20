using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.PropertyEditing.Design;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.Designer;

public partial class BrushCategoryEditorUI : UserControl
{
	public static readonly DependencyProperty CategoryProperty = DependencyProperty.Register("Category", typeof(Category), typeof(BrushCategoryEditorUI), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is BrushCategoryEditorUI brushCategoryEditorUI)
		{
			brushCategoryEditorUI._categoryView.Category = e.NewValue as Category;
		}
	})));

	private readonly PredicateCategoryView _categoryView = new PredicateCategoryView(SupportsProperty);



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

	public BrushCategoryEditorUI()
	{
		InitializeComponent();
		((FrameworkElement)_layoutRoot).DataContext = _categoryView;
	}

	private static bool SupportsProperty(PropertyValue value)
	{
		return BrushCategoryEditor.IsPropertySupported(value.Parent);
	}

	[DebuggerNonUserCode]
	static BrushCategoryEditorUI()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
