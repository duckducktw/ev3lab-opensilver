using System.Runtime.Serialization;
using System.Security;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public class DigitalWaveformFailure : ISerializable
{
	private const string SampleIndexKey = "SampleIndex";

	private const string ExpectedSampleIndexKey = "ExpectedSampleIndex";

	private const string SignalIndexKey = "SignalIndex";

	private const string ActualStateKey = "ActualState";

	private const string ExpectedStateKey = "ExpectedState";

	private int _sampleIndex;

	private int _expectedSampleIndex;

	private int _signalIndex;

	private DigitalState _actualState;

	private DigitalState _expectedState;

	public int SampleIndex => _sampleIndex;

	public int ExpectedSampleIndex => _expectedSampleIndex;

	public int SignalIndex => _signalIndex;

	public DigitalState ActualState => _actualState;

	public DigitalState ExpectedState => _expectedState;

	internal DigitalWaveformFailure(int sampleIndex, int expectedSampleIndex, int signalIndex, DigitalState actualState, DigitalState expectedState)
	{
		_sampleIndex = sampleIndex;
		_expectedSampleIndex = expectedSampleIndex;
		_signalIndex = signalIndex;
		_actualState = actualState;
		_expectedState = expectedState;
	}

	protected DigitalWaveformFailure(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_sampleIndex = info.GetInt32("SampleIndex");
		_expectedSampleIndex = info.GetInt32("ExpectedSampleIndex");
		_signalIndex = info.GetInt32("SignalIndex");
		_actualState = (DigitalState)info.GetValue("ActualState", typeof(DigitalState));
		_expectedState = (DigitalState)info.GetValue("ExpectedState", typeof(DigitalState));
	}

	[SecurityCritical]
	protected virtual void GetObjectData(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
	}

	[SecurityCritical]
	void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
	{
		GetObjectData(info, context);
	}
}
