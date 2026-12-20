using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class Face
{
	internal double ConstantCoordinate { get; set; }

	internal double End2 { get; set; }

	internal double End1 { get; set; }

	internal virtual TunnelableWeight Tunnelable { get; set; }

	public int Weight { get; set; }

	internal double FrontCushion { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal double DeadSpace { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal bool SourceEscapePointGenerated { get; set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal bool DestinationEscapePointGenerated { get; set; }

	internal string OwnerId { get; private set; }

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	internal Face(double coordinate, double end1, double end2, TunnelableWeight tunnelable, int weight, double frontCushion, double deadSpace, string ownerId)
		: this()
	{
		ConstantCoordinate = coordinate;
		End1 = end1;
		End2 = end2;
		Tunnelable = tunnelable;
		Weight = ((tunnelable == TunnelableWeight.Opaque || tunnelable == TunnelableWeight.TunnelEntryOnly) ? 999 : weight);
		FrontCushion = frontCushion;
		DeadSpace = deadSpace;
		SourceEscapePointGenerated = false;
		DestinationEscapePointGenerated = false;
		OwnerId = ownerId;
	}

	internal Face()
	{
	}

	internal void UpdateFaceWithCoordinates(double constantCoordinate, double end1, double end2)
	{
		ConstantCoordinate = constantCoordinate;
		End1 = end1;
		End2 = end2;
	}

	internal bool IsTunnelable(double constantCoordinate, double snapSize)
	{
		if (Tunnelable != TunnelableWeight.Opaque)
		{
			if (Tunnelable == TunnelableWeight.TunnelEntryOnly)
			{
				return constantCoordinate.IsTunnelablePosition(snapSize);
			}
			return true;
		}
		return false;
	}
}
