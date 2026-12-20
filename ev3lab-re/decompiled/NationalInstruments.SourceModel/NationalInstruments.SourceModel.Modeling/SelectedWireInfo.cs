using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public class SelectedWireInfo
{
	public string WireId { get; private set; }

	public WireJoint StartJoint { get; private set; }

	public Point StartPointInRoot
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

	public IEnumerable<SelectedWireSplitInfo> Splits { get; private set; }

	public bool RequiresJointMappings { get; private set; }

	public int NewStartJointIndex { get; set; }

	public SelectedWireInfo(string wireId, WireJoint startJoint, Point startPointInRoot, IEnumerable<SelectedWireSplitInfo> splits, bool requiresJointMappings)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		WireId = wireId;
		StartJoint = startJoint;
		StartPointInRoot = startPointInRoot;
		Splits = splits;
		RequiresJointMappings = requiresJointMappings;
	}
}
