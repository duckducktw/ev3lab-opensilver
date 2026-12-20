namespace NationalInstruments.SourceModel.Modeling;

public class DummyElement : Element
{
	public override SourceFile File => null;

	public override IModel Model => null;

	public override IMessageGroupScope MessageScope => null;

	public override ITransactionManager TransactionManager => null;

	public override ITransactionRecruiter TransactionRecruiter => null;

	public override IRuleRegistrar RuleRegistrar => null;

	internal override ITransactionRecruiter ReleaseUnattachedRecruiter()
	{
		return null;
	}
}
