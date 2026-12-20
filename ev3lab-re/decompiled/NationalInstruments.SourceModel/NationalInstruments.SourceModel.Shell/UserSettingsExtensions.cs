using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Shell;

public static class UserSettingsExtensions
{
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SourceFile", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public static IUserSettingsManager GetUserSettingsManager(this Element element)
	{
		Envoy envoy = Envoy.GetProjectItem(element);
		if (envoy == null)
		{
			if (element is Project)
			{
				envoy = ((Project)element).ProjectItems.FirstOrDefault((Envoy item) => item is ProjectSettings);
			}
			if (envoy == null)
			{
				throw new InvalidOperationException("User settings not supported on Element's that aren't in a SourceFile/on a project item.");
			}
		}
		return envoy.QueryService<IUserSettingsManager>().FirstOrDefault();
	}

	public static void SetUserSetting(this Element element, IUserSetting setting)
	{
		IUserSettingsManager userSettingsManager = element.GetUserSettingsManager();
		userSettingsManager.SetUserSetting(setting);
	}

	public static IUserSetting GetUserSetting(this Element element, string name)
	{
		return element.GetUserSettingsManager().GetUserSetting(element, name);
	}

	public static void ClearUserSetting(this Element element, string key)
	{
		IUserSettingsManager userSettingsManager = element.GetUserSettingsManager();
		userSettingsManager.ClearUserSetting(element, key);
	}

	public static IEnumerable<IUserSetting> GetUserSettings(this Element element)
	{
		IUserSettingsManager userSettingsManager = element.GetUserSettingsManager();
		return userSettingsManager.Settings;
	}
}
