using System.Text.RegularExpressions;

namespace NationalInstruments.LabVIEW.FrontPanelRuntime;

public abstract class NameValidator
{
	public static bool IsValidName(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return false;
		}
		Regex regex = new Regex("[^a-zA-Z_0-9]");
		return !regex.IsMatch(name);
	}
}
