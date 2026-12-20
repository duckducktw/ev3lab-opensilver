using System;
using System.Text.RegularExpressions;

namespace NationalInstruments.Internal;

internal sealed class FileLicense
{
	private Version _version;

	private string _component;

	private string _prefix;

	private string _license;

	public Version Version => _version;

	public string License => _license;

	public string Component => _component;

	public string Prefix => _prefix;

	private FileLicense(string license)
	{
		_component = (_prefix = string.Empty);
		_license = license;
		_version = new Version(0, 0, 0, 0);
		string[] array = Regex.Split(license, ",");
		if (array.Length > 0)
		{
			_prefix = array[0];
			Match match = Regex.Match(array[0], "(\\D+)(\\d+\\.\\d+)");
			if (match.Success)
			{
				_version = new Version(match.Groups[2].Value);
				_component = match.Groups[1].Value;
			}
		}
	}

	private static string GetDirectory(string fileName)
	{
		return null;
	}
}
