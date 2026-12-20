namespace NationalInstruments.SourceModel.Modeling.Proxy;

public interface IEditingElementPropertyDiscriminator
{
	bool ShouldPushPropertyToProxyElement(PropertyIdentifier identifier, ProxiedElementEntry entry);

	bool ShouldPushPropertyToEditingElement(PropertyIdentifier identifier, ProxiedElementEntry entry);
}
