using System.Windows;

namespace NationalInstruments.Controls.Primitives;

public sealed class AlignmentArgs
{
	private readonly double _xOffset;

	private readonly double _yOffset;

	private readonly Point _referencePoint;

	private readonly Rect _contextBounds;

	private readonly Size _itemSize;

	public double XOffset => _xOffset;

	public double YOffset => _yOffset;

	public Point ReferencePoint
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _referencePoint;
		}
	}

	public Rect ContextBounds
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _contextBounds;
		}
	}

	public Size ItemSize
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _itemSize;
		}
	}

	public AlignmentArgs(double xOffset, double yOffset, Point referencePoint, Rect contextBounds, Size itemSize)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		_xOffset = xOffset;
		_yOffset = yOffset;
		_referencePoint = referencePoint;
		_contextBounds = contextBounds;
		_itemSize = itemSize;
	}
}
