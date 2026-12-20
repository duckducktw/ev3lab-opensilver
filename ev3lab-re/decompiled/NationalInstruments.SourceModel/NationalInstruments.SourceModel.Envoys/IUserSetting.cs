using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Envoys;

public interface IUserSetting
{
	Element Element { get; }

	string Key { get; }
}
