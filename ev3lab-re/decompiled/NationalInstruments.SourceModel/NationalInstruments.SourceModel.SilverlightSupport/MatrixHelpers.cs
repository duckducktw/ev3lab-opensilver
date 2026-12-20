using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Media;

namespace NationalInstruments.SourceModel.SilverlightSupport;

public static class MatrixHelpers
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "b", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "a", Justification = "TODO")]
	public static Matrix Multiply(Matrix a, Matrix b)
	{
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		return new Matrix(a.M11 * b.M11 + a.M12 * b.M21, a.M12 * b.M12 + a.M12 * b.M22, a.M21 * b.M11 + a.M22 * b.M21, a.M21 * b.M12 + a.M22 * b.M22, a.M11 * b.OffsetX + a.M12 * b.OffsetY + a.OffsetX, a.M21 * b.OffsetX + a.M22 * b.OffsetY + a.OffsetY);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "a", Justification = "TODO")]
	public static Matrix Invert(Matrix a)
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		double num = a.M11 * a.M22 * 1.0 - a.M11 * a.OffsetY * 0.0 - a.M12 * a.M21 * 1.0 + a.M12 * a.OffsetY * 0.0 + a.OffsetX * a.M21 * 0.0 - a.OffsetX * a.M22 * 0.0;
		if (num == 0.0)
		{
			throw new InvalidOperationException("Matrix not invertible.");
		}
		Matrix result = default;
		result.M11 = (a.M22 * 1.0 - a.OffsetY * 0.0) / num;
		result.M12 = (a.OffsetX * 0.0 - a.M12 * 1.0) / num;
		result.M21 = (a.OffsetY * 0.0 - a.M21 * 1.0) / num;
		result.M22 = (a.M11 * 1.0 - a.OffsetX * 0.0) / num;
		result.OffsetX = (a.M12 * a.OffsetY - a.OffsetX * a.M22) / num;
		result.OffsetY = (a.OffsetX * a.M21 - a.M11 * a.OffsetY) / num;
		return result;
	}
}
