using System.Runtime.Serialization;
using System.Security;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public class DigitalWaveformTestResult : ISerializable
{
	private const string FailuresKey = "Failures";

	private DigitalWaveformFailure[] _failures;

	public bool Success => _failures.Length == 0;

	internal DigitalWaveformTestResult(DigitalWaveformFailure[] failures)
	{
		_failures = failures;
	}

	protected DigitalWaveformTestResult(SerializationInfo info, StreamingContext context)
	{
		if (info == null)
		{
			throw ExceptionBuilderBase.ArgumentNull("info");
		}
		_failures = (DigitalWaveformFailure[])info.GetValue("Failures", typeof(DigitalWaveformFailure[]));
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

	public DigitalWaveformFailure[] GetFailures()
	{
		return _failures;
	}
}
