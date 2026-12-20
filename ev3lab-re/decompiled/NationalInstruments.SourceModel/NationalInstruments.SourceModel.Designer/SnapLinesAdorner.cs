using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using NationalInstruments.Core;

namespace NationalInstruments.SourceModel.Designer;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class SnapLinesAdorner : Adorner
{
	private VisualCollection _visualChildren;

	private Canvas _drawingSurface;

	private bool _didArrange;

	public Canvas DrawingSurface => _drawingSurface;

	public GeneralTransform DrawingTransform
	{
		get
		{
			if (!_didArrange)
			{
				((UIElement)this).UpdateLayout();
			}
			return DesignerNodeHelpers.GetAdornerTransform((UIElement)(object)_drawingSurface, AdornedElement);
		}
	}

	protected override int VisualChildrenCount => _visualChildren.Count;

	internal SnapLinesAdorner(Panel editPanel)
		: base((UIElement)(object)editPanel)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		_visualChildren = new VisualCollection((UIElement)(object)this);
		_drawingSurface = new Canvas();
		((Panel)_drawingSurface).Background = null;
		((UIElement)_drawingSurface).IsHitTestVisible = false;
		_visualChildren.Add((UIElement)(object)_drawingSurface);
	}

	protected override Size MeasureOverride(Size constraint)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		((UIElement)_drawingSurface).Measure(constraint);
		return default;
	}

	protected override Size ArrangeOverride(Size finalSize)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		_didArrange = true;
		try
		{
			GeneralTransform adornerTransform = DesignerNodeHelpers.GetAdornerTransform((Adorner)this, AdornedElement);
			Rect visualBoundingRect = UIHelpers.GetVisualBoundingRect((FrameworkElement)AdornedElement, (FrameworkElement)(object)this);
			visualBoundingRect = adornerTransform.TransformBounds(visualBoundingRect);
			((UIElement)_drawingSurface).Arrange(visualBoundingRect);
			return finalSize;
		}
		catch (InvalidOperationException)
		{
			return default;
		}
		catch (ArgumentException)
		{
			return default;
		}
	}

	public override GeneralTransform GetDesiredTransform(GeneralTransform transform)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		return (GeneralTransform)new TranslateTransform();
	}

	protected override UIElement GetVisualChild(int index)
	{
		return _visualChildren[index];
	}
}
