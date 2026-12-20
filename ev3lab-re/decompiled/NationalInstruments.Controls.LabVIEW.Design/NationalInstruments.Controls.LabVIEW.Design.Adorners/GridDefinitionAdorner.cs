using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.Adorners;

public class GridDefinitionAdorner : Adorner, IDesignerToolAdorner
{
	private VisualCollection _visualCollection;

	private Grid _columnDefinitionHost;

	private Grid _rowDefinitionHost;

	private readonly Binding _sizeBinding;

	private readonly Grid _adornedGrid;

	private DefinitionSelector _rowSelector;

	private DefinitionSelector _columnSelector;

	public static readonly DependencyProperty DefinitionAreaSizeProperty = DependencyProperty.Register("DefinitionAreaSize", typeof(double), typeof(GridDefinitionAdorner), new PropertyMetadata((object)24.0, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is GridDefinitionAdorner gridDefinitionAdorner)
		{
			((UIElement)gridDefinitionAdorner).InvalidateArrange();
		}
	})));

	public static readonly DependencyProperty DefinitionAreaGapProperty = DependencyProperty.Register("DefinitionAreaGap", typeof(double), typeof(GridDefinitionAdorner), new PropertyMetadata((object)12.0, (PropertyChangedCallback)((DependencyObject sender, DependencyPropertyChangedEventArgs e) =>
	{
		if (sender is GridDefinitionAdorner gridDefinitionAdorner)
		{
			((UIElement)gridDefinitionAdorner).InvalidateArrange();
		}
	})));

	public double DefinitionAreaSize
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(DefinitionAreaSizeProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DefinitionAreaSizeProperty, (object)value);
		}
	}

	public double DefinitionAreaGap
	{
		get
		{
			return (double)((DependencyObject)this).GetValue(DefinitionAreaGapProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(DefinitionAreaGapProperty, (object)value);
		}
	}

	protected override int VisualChildrenCount => _visualCollection.Count;

	public GridDefinitionAdorner(Grid adornedElement)
		: base((UIElement)(object)adornedElement)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		_adornedGrid = adornedElement;
		_columnDefinitionHost = BuildColumnDefinitionHost();
		_sizeBinding = new Binding("DefinitionAreaSize");
		_sizeBinding.Source = this;
		((FrameworkElement)_columnDefinitionHost).SetBinding(FrameworkElement.HeightProperty, _sizeBinding);
		_rowDefinitionHost = BuildRowDefinitionHost();
		((FrameworkElement)_rowDefinitionHost).SetBinding(FrameworkElement.WidthProperty, _sizeBinding);
		_visualCollection = new VisualCollection((UIElement)(object)this);
		_visualCollection.Add((UIElement)(object)_columnDefinitionHost);
		_visualCollection.Add((UIElement)(object)_rowDefinitionHost);
	}

	private Grid BuildRowDefinitionHost()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		Grid val = new Grid();
		((PresentationFrameworkCollection<ColumnDefinition>)(object)val.ColumnDefinitions).Add(new ColumnDefinition());
		((PresentationFrameworkCollection<ColumnDefinition>)(object)val.ColumnDefinitions).Add(new ColumnDefinition());
		_rowSelector = new DefinitionSelector(_adornedGrid, DefinitionType.RowDefinitions);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)_rowSelector);
		GridDefinitionCollectionEditor gridDefinitionCollectionEditor = new GridDefinitionCollectionEditor(_adornedGrid, DefinitionType.RowDefinitions);
		Grid.SetColumn((FrameworkElement)(object)gridDefinitionCollectionEditor, 1);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)gridDefinitionCollectionEditor);
		return val;
	}

	private Grid BuildColumnDefinitionHost()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		Grid val = new Grid();
		((PresentationFrameworkCollection<RowDefinition>)(object)val.RowDefinitions).Add(new RowDefinition());
		((PresentationFrameworkCollection<RowDefinition>)(object)val.RowDefinitions).Add(new RowDefinition());
		_columnSelector = new DefinitionSelector(_adornedGrid, DefinitionType.ColumnDefinitions);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)_columnSelector);
		GridDefinitionCollectionEditor gridDefinitionCollectionEditor = new GridDefinitionCollectionEditor(_adornedGrid, DefinitionType.ColumnDefinitions);
		Grid.SetRow((FrameworkElement)(object)gridDefinitionCollectionEditor, 1);
		((PresentationFrameworkCollection<UIElement>)(object)((Panel)val).Children).Add((UIElement)(object)gridDefinitionCollectionEditor);
		return val;
	}

	public void Initialize(IDesignerTool tool)
	{
		tool.VerifyArgumentIsNotNull("tool");
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualCollection[index];
	}

	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		double xScale = this.GetXScale((UIElement)(object)_adornedGrid);
		double yScale = this.GetYScale((UIElement)(object)_adornedGrid);
		_columnSelector.ScaleFactor = xScale;
		_rowSelector.ScaleFactor = yScale;
		Size val = new Size(((FrameworkElement)_adornedGrid).ActualWidth + DefinitionAreaGap + DefinitionAreaSize, ((FrameworkElement)_adornedGrid).ActualHeight + DefinitionAreaGap + DefinitionAreaSize);
		((UIElement)_columnDefinitionHost).Measure(val);
		((UIElement)_rowDefinitionHost).Measure(val);
		return val;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected Obj, but got Unknown
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Expected Obj, but got Unknown
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_016f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		double num = ComputeYScale();
		double num2 = ComputeXScale();
		double num3 = 1.0 / num;
		double num4 = 1.0 / num2;
		ScaleTransform val = new ScaleTransform();
		val.ScaleX = num2;
		val.ScaleY = num;
		TranslateTransform val2 = new TranslateTransform();
		Size desiredSize = ((UIElement)_columnDefinitionHost).DesiredSize;
		val2.Y = (0.0 - (desiredSize.Height + DefinitionAreaGap)) * num;
		TransformGroup val3 = new TransformGroup();
		((PresentationFrameworkCollection<Transform>)(object)val3.Children).Add((Transform)(object)val);
		((PresentationFrameworkCollection<Transform>)(object)val3.Children).Add((Transform)(object)val2);
		((PresentationFrameworkCollection<Transform>)(object)val3.Children).Add((Transform)(object)((adornerTransform is Transform) ? adornerTransform : null));
		((UIElement)_columnDefinitionHost).RenderTransform = (Transform)(object)val3;
		ScaleTransform val4 = new ScaleTransform();
		val4.ScaleX = num2;
		TranslateTransform val5 = new TranslateTransform();
		Size desiredSize2 = ((UIElement)_rowDefinitionHost).DesiredSize;
		val5.X = (0.0 - (desiredSize2.Width + DefinitionAreaGap)) * num2;
		TransformGroup val6 = new TransformGroup();
		((PresentationFrameworkCollection<Transform>)(object)val6.Children).Add((Transform)(object)val);
		((PresentationFrameworkCollection<Transform>)(object)val6.Children).Add((Transform)(object)val5);
		((PresentationFrameworkCollection<Transform>)(object)val6.Children).Add((Transform)(object)((adornerTransform is Transform) ? adornerTransform : null));
		((UIElement)_rowDefinitionHost).RenderTransform = (Transform)(object)val6;
		Grid rowDefinitionHost = _rowDefinitionHost;
		Size desiredSize3 = ((UIElement)_rowDefinitionHost).DesiredSize;
		((UIElement)rowDefinitionHost).Arrange(new Rect(0.0, 0.0, desiredSize3.Width, ((FrameworkElement)_adornedGrid).ActualHeight * num3));
		Grid columnDefinitionHost = _columnDefinitionHost;
		double num5 = ((FrameworkElement)_adornedGrid).ActualWidth * num4;
		Size desiredSize4 = ((UIElement)_columnDefinitionHost).DesiredSize;
		((UIElement)columnDefinitionHost).Arrange(new Rect(0.0, 0.0, num5, desiredSize4.Height));
		return finalSize;
	}

	private double ComputeXScale()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		Point val = new Point(0.0, 0.0);
		Point val2 = new Point(1.0, 0.0);
		Point pt = adornerTransform.Transform(val);
		Point pt2 = adornerTransform.Transform(val2);
		double num = MathUtilities.Distance(pt, pt2);
		return 1.0 / num;
	}

	private double ComputeYScale()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		Point val = new Point(0.0, 0.0);
		Point val2 = new Point(0.0, 1.0);
		Point pt = adornerTransform.Transform(val);
		Point pt2 = adornerTransform.Transform(val2);
		double num = MathUtilities.Distance(pt, pt2);
		return 1.0 / num;
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	static GridDefinitionAdorner()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Expected Obj, but got Unknown
	}
}
