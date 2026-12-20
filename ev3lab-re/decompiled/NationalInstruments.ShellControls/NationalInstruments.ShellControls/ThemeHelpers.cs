using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.ShellControls;

public static class ThemeHelpers
{
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Does not matter why it fails")]
	public static Style GetThemeStyle(string name)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		Style result = null;
		try
		{
			result = (Style)Application.Current.Resources[(object)name];
		}
		catch (Exception)
		{
		}
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Does not matter why it fails")]
	public static Style GetThemeStyle(Type type)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		Style result = null;
		try
		{
			result = (Style)Application.Current.Resources[(object)type];
		}
		catch (Exception)
		{
		}
		return result;
	}
}
