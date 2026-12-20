using System;

namespace NationalInstruments.Internal;

internal class MStudioAssemblyInfo
{
	public const string Version = "12.0.405.146";

	public const int MajorVersion = 12;

	public const int MinorVersion = 0;

	public const int MaintVersion = 0;

	internal const string MSFamilyID = "MStudio_ADE_120000";

	internal static readonly DateTime StartDate = new DateTime(2011, 9, 1);

	internal static readonly DateTime ExpireDate = new DateTime(2012, 11, 1);

	public static bool IsBetaExpired()
	{
		DateTime now = DateTime.Now;
		if (!(now >= ExpireDate))
		{
			return now < StartDate;
		}
		return true;
	}
}
