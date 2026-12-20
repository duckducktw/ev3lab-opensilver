using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class LatchedState
{
	private bool _value;

	private bool _latched;

	public bool Latched { get; set; }

	public bool Value
	{
		get
		{
			bool value = _value;
			_value = false;
			_latched = false;
			return value;
		}
		set
		{
			if (!_latched && value)
			{
				_value = value;
				_latched = true;
			}
		}
	}

	public LatchedState(bool value)
	{
		Value = value;
	}

	public static implicit operator LatchedState(bool value)
	{
		return new LatchedState(value);
	}

	public static LatchedState FromBool(bool value)
	{
		return new LatchedState(value);
	}

	public static implicit operator bool(LatchedState value)
	{
		return value?.Value ?? false;
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Tobool", Justification = "Requireed for other CA issue")]
	public static bool Tobool(LatchedState value)
	{
		return value.Value;
	}
}
