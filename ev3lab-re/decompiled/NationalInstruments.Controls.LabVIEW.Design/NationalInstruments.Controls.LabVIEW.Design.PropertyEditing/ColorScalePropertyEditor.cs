using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using NationalInstruments.Controls.Data;
using NationalInstruments.Controls.LabVIEW.Design.Modeling;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.PropertyEditing;

public partial class ColorScalePropertyEditor : UserControl
{
	private BrushContainer _highColorContainer = new BrushContainer();

	private BrushContainer _lowColorContainer = new BrushContainer();

	private GraphModelElement _graphModel;

	internal ColorScalePropertyEditorInteractor Interactor;

	public static readonly DependencyProperty ColorScaleProperty = DependencyProperty.Register("ColorScale", typeof(ColorDataScale), typeof(ColorScalePropertyEditor), new PropertyMetadata((PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		ColorScalePropertyEditor colorScalePropertyEditor = (ColorScalePropertyEditor)(object)sender;
		colorScalePropertyEditor.OnColorScaleChanged(e);
	})));








	internal GraphModelElement GraphModel => _graphModel;

	public ColorDataScale ColorScale
	{
		get
		{
			return (ColorDataScale)((DependencyObject)this).GetValue(ColorScaleProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(ColorScaleProperty, (object)value);
		}
	}

	public ColorScalePropertyEditor()
	{
		InitializeComponent();
		Interactor = new ColorScalePropertyEditorInteractor(this);
		((ContentControl)_highColor).Content = _highColorContainer;
		_highColor.Header = _highColorContainer;
		((ContentControl)_lowColor).Content = _lowColorContainer;
		_lowColor.Header = _lowColorContainer;
		_highColorContainer.BrushChanged += ColorContainer_BrushChanged;
		_lowColorContainer.BrushChanged += ColorContainer_BrushChanged;
		SetHighLowBrushBindings();
	}

	private void OnAddColorScaleMarkerClick(object sender, RoutedEventArgs e)
	{
		Interactor.AddMarker();
	}

	private void OnDeleteClick(object sender, RoutedEventArgs e)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Interactor.DeleteMarker((ColorScaleMarker)((FrameworkElement)sender).DataContext);
	}

	private void OnColorScaleChanged(DependencyPropertyChangedEventArgs e)
	{
		if (e.OldValue != null)
		{
			((ColorDataScale)e.OldValue).PropertyChanged -= ColorScale_PropertyChanged;
		}
		DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
		IUserInterface exportedValue = editSite.Host.CompositionContainer.GetExportedValue<IUserInterface>();
		IList<FrameworkElement> list = (from item in exportedValue.ActiveSelection
			where item.Model is IntensityGraphModelElement
			select item.View).ToList();
		int count = list.Count;
		if (count > 1)
		{
			((UIElement)_colorScaleGroup).Visibility = (Visibility)1;
			((UIElement)_mixedMessage).Visibility = (Visibility)0;
		}
		else
		{
			((UIElement)_colorScaleGroup).Visibility = (Visibility)0;
			((UIElement)_mixedMessage).Visibility = (Visibility)1;
			_graphModel = DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)list[0]) as GraphModelElement;
		}
		ColorScale.PropertyChanged += ColorScale_PropertyChanged;
		SetupBindings();
	}

	private void SetupBindings()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected Obj, but got Unknown
		((DependencyObject)_colorScaleMarkers).ClearValue(ItemsControl.ItemsSourceProperty);
		Binding val = new Binding();
		val.Source = this;
		val.Path = new PropertyPath("ColorScale.Markers", new object[0]);
		((FrameworkElement)_colorScaleMarkers).SetBinding(ItemsControl.ItemsSourceProperty, val);
		SetHighLowBrushBindings();
	}

	private void ColorScale_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Markers" || e.PropertyName == "HighColor" || e.PropertyName == "LowColor")
		{
			ColorScale = Interactor.CopyColorScale(ColorScale.Markers);
		}
	}

	private void ColorContainer_BrushChanged(object sender, EventArgs e)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		ColorDataScale colorDataScale = Interactor.CopyColorScale(ColorScale.Markers);
		if (_highColorContainer.Brush is SolidColorBrush)
		{
			colorDataScale.HighColor = ((SolidColorBrush)_highColorContainer.Brush).Color;
		}
		else if (_highColorContainer.Brush is GradientBrush)
		{
			colorDataScale.HighColor = ((IEnumerable<GradientStop>)((GradientBrush)(RadialGradientBrush)_highColorContainer.Brush).GradientStops).First().Color;
		}
		if (_lowColorContainer.Brush is SolidColorBrush)
		{
			colorDataScale.LowColor = ((SolidColorBrush)_lowColorContainer.Brush).Color;
		}
		else if (_lowColorContainer.Brush is GradientBrush)
		{
			colorDataScale.LowColor = ((IEnumerable<GradientStop>)((GradientBrush)(RadialGradientBrush)_lowColorContainer.Brush).GradientStops).First().Color;
		}
		ColorScale = colorDataScale;
	}

	private void SetHighLowBrushBindings()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		_highColorContainer.BrushChanged -= ColorContainer_BrushChanged;
		_lowColorContainer.BrushChanged -= ColorContainer_BrushChanged;
		if (ColorScale != null)
		{
			_highColorContainer.Brush = (Brush)new SolidColorBrush(ColorScale.HighColor);
			_lowColorContainer.Brush = (Brush)new SolidColorBrush(ColorScale.LowColor);
		}
		_highColorContainer.BrushChanged += ColorContainer_BrushChanged;
		_lowColorContainer.BrushChanged += ColorContainer_BrushChanged;
		((FrameworkElement)_highColor).DataContext = _highColorContainer;
		((FrameworkElement)_lowColor).DataContext = _lowColorContainer;
	}

	[DebuggerNonUserCode]
	static ColorScalePropertyEditor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
	}
}
