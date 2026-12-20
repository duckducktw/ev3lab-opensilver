namespace NationalInstruments.Controls;

public class TimelineKeyFrameData
{
	private int _time;

	private object _value;

	public int Time => _time;

	public object Value => _value;

	public TimelineKeyFrameData(int time, object value)
	{
		_time = time;
		_value = value;
	}
}
