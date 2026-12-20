using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Divelements.SandRibbon;

namespace NationalInstruments.ShellControls;

public partial class RibbonColorPicker : UserControl
{
	private const int MaxColumns = 10;

	public static readonly DependencyProperty BrushProperty = DependencyProperty.Register("Brush", typeof(Brush), typeof(RibbonColorPicker), new PropertyMetadata((PropertyChangedCallback)BrushChanged));

	private EventHandler<BrushEventArgs> _brushPickedEvent;

	public static readonly DependencyProperty GradientEditorVisibilityProperty = DependencyProperty.Register("GradientEditorVisibility", typeof(Visibility), typeof(RibbonColorPicker), (PropertyMetadata)null);

	public static readonly DependencyProperty NullBrushEditorVisibilityProperty = DependencyProperty.Register("NullBrushEditorVisibility", typeof(Visibility), typeof(RibbonColorPicker), (PropertyMetadata)null);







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

	public Visibility GradientEditorVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(GradientEditorVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(GradientEditorVisibilityProperty, (object)value);
		}
	}

	public Visibility NullBrushEditorVisibility
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			return (Visibility)((DependencyObject)this).GetValue(NullBrushEditorVisibilityProperty);
		}
		set
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			((DependencyObject)this).SetValue(NullBrushEditorVisibilityProperty, (object)value);
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<BrushEventArgs> BrushPicked
	{
		add
		{
			_brushPickedEvent = (EventHandler<BrushEventArgs>)Delegate.Combine(_brushPickedEvent, value);
		}
		remove
		{
			_brushPickedEvent = (EventHandler<BrushEventArgs>)Delegate.Remove(_brushPickedEvent, value);
		}
	}

	public RibbonColorPicker()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Expected Obj, but got Unknown
		InitializeComponent();
		((ItemsControl)_recentColors).ItemsSource = BrushEditor.RecentBrushes;
		Binding val = new Binding("Brush");
		val.Source = this;
		val.Mode = (BindingMode)3;
		((FrameworkElement)_brushEditor).SetBinding(BrushEditor.BrushProperty, val);
		Binding val2 = new Binding("GradientEditorVisibility");
		val2.Source = this;
		val2.Mode = (BindingMode)3;
		((FrameworkElement)_brushEditor).SetBinding(BrushEditor.GradientEditorVisibilityProperty, val2);
		Binding val3 = new Binding("NullBrushEditorVisibility");
		val3.Source = this;
		val3.Mode = (BindingMode)3;
		((FrameworkElement)_brushEditor).SetBinding(BrushEditor.NullBrushEditorVisibilityProperty, val3);
	}

	private void OnLoaded(object sender, RoutedEventArgs args)
	{
		if (Brush is GradientBrush)
		{
			_gradientExpander.IsExpanded = true;
		}
	}

	private static void BrushChanged(object sender, DependencyPropertyChangedEventArgs args)
	{
		if (sender is RibbonColorPicker ribbonColorPicker)
		{
			ribbonColorPicker.OnBrushChanged();
		}
	}

	public void OnBrushChanged()
	{
		EventHandler<BrushEventArgs> brushPickedEvent = _brushPickedEvent;
		if (!object.ReferenceEquals(brushPickedEvent, null))
		{
			BrushEventArgs e = new BrushEventArgs(Brush);
			brushPickedEvent(this, e);
		}
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		((FrameworkElement)this).DataContext = this;
	}

	private void OnColorPicked(object sender, ColorEventArgs e)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		Brush = (Brush)new SolidColorBrush(e.Color);
	}

	private void OnTransparentActivate(object sender, ActivateEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Expected Obj, but got Unknown
		Brush = (Brush)new SolidColorBrush(Colors.Transparent);
	}

	private void OnRecentColorPicked(object sender, ColorListEventArgs args)
	{
		Brush = args.Color;
		if (((FrameworkElement)this).Parent is RibbonPopup)
		{
			RibbonPopup.CollapseAll();
		}
	}

	[DebuggerNonUserCode]
	static RibbonColorPicker()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected Obj, but got Unknown
	}
}
