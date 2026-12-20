namespace NationalInstruments.Controls.Internal;

internal interface IWeakEventListener<TSource>
{
	void Add(TSource source);

	void Remove(TSource source);

	void Replace(TSource oldSource, TSource newSource);
}
