using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class ManhattanShaper
{
	public WireJoint Joint { get; private set; }

	public List<ManhattanShaperOffset> Offsets { get; private set; }

	public ManhattanShaperOffset UnifiedOffset { get; set; }

	public Point NewJointPoint
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			double x = Joint.X;
			Point point = UnifiedOffset.Point;
			double num = x + point.X;
			double y = Joint.Y;
			Point point2 = UnifiedOffset.Point;
			return new Point(num, y + point2.Y);
		}
	}

	public ManhattanShaper(WireJoint joint)
	{
		Joint = joint;
		Offsets = new List<ManhattanShaperOffset>();
	}

	public ManhattanShaper(WireJoint joint, IEnumerable<ManhattanShaperOffset> initialOffsets)
	{
		Joint = joint;
		Offsets = new List<ManhattanShaperOffset>(initialOffsets);
	}

	public ManhattanShaper(WireJoint joint, ManhattanShaperOffset unifiedOffset)
	{
		Joint = joint;
		UnifiedOffset = unifiedOffset;
	}
}
