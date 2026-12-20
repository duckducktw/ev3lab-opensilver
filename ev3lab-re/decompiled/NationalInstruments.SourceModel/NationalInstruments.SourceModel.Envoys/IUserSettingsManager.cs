using System.Collections.Generic;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Envoys;

public interface IUserSettingsManager
{
	IEnumerable<IUserSetting> Settings { get; }

	void SetUserSetting(IUserSetting setting);

	IUserSetting GetUserSetting(Element element, string name);

	void ClearUserSetting(Element element, string key);
}
