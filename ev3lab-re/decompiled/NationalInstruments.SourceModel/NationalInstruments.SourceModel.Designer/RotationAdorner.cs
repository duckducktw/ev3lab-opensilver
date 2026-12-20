using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class RotationAdorner : Adorner
{
	private readonly Thumb _rotateThumb;

	private readonly SelectionTool _tool;

	private readonly VisualCollection _visualChildren;

	private IActiveTransaction _activeTransaction;

	protected override int VisualChildrenCount => _visualChildren.Count;

	public RotationAdorner(SelectionTool owner, UIElement adornedElement)
		: base(adornedElement)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Expected Obj, but got Unknown
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Expected Obj, but got Unknown
		_visualChildren = new VisualCollection((UIElement)(object)this);
		_tool = owner;
		_rotateThumb = new Thumb();
		((FrameworkElement)_rotateThumb).Cursor = Cursors.SizeWE;
		((FrameworkElement)_rotateThumb).Height = (((FrameworkElement)_rotateThumb).Width = 10.0);
		((UIElement)_rotateThumb).Opacity = 0.4;
		((Control)_rotateThumb).Background = (Brush)new SolidColorBrush(Colors.Blue);
		_rotateThumb.DragDelta += RotateDelta;
		_rotateThumb.DragStarted += RotateStarted;
		_rotateThumb.DragCompleted += RotateCompleted;
		_visualChildren.Add((UIElement)(object)_rotateThumb);
		DesignerNodeHelpers.ApplyAdornerCreateAnimation((UIElement)(object)this);
	}

	private void RotateDelta(object sender, DragDeltaEventArgs args)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		UIElement adornedElement = AdornedElement;
		FrameworkElement val = (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null);
		Thumb val2 = (Thumb)((sender is Thumb) ? sender : null);
		if (val != null && val2 != null)
		{
			Point position = Mouse.GetPosition((UIElement)val.Parent);
			DoRotateDelta(position);
		}
	}

	public void DoRotateDelta(Point mousePos)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected Obj, but got Unknown
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Unknown result type (might be due to invalid IL or missing references)
		double num = 0.0;
		double num2 = 0.0;
		Rect val = DesignerNodeHelpers.GetUIElementRect(AdornedElement);
		double num3 = 0.0;
		IViewElement viewElement = _tool.SelectedItems.First().QueryService<IViewElement>();
		num3 = viewElement?.Angle ?? ((double)((DependencyObject)_tool.SelectedItems.First().View).GetValue(DesignerNodeProperties.RotationAngleProperty));
		if (AdornedElement is Path)
		{
			val = UIHelpers.GetUIElementBounds(AdornedElement);
			num = Canvas.GetLeft(AdornedElement);
			num2 = Canvas.GetTop(AdornedElement);
			mousePos.X -= num;
			mousePos.Y -= num2;
		}
		RotateTransform val2 = new RotateTransform();
		val2.Angle = num3;
		val2.CenterX = val.Left + val.Width / 2.0;
		val2.CenterY = val.Top + val.Height / 2.0;
		Rect val3 = ((GeneralTransform)val2).TransformBounds(val);
		val.X += val.Left - val3.Left;
		val.Y += val.Top - val3.Top;
		Point val4 = new Point((val.Left + val.Right) / 2.0, (val.Top + val.Bottom) / 2.0);
		double x = val4.Y - mousePos.Y;
		double y = mousePos.X - val4.X;
		double num4 = Math.Atan2(y, x);
		num4 *= 180.0 / Math.PI;
		RotateTransform val5 = new RotateTransform();
		val5.Angle = num4;
		val5.CenterX = val.Left + val.Width / 2.0;
		val5.CenterY = val.Top + val.Height / 2.0;
		Rect val6 = ((GeneralTransform)val5).TransformBounds(val);
		if (viewElement != null)
		{
			viewElement.Angle = num4;
		}
		else
		{
			((DependencyObject)_tool.SelectedItems.First().View).SetValue(DesignerNodeProperties.RotationAngleProperty, (object)num4);
		}
		DesignerNodeHelpers.SetElementPosition(_tool.SelectedItems.First().View, new Point(val6.X, val6.Y));
		if (AdornedElement is Path)
		{
			Canvas.SetLeft(AdornedElement, num);
			Canvas.SetTop(AdornedElement, num2);
		}
	}

	private void RotateStarted(object sender, DragStartedEventArgs e)
	{
		AdornerManager.GetAdornerManager((DependencyObject)(object)_tool).HideAllAdorners(this, this);
		_activeTransaction = DesignerEditControl.GetDesigner((DependencyObject)(object)this).SourceFile.TransactionManager.BeginTransaction("Resize", TransactionPurpose.User);
	}

	public void FinishDrag()
	{
		UIElement adornedElement = AdornedElement;
		FrameworkElement val = (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null);
		DependencyObject parent = val.Parent;
		FrameworkElement val2 = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
		((UIElement)val2).InvalidateMeasure();
		((UIElement)val2).UpdateLayout();
		((FrameworkElement)(object)this).InvalidateVisual();
	}

	private void RotateCompleted(object sender, DragCompletedEventArgs e)
	{
		UIElement adornedElement = AdornedElement;
		FrameworkElement val = (FrameworkElement)(object)((adornedElement is FrameworkElement) ? adornedElement : null);
		Thumb val2 = (Thumb)((sender is Thumb) ? sender : null);
		if (val != null && val2 != null)
		{
			FinishDrag();
			AdornerManager.GetAdornerManager((DependencyObject)(object)_tool).RestoreHiddenAdorners(this);
			if (_activeTransaction != null)
			{
				_activeTransaction.Commit();
				_activeTransaction = null;
			}
		}
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new ScaleTransform();
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualChildren[index];
	}
}
