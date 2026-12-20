using System;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Shapes;
using NationalInstruments.Controls.LabVIEW.Design.Adorners;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Designer;

namespace NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;

public class PathPointDeleter
{
	private Path _adornedPath;

	private Adorner _fromAdorner;

	private VisualCollection _thumbs;

	public PathPointDeleter(Path path, Adorner adorner, VisualCollection thumbs)
	{
		_adornedPath = path;
		_fromAdorner = adorner;
		_thumbs = thumbs;
		foreach (UIElement thumb in thumbs)
		{
			if (thumb is MoveThumb)
			{
				(thumb as MoveThumb).DeleteRequested += PathPointDeleter_DeleteRequested;
			}
		}
	}

	private void PathPointDeleter_DeleteRequested(object sender, EventArgs e)
	{
		MoveThumb thumb = sender as MoveThumb;
		if (_fromAdorner is PolyBezierAdorner)
		{
			(_fromAdorner as PolyBezierAdorner).DeletePoint(thumb);
		}
		else
		{
			if (!(_fromAdorner is PolyLineAdorner))
			{
				throw new ArgumentException("Point deleting has not been implemented for: " + sender.GetType().ToString());
			}
			(_fromAdorner as PolyLineAdorner).DeletePoint(thumb);
		}
		RefreshAdorner();
	}

	private void RefreshAdorner()
	{
		UIElement adornedElement = _fromAdorner.AdornedElement;
		SelectionTool.GetSelectionTool((DependencyObject)(object)((adornedElement is FrameworkElement) ? adornedElement : null)).DeselectAll();
		UIElement adornedElement2 = _fromAdorner.AdornedElement;
		SelectionTool selectionTool = SelectionTool.GetSelectionTool((DependencyObject)(object)((adornedElement2 is FrameworkElement) ? adornedElement2 : null));
		UIElement adornedElement3 = _fromAdorner.AdornedElement;
		selectionTool.SelectItem((FrameworkElement)(object)((adornedElement3 is FrameworkElement) ? adornedElement3 : null), deselectOthers: false);
	}
}
