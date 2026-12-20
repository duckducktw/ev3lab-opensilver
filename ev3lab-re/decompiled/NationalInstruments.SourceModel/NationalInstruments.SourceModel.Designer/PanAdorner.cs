using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using NationalInstruments.Core;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class PanAdorner : Adorner
{
	private Point _adornerPosition;

	private BitmapImage _panImage;

	private VisualCollection _children;

	protected override int VisualChildrenCount => _children.Count;

	public PanAdorner(FrameworkElement adornedElement, Point position)
		: base((UIElement)(object)adornedElement)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		_children = new VisualCollection((UIElement)(object)this);
		((UIElement)this).IsHitTestVisible = false;
		_adornerPosition = position;
		_panImage = ResourceHelpers.LoadBitmapImage(this, "Designer/Resources/panning_42x42.png");
		Image val = new Image();
		((FrameworkElement)val).Width = 42.0;
		((FrameworkElement)val).Height = 42.0;
		val.Source = (ImageSource)(object)_panImage;
		_children.Add((UIElement)(object)val);
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	protected override Size MeasureOverride(Size constraint)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)(Image)_children[0]).Measure(constraint);
		return new Size(42.0, 42.0);
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
		Point val = adornerTransform.Transform(_adornerPosition);
		Rect val2 = new Rect(new Point(val.X - 21.0, val.Y - 21.0), new Size(42.0, 42.0));
		((UIElement)(Image)_children[0]).Arrange(val2);
		return new Size(42.0, 42.0);
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _children[index];
	}
}
