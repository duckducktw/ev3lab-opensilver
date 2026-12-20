namespace NationalInstruments.SourceModel.Modeling;

public class SimplifyJointChange
{
	public SimplifyJointChangeReason Reason { get; private set; }

	public WireJoint OriginalJoint { get; private set; }

	public WireJoint ReplacementJoint { get; private set; }

	public SimplifyJointChange(SimplifyJointChangeReason reason, WireJoint originalJoint, WireJoint replacementJoint)
	{
		Reason = reason;
		OriginalJoint = originalJoint;
		ReplacementJoint = replacementJoint;
	}
}
