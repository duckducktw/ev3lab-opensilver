using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.PropertyEditing.Design;

namespace NationalInstruments.LabVIEW.VI.Designer;

public partial class AnimationsCategoryEditorUI : UserControl
{
	private readonly SinglePropertyCategoryView _animationsCategoryView = new SinglePropertyCategoryView("AnimationProperties.Animations");

	public static readonly DependencyProperty CategoryProperty = DependencyProperty.Register("Category", typeof(Category), typeof(AnimationsCategoryEditorUI), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is AnimationsCategoryEditorUI animationsCategoryEditorUI)
		{
			animationsCategoryEditorUI._animationsCategoryView.Category = e.NewValue as Category;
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

	public AnimationsCategoryEditorUI()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		InitializeComponent();
		Binding val = new Binding("Property");
		val.Source = _animationsCategoryView;
		((FrameworkElement)_editor).SetBinding(FrameworkElement.DataContextProperty, val);
	}

	[DebuggerNonUserCode]
	static AnimationsCategoryEditorUI()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
