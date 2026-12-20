namespace NationalInstruments.X3.DataLogExperiment.DataServices;

public class DatalogGraphProgramTrigger
{
	private bool _isEnabled;

	public bool IsEnabled
	{
		get
		{
			return _isEnabled;
		}
		set
		{
			if (_isEnabled != value)
			{
				_isEnabled = value;
				if (value && AllowDefaultValueChange)
				{
					AllowDefaultValueChange = false;
				}
			}
		}
	}

	public double Value { get; set; }

	public bool AllowDefaultValueChange { get; private set; }

	public DatalogGraphProgramTrigger(double value)
	{
		Value = value;
		AllowDefaultValueChange = true;
	}
}
