using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public struct TerminalGeometry
{
	private Rect _bounds;

	private Point _relativeHotspot;

	public Rect Bounds
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _bounds;
		}
	}

	public double Left
	{
		get
		{
			return _bounds.Left;
		}
		set
		{
			_bounds.X = value;
		}
	}

	public double Top
	{
		get
		{
			return _bounds.Top;
		}
		set
		{
			_bounds.Y = value;
		}
	}

	public double Width
	{
		get
		{
			return _bounds.Width;
		}
		set
		{
			_bounds.Width = value;
		}
	}

	public double Height
	{
		get
		{
			return _bounds.Height;
		}
		set
		{
			_bounds.Height = value;
		}
	}

	public double RelativeHotspotX
	{
		get
		{
			return _relativeHotspot.X;
		}
		set
		{
			_relativeHotspot.X = value;
		}
	}

	public double RelativeHotspotY
	{
		get
		{
			return _relativeHotspot.Y;
		}
		set
		{
			_relativeHotspot.Y = value;
		}
	}

	public Point RelativeHotspot
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _relativeHotspot;
		}
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			_relativeHotspot = value;
		}
	}

	public Point ActualHotspot
	{
		get
		{
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			return new Point(_bounds.Left + _bounds.Width * _relativeHotspot.X, _bounds.Top + _bounds.Height * _relativeHotspot.Y);
		}
	}

	public TerminalGeometry(Rect bounds, Point relativeHotspot)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		_bounds = default;
		_bounds = bounds;
		_relativeHotspot = default;
		_relativeHotspot = relativeHotspot;
	}

	public TerminalGeometry(double left, double top, double width, double height, double relativeHotspotX, double relativeHotspotY)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		_bounds = default;
		_bounds.X = left;
		_bounds.Y = top;
		_bounds.Width = width;
		_bounds.Height = height;
		_relativeHotspot = default;
		_relativeHotspot.X = relativeHotspotX;
		_relativeHotspot.Y = relativeHotspotY;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "ownerTerminal", Justification = "TODO")]
	public TerminalGeometry(double left, double top, double width, double height, double relativeHotspotX, double relativeHotspotY, Terminal ownerTerminal)
		: this(left, top, width, height, relativeHotspotX, relativeHotspotY)
	{
	}

	public override bool Equals(object obj)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (obj is TerminalGeometry terminalGeometry)
		{
			if (terminalGeometry.Bounds == _bounds)
			{
				return terminalGeometry.RelativeHotspot == _relativeHotspot;
			}
			return false;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return ((object)_bounds/*cast due to constrained. prefix*/).GetHashCode();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(TerminalGeometry lhs, TerminalGeometry rhs)
	{
		return lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(TerminalGeometry lhs, TerminalGeometry rhs)
	{
		return !lhs.Equals(rhs);
	}
}
