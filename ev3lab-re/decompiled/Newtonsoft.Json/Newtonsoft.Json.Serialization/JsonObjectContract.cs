using System;
using System.Reflection;

namespace Newtonsoft.Json.Serialization;

public class JsonObjectContract : JsonContainerContract
{
	private bool? _hasRequiredOrDefaultValueProperties;

	public MemberSerialization MemberSerialization { get; set; }

	public Required? ItemRequired { get; set; }

	public JsonPropertyCollection Properties { get; private set; }

	public JsonPropertyCollection ConstructorParameters { get; private set; }

	public ConstructorInfo OverrideConstructor { get; set; }

	public ConstructorInfo ParametrizedConstructor { get; set; }

	internal bool HasRequiredOrDefaultValueProperties
	{
		get
		{
			if (!_hasRequiredOrDefaultValueProperties.HasValue)
			{
				_hasRequiredOrDefaultValueProperties = false;
				if ((ItemRequired ?? Required.Default) != Required.Default)
				{
					_hasRequiredOrDefaultValueProperties = true;
				}
				else
				{
					foreach (JsonProperty property in Properties)
					{
						if (property.Required == Required.Default)
						{
							DefaultValueHandling? defaultValueHandling = (DefaultValueHandling?)((uint?)property.DefaultValueHandling & 2u);
							if (defaultValueHandling != DefaultValueHandling.Populate || !defaultValueHandling.HasValue || !property.Writable)
							{
								continue;
							}
						}
						_hasRequiredOrDefaultValueProperties = true;
						break;
					}
				}
			}
			return _hasRequiredOrDefaultValueProperties.Value;
		}
	}

	public JsonObjectContract(Type underlyingType)
		: base(underlyingType)
	{
		ContractType = JsonContractType.Object;
		Properties = new JsonPropertyCollection(UnderlyingType);
		ConstructorParameters = new JsonPropertyCollection(UnderlyingType);
	}
}
