using System.Xml.Serialization;

namespace NationalInstruments.SourceModel.Envoys;

public interface ISerializableUserSetting : IUserSetting, IXmlSerializable
{
	void BindToItem(Envoy item);
}
