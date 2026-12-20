using System.Windows;

namespace NationalInstruments.LabVIEW.VI.Design;

public class ApplicationSeam
{
	private static Application _current;

	public static bool IsTest { get; set; }

	public static Application Current
	{
		get
		{
			if (IsTest)
			{
				return _current;
			}
			return Application.Current;
		}
		set
		{
			_current = value;
		}
	}

	public ApplicationSeam(bool isTest)
	{
		IsTest = IsTest;
	}
}
