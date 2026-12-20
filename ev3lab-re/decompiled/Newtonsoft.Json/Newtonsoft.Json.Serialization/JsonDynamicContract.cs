using System;

namespace Newtonsoft.Json.Serialization;

public class JsonDynamicContract : JsonContainerContract
{
	public JsonPropertyCollection Properties { get; private set; }

	public Func<string, string> PropertyNameResolver { get; set; }

	public JsonDynamicContract(Type underlyingType)
		: base(underlyingType)
	{
		ContractType = JsonContractType.Dynamic;
		Properties = new JsonPropertyCollection(UnderlyingType);
	}
}
