using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Modeling;

public static class WireJointCollectionExtensions
{
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public static WireJoint AddNew(this IList<WireJoint> wireJoints, Point p)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		WireJoint wireJoint = new WireJoint(p);
		wireJoints.Add(wireJoint);
		return wireJoint;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public static WireJoint AddNew(this IList<WireJoint> wireJoints, Point p, WireJoint previousJoint)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		WireJoint wireJoint = new WireJoint(p);
		wireJoints.Add(wireJoint);
		wireJoint.Connect(previousJoint);
		return wireJoint;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "p", Justification = "TODO")]
	public static WireJoint AddNewSplit(this IList<WireJoint> wireJoints, Point p, WireJoint previousJoint, WireJoint nextJoint)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		WireJoint wireJoint = new WireJoint(p);
		wireJoints.Add(wireJoint);
		wireJoint.Split(previousJoint, nextJoint);
		return wireJoint;
	}
}
