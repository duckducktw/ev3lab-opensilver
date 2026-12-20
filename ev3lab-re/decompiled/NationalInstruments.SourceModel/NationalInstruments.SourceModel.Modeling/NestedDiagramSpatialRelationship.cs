using System;
using System.Runtime.CompilerServices;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public class NestedDiagramSpatialRelationship
{
	private NestedDiagram _leftTopDiagram;

	private NestedDiagram _rightBottomDiagram;

	public bool Stacked { get; private set; }

	public SpatialOrientation Orientation { get; private set; }

	public NestedDiagram LeftDiagram
	{
		get
		{
			if (Stacked || Orientation == SpatialOrientation.Vertical)
			{
				throw new InvalidOperationException("Cannot get left diagram if relationship is vertical");
			}
			return _leftTopDiagram;
		}
	}

	public NestedDiagram TopDiagram
	{
		get
		{
			if (Stacked || Orientation == SpatialOrientation.Horizontal)
			{
				throw new InvalidOperationException("Cannot get top diagram if relationship is horizontal");
			}
			return _leftTopDiagram;
		}
	}

	public NestedDiagram RightDiagram
	{
		get
		{
			if (Stacked || Orientation == SpatialOrientation.Vertical)
			{
				throw new InvalidOperationException("Cannot get right diagram if relationship is vertical");
			}
			return _rightBottomDiagram;
		}
	}

	public NestedDiagram BottomDiagram
	{
		get
		{
			if (Stacked || Orientation == SpatialOrientation.Horizontal)
			{
				throw new InvalidOperationException("Cannot get bottom diagram if relationship is horizontal");
			}
			return _rightBottomDiagram;
		}
	}

	public Rect Separator
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		private set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public NestedDiagramSpatialRelationship(SpatialOrientation orientation, NestedDiagram leftTop, NestedDiagram rightBottom, Rect separator)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Orientation = orientation;
		_leftTopDiagram = leftTop;
		_rightBottomDiagram = rightBottom;
		Separator = separator;
	}

	public NestedDiagramSpatialRelationship(bool stacked)
	{
		Stacked = stacked;
	}
}
