namespace NationalInstruments.LabVIEW.VI.SourceModel;

public sealed class WiredValue
{
	private static WiredValue _singleton;

	public static WiredValue Singleton
	{
		get
		{
			if (_singleton == null)
			{
				_singleton = new WiredValue();
			}
			return _singleton;
		}
	}

	private WiredValue()
	{
	}
}
