namespace NationalInstruments.ContextHelp.HelpDataSource;

public struct HelpSourceInfo
{
	public string HelpLocation { get; set; }

	public string HelpFormat { get; set; }

	public string HelpId { get; set; }

	public HelpSourceInfo(string helpLocation, string helpFormat, string helpId)
	{
		this = default;
		HelpLocation = helpLocation;
		HelpFormat = helpFormat;
		HelpId = helpId;
	}

	public override bool Equals(object obj)
	{
		if (obj is HelpSourceInfo helpSourceInfo)
		{
			if (HelpLocation == helpSourceInfo.HelpLocation && HelpFormat == helpSourceInfo.HelpFormat)
			{
				return HelpId == helpSourceInfo.HelpId;
			}
			return false;
		}
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(HelpSourceInfo sourceInfo1, HelpSourceInfo sourceInfo2)
	{
		return sourceInfo1.Equals(sourceInfo2);
	}

	public static bool operator !=(HelpSourceInfo sourceInfo1, HelpSourceInfo sourceInfo2)
	{
		return !sourceInfo1.Equals(sourceInfo2);
	}
}
