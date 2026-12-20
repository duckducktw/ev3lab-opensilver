using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Shapes;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class ManhattanWireSegmentHighlight : Control
{
	public static readonly DependencyProperty WireControlProperty = DependencyProperty.Register("WireControl", typeof(WireControl), typeof(ManhattanWireSegmentHighlight), new PropertyMetadata((PropertyChangedCallback)null));

	public static readonly DependencyProperty SegmentThicknessProperty = DependencyProperty.Register("SegmentThickness", typeof(double), typeof(ManhattanWireSegmentHighlight), new PropertyMetadata((object)1.0, (PropertyChangedCallback)StaticUpdateBounds));

	private Rectangle _visual;

	private WireSegmentViewModel _viewModel;

	private WireSegment _segment;

	public Rect Bounds
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Rectangle Visual
	{
		get
		{
			return _visual;
		}
		private set
		{
			_visual = value;
		}
	}

	public WireSegment Segment
	{
		get
		{
			return _segment;
		}
		private set
		{
			_segment = value;
		}
	}

	public WireControl WireControl
	{
		get
		{
			return ((DependencyObject)this).GetValue(WireControlProperty) as WireControl;
		}
		set
		{
			((DependencyObject)this).SetValue(WireControlProperty, (object)value);
		}
	}

	public double SegmentThickness
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(SegmentThicknessProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(SegmentThicknessProperty, (object)value);
		}
	}

	public ManhattanWireSegmentHighlight(WireSegment segment)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		base.DefaultStyleKey = typeof(ManhattanWireSegmentHighlight);
		_segment = segment;
		DesignerNodeProperties.SetModelElement((DependencyObject)(object)this, _segment);
		((FrameworkElement)this).HorizontalAlignment = (HorizontalAlignment)3;
		((FrameworkElement)this).VerticalAlignment = (VerticalAlignment)3;
		((FrameworkElement)this).Loaded += ManhattanWireSegmentHighlight_Loaded;
		((FrameworkElement)this).Unloaded += ManhattanWireSegmentHighlight_Unloaded;
	}

	public override void OnApplyTemplate()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Expected Obj, but got Unknown
		base.OnApplyTemplate();
		Visual = (Rectangle)base.GetTemplateChild("PART_wireSegmentHighlight");
	}

	private void ManhattanWireSegmentHighlight_Unloaded(object sender, RoutedEventArgs e)
	{
	}

	private void ManhattanWireSegmentHighlight_Loaded(object sender, RoutedEventArgs e)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Expected Obj, but got Unknown
		if (WireControl == null)
		{
			DesignerEditControl designer = DesignerEditControl.GetDesigner((DependencyObject)(object)this);
			if (designer != null)
			{
				_viewModel = new WireSegmentViewModel(_segment);
				_viewModel.PropertyChanged += HandleViewModelPropertyChanged;
				((FrameworkElement)this).DataContext = _viewModel;
				WireControl = designer.TryGetVisualForModel(Segment.Wire) as WireControl;
				DependencyProperty segmentThicknessProperty = SegmentThicknessProperty;
				Binding val = new Binding("WireControl.OuterWireStrokeThickness");
				val.RelativeSource = new RelativeSource((RelativeSourceMode)2);
				((FrameworkElement)this).SetBinding(segmentThicknessProperty, val);
			}
		}
		UpdateBounds();
	}

	private void HandleViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "Bounds")
		{
			UpdateBounds();
		}
	}

	private static void StaticUpdateBounds(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		ManhattanWireSegmentHighlight manhattanWireSegmentHighlight = (ManhattanWireSegmentHighlight)(object)d;
		manhattanWireSegmentHighlight.UpdateBounds();
	}

	private void UpdateBounds()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		if (Segment == null || WireControl == null)
		{
			return;
		}
		Rect val = default;
		val.X = Segment.Left;
		val.Y = Segment.Top;
		if (Segment.Width <= WireJoint.JointDoubleEpsilon)
		{
			val.Width = SegmentThickness;
			val.X -= SegmentThickness / 2.0;
			val.Y -= SegmentThickness / 2.0;
			val.Height += SegmentThickness;
		}
		else
		{
			val.Width = Segment.Width;
		}
		if (Segment.Height <= WireJoint.JointDoubleEpsilon)
		{
			val.Height = SegmentThickness;
			val.Y -= SegmentThickness / 2.0;
			val.X -= SegmentThickness / 2.0;
			val.Width += SegmentThickness;
		}
		else
		{
			val.Height = Segment.Height;
		}
		if (Bounds != val)
		{
			Bounds = val;
			WireSegmentHighlightPanel highlightPanel = WireSegmentHighlightPanel.GetHighlightPanel(this);
			if (highlightPanel != null)
			{
				((UIElement)highlightPanel).InvalidateArrange();
			}
		}
	}

	static ManhattanWireSegmentHighlight()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
	}
}
