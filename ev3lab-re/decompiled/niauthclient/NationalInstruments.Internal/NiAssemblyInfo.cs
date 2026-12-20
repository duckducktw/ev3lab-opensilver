using System;

namespace NationalInstruments.Internal;

internal static class NiAssemblyInfo
{
	public const string Version = "2.0.0.16387";

	internal static readonly DateTime ExpireDate = new DateTime(2011, 5, 15);

	internal static readonly DateTime StartDate = new DateTime(2011, 1, 15);

	public static bool IsBetaExpired()
	{
		DateTime now = DateTime.Now;
		return now >= ExpireDate || now < StartDate;
	}
}
