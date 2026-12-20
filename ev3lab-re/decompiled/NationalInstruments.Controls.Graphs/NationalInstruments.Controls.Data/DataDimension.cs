using NationalInstruments.Restricted;

namespace NationalInstruments.Controls.Data;

public sealed class DataDimension
{
	private readonly DataDimensionSource _privateBackingFieldForProperty_Source;

	private readonly DataDimensionScale _privateBackingFieldForProperty_Scale;

	public int Index { get; internal set; }

	public bool IsInstanceDependent
	{
		get
		{
			if (!Source.IsInstanceSpecific)
			{
				return Scale.IsInstanceSpecific;
			}
			return true;
		}
	}

	public DataDimensionSource Source => _privateBackingFieldForProperty_Source;

	public DataDimensionScale Scale => _privateBackingFieldForProperty_Scale;

	public override string ToString()
	{
		string format = ((Index < 0) ? "{0}: Source={2}, Scale={3}" : "{0}: Index={1}, Source={2}, Scale={3}");
		return format.FormatWithCurrentCulture(GetType().Name, Index, Source, Scale);
	}

	private void InitializeInstance()
	{
		Index = -1;
	}

	public DataDimension(DataDimensionSource source, DataDimensionScale scale)
	{
		source.GuardParam("source").NotNull();
		scale.GuardParam("scale").NotNull();
		_privateBackingFieldForProperty_Source = source;
		_privateBackingFieldForProperty_Scale = scale;
		InitializeInstance();
	}
}
