using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Divelements.SandRibbon;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.PropertyEditing;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.PropertyEditing.Design;

public partial class BrushPropertyEditor : UserControl
{
	private FrameworkElement _selectedItem;

	public static readonly DependencyProperty BrushProperty = DependencyProperty.Register("Brush", typeof(Brush), typeof(BrushPropertyEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is BrushPropertyEditor brushPropertyEditor)
		{
			brushPropertyEditor.OnBrushChanged();
		}
	})));






	private FrameworkElement SelectedItem
	{
		get
		{
			if (_selectedItem == null)
			{
				DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
				if (editSite != null)
				{
					IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
					IEnumerable<FrameworkElement> source = exportedValue.ActiveSelection.Select((IDesignerItem item) => item.View);
					if (source.Any())
					{
						_selectedItem = source.First();
					}
				}
			}
			return _selectedItem;
		}
	}

	public Brush Brush
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Brush)((DependencyObject)this).GetValue(BrushProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(BrushProperty, (object)value);
		}
	}

	public BrushPropertyEditor()
	{
		InitializeComponent();
	}

	private void OnLoaded(object sender, RoutedEventArgs args)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected Obj, but got Unknown
		((ItemsControl)_recentColors).ItemsSource = BrushEditor.RecentBrushes;
		Binding val = new Binding("Brush");
		val.Source = this;
		val.Mode = (BindingMode)3;
		((FrameworkElement)_brushEditor).SetBinding(BrushEditor.BrushProperty, val);
		if (Brush is GradientBrush)
		{
			_gradientExpander.IsExpanded = true;
		}
	}

	private void OnBrushChanged()
	{
		PropertyValue propertyValue = (PropertyValue)((FrameworkElement)this).DataContext;
		BrushEditor.AddToRecentColors(SelectedItem, propertyValue.Parent.DisplayName, Brush);
	}

	private void OnColorPicked(object sender, ColorListEventArgs args)
	{
		Brush = args.Color;
	}

	private void TransparentClick(object sender, ActivateEventArgs args)
	{
		Brush = (Brush)(object)Brushes.Transparent;
	}

	[DebuggerNonUserCode]
	static BrushPropertyEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
