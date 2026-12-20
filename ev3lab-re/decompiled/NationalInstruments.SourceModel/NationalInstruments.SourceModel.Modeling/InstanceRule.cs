namespace NationalInstruments.SourceModel.Modeling;

public abstract class InstanceRule : ModelBatchRule
{
	public Element RegisteringElement { get; set; }

	public Element TargetElement { get; set; }
}
