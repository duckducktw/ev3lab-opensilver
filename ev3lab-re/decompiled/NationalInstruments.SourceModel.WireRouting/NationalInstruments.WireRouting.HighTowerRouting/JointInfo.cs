using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Windows;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.WireRouting.HighTowerRouting;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class JointInfo
{
	internal bool IsConnectedToTerminal { get; private set; }

	internal Point Point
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

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	internal WireJoint OriginalJoint { get; private set; }

	internal WireInfo Wire { get; private set; }

	internal List<JointInfo> AdjacentJoints { get; set; }

	internal JointInfo(WireJoint joint, WireInfo wire)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		OriginalJoint = joint;
		Point = joint.DiagramPoint.TransformTo(joint.Wire.Diagram.RootDiagram).Point;
		IsConnectedToTerminal = joint.Terminal != null;
		AdjacentJoints = new List<JointInfo>();
		Wire = wire;
	}
}
