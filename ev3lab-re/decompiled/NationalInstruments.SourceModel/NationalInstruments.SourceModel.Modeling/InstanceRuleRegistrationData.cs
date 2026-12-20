using System;

namespace NationalInstruments.SourceModel.Modeling;

public class InstanceRuleRegistrationData
{
	public Type RuleType { get; set; }

	public Element RegisteringElement { get; set; }

	public Element TargetElement { get; set; }
}
