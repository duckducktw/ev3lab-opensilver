using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public struct BorderNodeGeometry(Rect bounds, BorderNodeDocking docking)
{
	private Rect _bounds = bounds;

	private BorderNodeDocking _docking = docking;

	public Rect Bounds
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return _bounds;
		}
	}

	public BorderNodeDocking Docking => _docking;

	public override bool Equals(object obj)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (obj is BorderNodeGeometry borderNodeGeometry)
		{
			if (borderNodeGeometry.Bounds == Bounds)
			{
				return borderNodeGeometry.Docking == Docking;
			}
			return false;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return ((object)Bounds/*cast due to constrained. prefix*/).GetHashCode();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator !=(BorderNodeGeometry lhs, BorderNodeGeometry rhs)
	{
		return !lhs.Equals(rhs);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "rhs", Justification = "TODO")]
	public static bool operator ==(BorderNodeGeometry lhs, BorderNodeGeometry rhs)
	{
		return lhs.Equals(rhs);
	}
}
