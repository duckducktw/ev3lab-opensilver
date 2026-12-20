using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using NationalInstruments.Controls.LabVIEW.Design.ShapeBuilders;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Controls.LabVIEW.Design.Ribbons;

public partial class PathRibbonGroup : RibbonGroup
{
	private List<FrameworkElement> _selectedElements;

	public static readonly RibbonCommand MakePathCommand = DocumentCommands.CreateRibbonCommand("Combine", typeof(PathRibbonGroup), "Resources/makePath.png", "Resources/makePath.png");

	public static readonly RibbonCommand IntersectionCommand = DocumentCommands.CreateRibbonCommand("Intersection", typeof(PathRibbonGroup), "Resources/intersectArea.png", "Resources/intersectArea.png");

	public static readonly RibbonCommand UnionCommand = DocumentCommands.CreateRibbonCommand("Union", typeof(PathRibbonGroup), "Resources/unionArea.png", "Resources/unionArea.png");

	public static readonly RibbonCommand SubtractionCommand = DocumentCommands.CreateRibbonCommand("Subtraction", typeof(PathRibbonGroup), "Resources/subtractArea.png", "Resources/subtractArea.png");






	public PathRibbonGroup(IEnumerable<FrameworkElement> selection)
	{
		_selectedElements = new List<FrameworkElement>();
		_selectedElements.AddRange(selection);
		InitializeComponent();
		_makePath.Command = MakePathCommand;
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(MakePathCommand, OnMakePath, OnUpdateMakePath));
		_intersectArea.Command = IntersectionCommand;
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(IntersectionCommand, OnIntersectArea, OnUpdateAreaOperation));
		_unionArea.Command = UnionCommand;
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(UnionCommand, OnUnionArea, OnUpdateAreaOperation));
		_subtractArea.Command = SubtractionCommand;
		((UIElement)(object)this).GetCommandBindings().Add(new CommandBinding(SubtractionCommand, OnSubtractArea, OnUpdateAreaOperation));
	}

	public void OnUpdateMakePath(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = ShouldMakePathBeEnabled();
	}

	public void OnMakePath(object sender, ExecutedRoutedEventArgs e)
	{
		PathHelpers.MakePath((DependencyObject)(object)this);
	}

	public void OnUpdateAreaOperation(object sender, CanExecuteRoutedEventArgs e)
	{
		e.CanExecute = ShouldAreaOperationsBeEnabled();
	}

	public void OnIntersectArea(object sender, ExecutedRoutedEventArgs e)
	{
		PathHelpers.IntersectArea((DependencyObject)(object)this);
	}

	public void OnUnionArea(object sender, ExecutedRoutedEventArgs e)
	{
		PathHelpers.UnionArea((DependencyObject)(object)this);
	}

	public void OnSubtractArea(object sender, ExecutedRoutedEventArgs e)
	{
		PathHelpers.SubtractArea((DependencyObject)(object)this);
	}

	private bool ShouldMakePathBeEnabled()
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			if (selectedElement is Path && ((Path)((selectedElement is Path) ? selectedElement : null)).Data != null)
			{
				Geometry data = ((Path)((selectedElement is Path) ? selectedElement : null)).Data;
				foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)((PathGeometry)((data is PathGeometry) ? data : null)).Figures)
				{
					if (((PresentationFrameworkCollection<PathSegment>)(object)item.Segments).Count == 1 && ((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[0] is LineSegment)
					{
						num++;
					}
					else if (!item.IsClosed)
					{
						Point startPoint = item.StartPoint;
						if (!startPoint.Equals(PathHelpers.GetEndOfSegment(((IEnumerable<PathSegment>)item.Segments).Last())))
						{
							return true;
						}
					}
				}
				continue;
			}
			if (selectedElement is LVArc)
			{
				return true;
			}
			if (!(selectedElement is Panel))
			{
				continue;
			}
			foreach (UIElement item2 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)((selectedElement is Panel) ? selectedElement : null)).Children)
			{
				if (item2 is LVArc)
				{
					return true;
				}
			}
		}
		if (num > 1)
		{
			return true;
		}
		return false;
	}

	private bool ShouldAreaOperationsBeEnabled()
	{
		if (_selectedElements.Count < 2)
		{
			return false;
		}
		foreach (FrameworkElement selectedElement in _selectedElements)
		{
			if (selectedElement is Path && ((Path)((selectedElement is Path) ? selectedElement : null)).Data != null)
			{
				Geometry data = ((Path)((selectedElement is Path) ? selectedElement : null)).Data;
				foreach (PathFigure item in (PresentationFrameworkCollection<PathFigure>)(object)((PathGeometry)((data is PathGeometry) ? data : null)).Figures)
				{
					if (((PresentationFrameworkCollection<PathSegment>)(object)item.Segments).Count != 1 || !(((PresentationFrameworkCollection<PathSegment>)(object)item.Segments)[0] is LineSegment))
					{
						return true;
					}
				}
				continue;
			}
			if (selectedElement is LVArc)
			{
				return true;
			}
			if (selectedElement is Ellipse)
			{
				return true;
			}
			if (selectedElement is Panel)
			{
				foreach (UIElement item2 in (PresentationFrameworkCollection<UIElement>)(object)((Panel)((selectedElement is Panel) ? selectedElement : null)).Children)
				{
					if (item2 is LVArc)
					{
						return true;
					}
				}
			}
			else if (selectedElement is Rectangle)
			{
				return true;
			}
		}
		return false;
	}

}
