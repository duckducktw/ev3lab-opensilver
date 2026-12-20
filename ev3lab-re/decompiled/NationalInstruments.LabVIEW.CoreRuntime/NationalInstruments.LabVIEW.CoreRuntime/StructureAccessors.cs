using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.SourceModel.Design;

namespace NationalInstruments.LabVIEW.CoreRuntime;

[Library("VI\\.Lib")]
public static class StructureAccessors
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[VirtualInstrument("Bundle\\ Point")]
	[Parameter("point")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	public static Point SetPoint(double x, double y)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		return new Point(x, y);
	}

	[VirtualInstrument("Unbundle\\ Point")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "y", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "1#", Justification = "Haveto")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "x", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1021:AvoidOutParameters", MessageId = "2#", Justification = "Haveto")]
	public static void GetPoint(Point point, out double x, out double y)
	{
		x = point.X;
		y = point.Y;
	}
}
