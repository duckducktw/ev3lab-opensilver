using System;
using System.IO;

namespace NationalInstruments.X3.Shared;

public class CrashPaths
{
	public const string LastCrashLogNameWPF = "ev3-last-crash-wpf-6F3DD012-9F27-4EDC-912A-5281BED36611.log";

	public const string LastDebugLogNameWPF = "ev3-last-log-wpf-6F3DD012-9F27-4EDC-912A-5281BED36611.log";

	public const string LastCrashLogNameSilverlight = "ev3-last-crash-sl-6F3DD012-9F27-4EDC-912A-5281BED36611.log";

	public const string LastDebugLogNameSilverlight = "ev3-last-log-sl-6F3DD012-9F27-4EDC-912A-5281BED36611.log";

	public const string LastRunWasBadName = "ev3-last-run-bad-6F3DD012-9F27-4EDC-912A-5281BED36611.log";

	public const string DateFormatString = "{0:yyyy-MM-dd_hh-mm-ss-tt}";

	public const string CrashLogNameWPF = "ev3-crash-wpf-{0:yyyy-MM-dd_hh-mm-ss-tt}.log";

	public const string DebugLogNameWPF = "ev3-log-wpf-{0:yyyy-MM-dd_hh-mm-ss-tt}.log";

	public const string CrashLogNameSilverlight = "ev3-crash-sl-{0:yyyy-MM-dd_hh-mm-ss-tt}.log";

	public const string DebugLogNameSilverlight = "ev3-log-sl-{0:yyyy-MM-dd_hh-mm-ss-tt}.log";

	public const string CrashReportName = "ev3-crashreport-{0:yyyy-MM-dd_hh-mm-ss-tt}.log";

	public static string LogDirectory { get; private set; }

	public static string CrashReportDirectory { get; private set; }

	public static string LastCrashLogPathWPF { get; private set; }

	public static string LastDebugLogPathWPF { get; private set; }

	public static string LastCrashLogPathSilverlight { get; private set; }

	public static string LastDebugLogPathSilverlight { get; private set; }

	public static string LastRunWasBadPath { get; private set; }

	public static string CurrentTimeString => $"{DateTime.Now:yyyy-MM-dd_hh-mm-ss-tt}";

	static CrashPaths()
	{
		LogDirectory = Path.Combine(Helpers.LocalAppDataDirectory, "logs");
		CrashReportDirectory = Path.Combine(Helpers.LocalAppDataDirectory, "crashreports");
		LastCrashLogPathWPF = Path.Combine(LogDirectory, "ev3-last-crash-wpf-6F3DD012-9F27-4EDC-912A-5281BED36611.log");
		LastDebugLogPathWPF = Path.Combine(LogDirectory, "ev3-last-log-wpf-6F3DD012-9F27-4EDC-912A-5281BED36611.log");
		LastCrashLogPathSilverlight = Path.Combine(LogDirectory, "ev3-last-crash-sl-6F3DD012-9F27-4EDC-912A-5281BED36611.log");
		LastDebugLogPathSilverlight = Path.Combine(LogDirectory, "ev3-last-log-sl-6F3DD012-9F27-4EDC-912A-5281BED36611.log");
		LastRunWasBadPath = Path.Combine(LogDirectory, "ev3-last-run-bad-6F3DD012-9F27-4EDC-912A-5281BED36611.log");
	}
}
