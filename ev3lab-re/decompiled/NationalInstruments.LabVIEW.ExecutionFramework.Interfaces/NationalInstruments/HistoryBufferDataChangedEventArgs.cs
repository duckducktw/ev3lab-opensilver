using System;

namespace NationalInstruments;

public class HistoryBufferDataChangedEventArgs : EventArgs
{
	private int _numNewPoints;

	public int NumberOfNewPoints => _numNewPoints;

	public HistoryBufferDataChangedEventArgs(int numberOfNewPoints)
	{
		_numNewPoints = numberOfNewPoints;
	}
}
