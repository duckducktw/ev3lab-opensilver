namespace NationalInstruments.X3.Plugins.SoundEditor;

public interface AggregationTemplate<AggregateType>
{
	AggregateType Compose(AggregateType agg1, AggregateType agg2);

	AggregateType Aggregate(int startIndex, int endIndex);
}
