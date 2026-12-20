using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ManhattanShaperOffset
{
	public ManhattanShaperOrigin Origin { get; set; }

	public ManhattanShaperWeight Weight { get; set; }

	public Point Point
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public ManhattanShaperOffset(Point point, IWireShapingElement element)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Point = point;
		Weight = ((element.EffectedWirePart == WireShapingWirePart.Terminal) ? ManhattanShaperWeight.Heavy : ManhattanShaperWeight.Light);
		Origin = ((element.EffectedWirePart != WireShapingWirePart.Terminal) ? ManhattanShaperOrigin.Segment : ManhattanShaperOrigin.Terminal);
	}

	public ManhattanShaperOffset(Point point, ManhattanShaperOrigin origin)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Point = point;
		Origin = origin;
		Weight = ManhattanShaperWeight.Light;
	}
}
