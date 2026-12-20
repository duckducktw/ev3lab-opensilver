using System.Globalization;
using NationalInstruments.Restricted;

namespace NationalInstruments;

public sealed class ComplexWaveformSample<TData>
{
	private ComplexWaveform<TData> _waveform;

	private int _sampleIndex;

	public ComplexWaveform<TData> Owner => _waveform;

	public TData Value
	{
		get
		{
			return _waveform.ComplexData[_sampleIndex];
		}
		set
		{
			if (!_waveform.ComplexData[_sampleIndex].Equals(value))
			{
				_waveform.ComplexData[_sampleIndex] = value;
				_waveform.OnChanged(new WaveformChangedEventArgs<TData>(_waveform, _sampleIndex));
			}
		}
	}

	public int Index => _sampleIndex;

	internal ComplexWaveformSample(ComplexWaveform<TData> waveform, int sampleIndex)
	{
		_waveform = waveform;
		_sampleIndex = sampleIndex;
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}: Index={1}, Value={2}", new object[3]
		{
			GetType().Name,
			Index,
			Value
		});
	}
}
