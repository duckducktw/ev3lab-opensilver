namespace NationalInstruments.Controls.Primitives;

public interface IProxy<T> where T : class
{
	bool CanUpdate { get; }

	T Value { get; }

	void Update(T value);
}
