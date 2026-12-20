using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization;

internal class JsonSerializerInternalWriter(JsonSerializer serializer) : JsonSerializerInternalBase(serializer)
{
	private readonly List<object> _serializeStack = new List<object>();

	private JsonSerializerProxy _internalSerializer;

	public void Serialize(JsonWriter jsonWriter, object value)
	{
		if (jsonWriter == null)
		{
			throw new ArgumentNullException("jsonWriter");
		}
		SerializeValue(jsonWriter, value, GetContractSafe(value), null, null, null);
	}

	private JsonSerializerProxy GetInternalSerializer()
	{
		if (_internalSerializer == null)
		{
			_internalSerializer = new JsonSerializerProxy(this);
		}
		return _internalSerializer;
	}

	private JsonContract GetContractSafe(object value)
	{
		if (value == null)
		{
			return null;
		}
		return Serializer.ContractResolver.ResolveContract(value.GetType());
	}

	private void SerializePrimitive(JsonWriter writer, object value, JsonPrimitiveContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty)
	{
		if ((object)contract.UnderlyingType == typeof(byte[]) && ShouldWriteType(TypeNameHandling.Objects, contract, member, containerContract, containerProperty))
		{
			writer.WriteStartObject();
			WriteTypeProperty(writer, contract.CreatedType);
			writer.WritePropertyName("$value");
			writer.WriteValue(value);
			writer.WriteEndObject();
		}
		else
		{
			writer.WriteValue(value);
		}
	}

	private void SerializeValue(JsonWriter writer, object value, JsonContract valueContract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty)
	{
		if (value == null)
		{
			writer.WriteNull();
			return;
		}
		JsonConverter jsonConverter;
		if (((jsonConverter = member?.Converter) != null || (jsonConverter = containerProperty?.ItemConverter) != null || (jsonConverter = containerContract?.ItemConverter) != null || (jsonConverter = valueContract.Converter) != null || (jsonConverter = Serializer.GetMatchingConverter(valueContract.UnderlyingType)) != null || (jsonConverter = valueContract.InternalConverter) != null) && jsonConverter.CanWrite)
		{
			SerializeConvertable(writer, jsonConverter, value, valueContract, containerContract, containerProperty);
			return;
		}
		switch (valueContract.ContractType)
		{
		case JsonContractType.Object:
			SerializeObject(writer, value, (JsonObjectContract)valueContract, member, containerContract, containerProperty);
			break;
		case JsonContractType.Array:
		{
			JsonArrayContract jsonArrayContract = (JsonArrayContract)valueContract;
			if (!jsonArrayContract.IsMultidimensionalArray)
			{
				SerializeList(writer, jsonArrayContract.CreateWrapper(value), jsonArrayContract, member, containerContract, containerProperty);
			}
			else
			{
				SerializeMultidimensionalArray(writer, (Array)value, jsonArrayContract, member, containerContract, containerProperty);
			}
			break;
		}
		case JsonContractType.Primitive:
			SerializePrimitive(writer, value, (JsonPrimitiveContract)valueContract, member, containerContract, containerProperty);
			break;
		case JsonContractType.String:
			SerializeString(writer, value, (JsonStringContract)valueContract);
			break;
		case JsonContractType.Dictionary:
		{
			JsonDictionaryContract jsonDictionaryContract = (JsonDictionaryContract)valueContract;
			SerializeDictionary(writer, jsonDictionaryContract.CreateWrapper(value), jsonDictionaryContract, member, containerContract, containerProperty);
			break;
		}
		case JsonContractType.Dynamic:
			SerializeDynamic(writer, (IDynamicMetaObjectProvider)value, (JsonDynamicContract)valueContract, member, containerContract, containerProperty);
			break;
		case JsonContractType.Linq:
			((JToken)value).WriteTo(writer, (Serializer.Converters != null) ? Serializer.Converters.ToArray() : null);
			break;
		}
	}

	private bool? ResolveIsReference(JsonContract contract, JsonProperty property, JsonContainerContract collectionContract, JsonProperty containerProperty)
	{
		bool? result = null;
		if (property != null)
		{
			result = property.IsReference;
		}
		if (!result.HasValue && containerProperty != null)
		{
			result = containerProperty.ItemIsReference;
		}
		if (!result.HasValue && collectionContract != null)
		{
			result = collectionContract.ItemIsReference;
		}
		if (!result.HasValue)
		{
			result = contract.IsReference;
		}
		return result;
	}

	private bool ShouldWriteReference(object value, JsonProperty property, JsonContract valueContract, JsonContainerContract collectionContract, JsonProperty containerProperty)
	{
		if (value == null)
		{
			return false;
		}
		if (valueContract.ContractType == JsonContractType.Primitive || valueContract.ContractType == JsonContractType.String)
		{
			return false;
		}
		bool? flag = ResolveIsReference(valueContract, property, collectionContract, containerProperty);
		if (!flag.HasValue)
		{
			flag = ((valueContract.ContractType != JsonContractType.Array) ? new bool?(HasFlag(Serializer.PreserveReferencesHandling, PreserveReferencesHandling.Objects)) : new bool?(HasFlag(Serializer.PreserveReferencesHandling, PreserveReferencesHandling.Arrays)));
		}
		if (!flag.Value)
		{
			return false;
		}
		return Serializer.ReferenceResolver.IsReferenced(this, value);
	}

	private bool ShouldWriteProperty(object memberValue, JsonProperty property)
	{
		if (property.NullValueHandling.GetValueOrDefault(Serializer.NullValueHandling) == NullValueHandling.Ignore && memberValue == null)
		{
			return false;
		}
		if (HasFlag(property.DefaultValueHandling.GetValueOrDefault(Serializer.DefaultValueHandling), DefaultValueHandling.Ignore) && MiscellaneousUtils.ValueEquals(memberValue, property.GetResolvedDefaultValue()))
		{
			return false;
		}
		return true;
	}

	private bool CheckForCircularReference(JsonWriter writer, object value, JsonProperty property, JsonContract contract, JsonContainerContract containerContract, JsonProperty containerProperty)
	{
		if (value == null || contract.ContractType == JsonContractType.Primitive || contract.ContractType == JsonContractType.String)
		{
			return true;
		}
		ReferenceLoopHandling? referenceLoopHandling = null;
		if (property != null)
		{
			referenceLoopHandling = property.ReferenceLoopHandling;
		}
		if (!referenceLoopHandling.HasValue && containerProperty != null)
		{
			referenceLoopHandling = containerProperty.ItemReferenceLoopHandling;
		}
		if (!referenceLoopHandling.HasValue && containerContract != null)
		{
			referenceLoopHandling = containerContract.ItemReferenceLoopHandling;
		}
		if (_serializeStack.IndexOf(value) != -1)
		{
			string text = "Self referencing loop detected";
			if (property != null)
			{
				text += " for property '{0}'".FormatWith(CultureInfo.InvariantCulture, property.PropertyName);
			}
			text += " with type '{0}'.".FormatWith(CultureInfo.InvariantCulture, value.GetType());
			switch (referenceLoopHandling.GetValueOrDefault(Serializer.ReferenceLoopHandling))
			{
			case ReferenceLoopHandling.Error:
				throw JsonSerializationException.Create(null, writer.ContainerPath, text, null);
			case ReferenceLoopHandling.Ignore:
				if (TraceWriter != null && TraceWriter.LevelFilter >= TraceLevel.Verbose)
				{
					TraceWriter.Trace(TraceLevel.Verbose, JsonPosition.FormatMessage(null, writer.Path, text + ". Skipping serializing self referenced value."), null);
				}
				return false;
			case ReferenceLoopHandling.Serialize:
				if (TraceWriter != null && TraceWriter.LevelFilter >= TraceLevel.Verbose)
				{
					TraceWriter.Trace(TraceLevel.Verbose, JsonPosition.FormatMessage(null, writer.Path, text + ". Serializing self referenced value."), null);
				}
				return true;
			}
		}
		return true;
	}

	private void WriteReference(JsonWriter writer, object value)
	{
		string reference = GetReference(writer, value);
		if (TraceWriter != null && TraceWriter.LevelFilter >= TraceLevel.Info)
		{
			TraceWriter.Trace(TraceLevel.Info, JsonPosition.FormatMessage(null, writer.Path, "Writing object reference to Id '{0}' for {1}.".FormatWith(CultureInfo.InvariantCulture, reference, value.GetType())), null);
		}
		writer.WriteStartObject();
		writer.WritePropertyName("$ref");
		writer.WriteValue(reference);
		writer.WriteEndObject();
	}

	private string GetReference(JsonWriter writer, object value)
	{
		try
		{
			return Serializer.ReferenceResolver.GetReference(this, value);
		}
		catch (Exception ex)
		{
			throw JsonSerializationException.Create(null, writer.ContainerPath, "Error writing object reference for '{0}'.".FormatWith(CultureInfo.InvariantCulture, value.GetType()), ex);
		}
	}

	internal static bool TryConvertToString(object value, Type type, out string s)
	{
		TypeConverter converter = ConvertUtils.GetConverter(type);
		if (converter != null && (object)converter.GetType() != typeof(TypeConverter) && converter.CanConvertTo(typeof(string)))
		{
			s = converter.ConvertToString(value);
			return true;
		}
		if (value is Guid || value is Uri || value is TimeSpan)
		{
			s = value.ToString();
			return true;
		}
		if (value is Type)
		{
			s = ((Type)value).AssemblyQualifiedName;
			return true;
		}
		s = null;
		return false;
	}

	private void SerializeString(JsonWriter writer, object value, JsonStringContract contract)
	{
		OnSerializing(writer, contract, value);
		TryConvertToString(value, contract.UnderlyingType, out var s);
		writer.WriteValue(s);
		OnSerialized(writer, contract, value);
	}

	private void OnSerializing(JsonWriter writer, JsonContract contract, object value)
	{
		if (TraceWriter != null && TraceWriter.LevelFilter >= TraceLevel.Info)
		{
			TraceWriter.Trace(TraceLevel.Info, JsonPosition.FormatMessage(null, writer.Path, "Started serializing {0}".FormatWith(CultureInfo.InvariantCulture, contract.UnderlyingType)), null);
		}
		contract.InvokeOnSerializing(value, Serializer.Context);
	}

	private void OnSerialized(JsonWriter writer, JsonContract contract, object value)
	{
		if (TraceWriter != null && TraceWriter.LevelFilter >= TraceLevel.Info)
		{
			TraceWriter.Trace(TraceLevel.Info, JsonPosition.FormatMessage(null, writer.Path, "Finished serializing {0}".FormatWith(CultureInfo.InvariantCulture, contract.UnderlyingType)), null);
		}
		contract.InvokeOnSerialized(value, Serializer.Context);
	}

	private void SerializeObject(JsonWriter writer, object value, JsonObjectContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty)
	{
		OnSerializing(writer, contract, value);
		_serializeStack.Add(value);
		WriteObjectStart(writer, value, contract, member, collectionContract, containerProperty);
		int top = writer.Top;
		foreach (JsonProperty property in contract.Properties)
		{
			try
			{
				if (CalculatePropertyValues(writer, value, contract, member, property, out var memberContract, out var memberValue))
				{
					writer.WritePropertyName(property.PropertyName);
					SerializeValue(writer, memberValue, memberContract, property, contract, member);
				}
			}
			catch (Exception ex)
			{
				if (IsErrorHandled(value, contract, property.PropertyName, null, writer.ContainerPath, ex))
				{
					HandleError(writer, top);
					continue;
				}
				throw;
			}
		}
		writer.WriteEndObject();
		_serializeStack.RemoveAt(_serializeStack.Count - 1);
		OnSerialized(writer, contract, value);
	}

	private bool CalculatePropertyValues(JsonWriter writer, object value, JsonContainerContract contract, JsonProperty member, JsonProperty property, out JsonContract memberContract, out object memberValue)
	{
		if (!property.Ignored && property.Readable && ShouldSerialize(writer, property, value) && IsSpecified(writer, property, value))
		{
			if (property.PropertyContract == null)
			{
				property.PropertyContract = Serializer.ContractResolver.ResolveContract(property.PropertyType);
			}
			memberValue = property.ValueProvider.GetValue(value);
			memberContract = (TypeExtensions.IsSealed(property.PropertyContract.UnderlyingType) ? property.PropertyContract : GetContractSafe(memberValue));
			if (ShouldWriteProperty(memberValue, property))
			{
				if (ShouldWriteReference(memberValue, property, memberContract, contract, member))
				{
					writer.WritePropertyName(property.PropertyName);
					WriteReference(writer, memberValue);
					return false;
				}
				if (!CheckForCircularReference(writer, memberValue, property, memberContract, contract, member))
				{
					return false;
				}
				if (memberValue == null)
				{
					JsonObjectContract jsonObjectContract = contract as JsonObjectContract;
					Required required = property._required ?? jsonObjectContract?.ItemRequired ?? Required.Default;
					if (required == Required.Always)
					{
						throw JsonSerializationException.Create(null, writer.ContainerPath, "Cannot write a null value for property '{0}'. Property requires a value.".FormatWith(CultureInfo.InvariantCulture, property.PropertyName), null);
					}
				}
				return true;
			}
		}
		memberContract = null;
		memberValue = null;
		return false;
	}

	private void WriteObjectStart(JsonWriter writer, object value, JsonContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty)
	{
		writer.WriteStartObject();
		if (ResolveIsReference(contract, member, collectionContract, containerProperty) ?? HasFlag(Serializer.PreserveReferencesHandling, PreserveReferencesHandling.Objects))
		{
			WriteReferenceIdProperty(writer, contract.UnderlyingType, value);
		}
		if (ShouldWriteType(TypeNameHandling.Objects, contract, member, collectionContract, containerProperty))
		{
			WriteTypeProperty(writer, contract.UnderlyingType);
		}
	}

	private void WriteReferenceIdProperty(JsonWriter writer, Type type, object value)
	{
		string reference = GetReference(writer, value);
		if (TraceWriter != null && TraceWriter.LevelFilter >= TraceLevel.Verbose)
		{
			TraceWriter.Trace(TraceLevel.Verbose, JsonPosition.FormatMessage(null, writer.Path, "Writing object reference Id '{0}' for {1}.".FormatWith(CultureInfo.InvariantCulture, reference, type)), null);
		}
		writer.WritePropertyName("$id");
		writer.WriteValue(reference);
	}

	private void WriteTypeProperty(JsonWriter writer, Type type)
	{
		string typeName = ReflectionUtils.GetTypeName(type, Serializer.TypeNameAssemblyFormat, Serializer.Binder);
		if (TraceWriter != null && TraceWriter.LevelFilter >= TraceLevel.Verbose)
		{
			TraceWriter.Trace(TraceLevel.Verbose, JsonPosition.FormatMessage(null, writer.Path, "Writing type name '{0}' for {1}.".FormatWith(CultureInfo.InvariantCulture, typeName, type)), null);
		}
		writer.WritePropertyName("$type");
		writer.WriteValue(typeName);
	}

	private bool HasFlag(DefaultValueHandling value, DefaultValueHandling flag)
	{
		return (value & flag) == flag;
	}

	private bool HasFlag(PreserveReferencesHandling value, PreserveReferencesHandling flag)
	{
		return (value & flag) == flag;
	}

	private bool HasFlag(TypeNameHandling value, TypeNameHandling flag)
	{
		return (value & flag) == flag;
	}

	private void SerializeConvertable(JsonWriter writer, JsonConverter converter, object value, JsonContract contract, JsonContainerContract collectionContract, JsonProperty containerProperty)
	{
		if (ShouldWriteReference(value, null, contract, collectionContract, containerProperty))
		{
			WriteReference(writer, value);
		}
		else if (CheckForCircularReference(writer, value, null, contract, collectionContract, containerProperty))
		{
			_serializeStack.Add(value);
			if (TraceWriter != null && TraceWriter.LevelFilter >= TraceLevel.Info)
			{
				TraceWriter.Trace(TraceLevel.Info, JsonPosition.FormatMessage(null, writer.Path, "Started serializing {0} with converter {1}.".FormatWith(CultureInfo.InvariantCulture, value.GetType(), converter.GetType())), null);
			}
			converter.WriteJson(writer, value, GetInternalSerializer());
			if (TraceWriter != null && TraceWriter.LevelFilter >= TraceLevel.Info)
			{
				TraceWriter.Trace(TraceLevel.Info, JsonPosition.FormatMessage(null, writer.Path, "Finished serializing {0} with converter {1}.".FormatWith(CultureInfo.InvariantCulture, value.GetType(), converter.GetType())), null);
			}
			_serializeStack.RemoveAt(_serializeStack.Count - 1);
		}
	}

	private void SerializeList(JsonWriter writer, IWrappedCollection values, JsonArrayContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty)
	{
		OnSerializing(writer, contract, values.UnderlyingCollection);
		_serializeStack.Add(values.UnderlyingCollection);
		bool flag = WriteStartArray(writer, values.UnderlyingCollection, contract, member, collectionContract, containerProperty);
		writer.WriteStartArray();
		int top = writer.Top;
		int num = 0;
		foreach (object value in values)
		{
			try
			{
				JsonContract jsonContract = contract.FinalItemContract ?? GetContractSafe(value);
				if (ShouldWriteReference(value, null, jsonContract, contract, member))
				{
					WriteReference(writer, value);
				}
				else if (CheckForCircularReference(writer, value, null, jsonContract, contract, member))
				{
					SerializeValue(writer, value, jsonContract, null, contract, member);
				}
			}
			catch (Exception ex)
			{
				if (IsErrorHandled(values.UnderlyingCollection, contract, num, null, writer.ContainerPath, ex))
				{
					HandleError(writer, top);
					continue;
				}
				throw;
			}
			finally
			{
				num++;
			}
		}
		writer.WriteEndArray();
		if (flag)
		{
			writer.WriteEndObject();
		}
		_serializeStack.RemoveAt(_serializeStack.Count - 1);
		OnSerialized(writer, contract, values.UnderlyingCollection);
	}

	private void SerializeMultidimensionalArray(JsonWriter writer, Array values, JsonArrayContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty)
	{
		OnSerializing(writer, contract, values);
		_serializeStack.Add(values);
		bool flag = WriteStartArray(writer, values, contract, member, collectionContract, containerProperty);
		SerializeMultidimensionalArray(writer, values, contract, member, writer.Top, new int[0]);
		if (flag)
		{
			writer.WriteEndObject();
		}
		_serializeStack.RemoveAt(_serializeStack.Count - 1);
		OnSerialized(writer, contract, values);
	}

	private void SerializeMultidimensionalArray(JsonWriter writer, Array values, JsonArrayContract contract, JsonProperty member, int initialDepth, int[] indices)
	{
		int num = indices.Length;
		int[] array = new int[num + 1];
		for (int i = 0; i < num; i++)
		{
			array[i] = indices[i];
		}
		writer.WriteStartArray();
		for (int j = 0; j < values.GetLength(num); j++)
		{
			array[num] = j;
			if (array.Length == values.Rank)
			{
				object value = values.GetValue(array);
				try
				{
					JsonContract jsonContract = contract.FinalItemContract ?? GetContractSafe(value);
					if (ShouldWriteReference(value, null, jsonContract, contract, member))
					{
						WriteReference(writer, value);
					}
					else if (CheckForCircularReference(writer, value, null, jsonContract, contract, member))
					{
						SerializeValue(writer, value, jsonContract, null, contract, member);
					}
				}
				catch (Exception ex)
				{
					if (IsErrorHandled(values, contract, j, null, writer.ContainerPath, ex))
					{
						HandleError(writer, initialDepth + 1);
						continue;
					}
					throw;
				}
			}
			else
			{
				SerializeMultidimensionalArray(writer, values, contract, member, initialDepth + 1, array);
			}
		}
		writer.WriteEndArray();
	}

	private bool WriteStartArray(JsonWriter writer, object values, JsonArrayContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty)
	{
		bool flag = ResolveIsReference(contract, member, containerContract, containerProperty) ?? HasFlag(Serializer.PreserveReferencesHandling, PreserveReferencesHandling.Arrays);
		bool flag2 = ShouldWriteType(TypeNameHandling.Arrays, contract, member, containerContract, containerProperty);
		bool flag3 = flag || flag2;
		if (flag3)
		{
			writer.WriteStartObject();
			if (flag)
			{
				WriteReferenceIdProperty(writer, contract.UnderlyingType, values);
			}
			if (flag2)
			{
				WriteTypeProperty(writer, values.GetType());
			}
			writer.WritePropertyName("$values");
		}
		if (contract.ItemContract == null)
		{
			contract.ItemContract = Serializer.ContractResolver.ResolveContract(contract.CollectionItemType ?? typeof(object));
		}
		return flag3;
	}

	private void SerializeDynamic(JsonWriter writer, IDynamicMetaObjectProvider value, JsonDynamicContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty)
	{
		OnSerializing(writer, contract, value);
		_serializeStack.Add(value);
		WriteObjectStart(writer, value, contract, member, collectionContract, containerProperty);
		int top = writer.Top;
		foreach (JsonProperty property in contract.Properties)
		{
			if (!property.HasMemberAttribute)
			{
				continue;
			}
			try
			{
				if (CalculatePropertyValues(writer, value, contract, member, property, out var memberContract, out var memberValue))
				{
					writer.WritePropertyName(property.PropertyName);
					SerializeValue(writer, memberValue, memberContract, property, contract, member);
				}
			}
			catch (Exception ex)
			{
				if (IsErrorHandled(value, contract, property.PropertyName, null, writer.ContainerPath, ex))
				{
					HandleError(writer, top);
					continue;
				}
				throw;
			}
		}
		foreach (string dynamicMemberName in value.GetDynamicMemberNames())
		{
			if (!value.TryGetMember(dynamicMemberName, out var value2))
			{
				continue;
			}
			try
			{
				JsonContract contractSafe = GetContractSafe(value2);
				if (CheckForCircularReference(writer, value2, null, contractSafe, contract, member))
				{
					string name = ((contract.PropertyNameResolver != null) ? contract.PropertyNameResolver(dynamicMemberName) : dynamicMemberName);
					writer.WritePropertyName(name);
					SerializeValue(writer, value2, contractSafe, null, contract, member);
				}
			}
			catch (Exception ex2)
			{
				if (IsErrorHandled(value, contract, dynamicMemberName, null, writer.ContainerPath, ex2))
				{
					HandleError(writer, top);
					continue;
				}
				throw;
			}
		}
		writer.WriteEndObject();
		_serializeStack.RemoveAt(_serializeStack.Count - 1);
		OnSerialized(writer, contract, value);
	}

	private bool ShouldWriteType(TypeNameHandling typeNameHandlingFlag, JsonContract contract, JsonProperty member, JsonContainerContract containerContract, JsonProperty containerProperty)
	{
		TypeNameHandling value = member?.TypeNameHandling ?? containerProperty?.ItemTypeNameHandling ?? containerContract?.ItemTypeNameHandling ?? Serializer.TypeNameHandling;
		if (HasFlag(value, typeNameHandlingFlag))
		{
			return true;
		}
		if (HasFlag(value, TypeNameHandling.Auto))
		{
			if (member != null)
			{
				if ((object)contract.UnderlyingType != member.PropertyContract.CreatedType)
				{
					return true;
				}
			}
			else if (containerContract != null && containerContract.ItemContract != null && (object)contract.UnderlyingType != containerContract.ItemContract.CreatedType)
			{
				return true;
			}
		}
		return false;
	}

	private void SerializeDictionary(JsonWriter writer, IWrappedDictionary values, JsonDictionaryContract contract, JsonProperty member, JsonContainerContract collectionContract, JsonProperty containerProperty)
	{
		OnSerializing(writer, contract, values.UnderlyingDictionary);
		_serializeStack.Add(values.UnderlyingDictionary);
		WriteObjectStart(writer, values.UnderlyingDictionary, contract, member, collectionContract, containerProperty);
		if (contract.ItemContract == null)
		{
			contract.ItemContract = Serializer.ContractResolver.ResolveContract(contract.DictionaryValueType ?? typeof(object));
		}
		int top = writer.Top;
		foreach (DictionaryEntry value2 in values)
		{
			string propertyName = GetPropertyName(value2);
			propertyName = ((contract.PropertyNameResolver != null) ? contract.PropertyNameResolver(propertyName) : propertyName);
			try
			{
				object value = value2.Value;
				JsonContract jsonContract = contract.FinalItemContract ?? GetContractSafe(value);
				if (ShouldWriteReference(value, null, jsonContract, contract, member))
				{
					writer.WritePropertyName(propertyName);
					WriteReference(writer, value);
				}
				else if (CheckForCircularReference(writer, value, null, jsonContract, contract, member))
				{
					writer.WritePropertyName(propertyName);
					SerializeValue(writer, value, jsonContract, null, contract, member);
				}
			}
			catch (Exception ex)
			{
				if (IsErrorHandled(values.UnderlyingDictionary, contract, propertyName, null, writer.ContainerPath, ex))
				{
					HandleError(writer, top);
					continue;
				}
				throw;
			}
		}
		writer.WriteEndObject();
		_serializeStack.RemoveAt(_serializeStack.Count - 1);
		OnSerialized(writer, contract, values.UnderlyingDictionary);
	}

	private string GetPropertyName(DictionaryEntry entry)
	{
		if (ConvertUtils.IsConvertible(entry.Key))
		{
			return Convert.ToString(entry.Key, CultureInfo.InvariantCulture);
		}
		if (TryConvertToString(entry.Key, entry.Key.GetType(), out var s))
		{
			return s;
		}
		return entry.Key.ToString();
	}

	private void HandleError(JsonWriter writer, int initialDepth)
	{
		ClearErrorContext();
		if (writer.WriteState == WriteState.Property)
		{
			writer.WriteNull();
		}
		while (writer.Top > initialDepth)
		{
			writer.WriteEnd();
		}
	}

	private bool ShouldSerialize(JsonWriter writer, JsonProperty property, object target)
	{
		if (property.ShouldSerialize == null)
		{
			return true;
		}
		bool flag = property.ShouldSerialize(target);
		if (TraceWriter != null && TraceWriter.LevelFilter >= TraceLevel.Verbose)
		{
			TraceWriter.Trace(TraceLevel.Verbose, JsonPosition.FormatMessage(null, writer.Path, "ShouldSerialize result for property '{0}' on {1}: {2}".FormatWith(CultureInfo.InvariantCulture, property.PropertyName, property.DeclaringType, flag)), null);
		}
		return flag;
	}

	private bool IsSpecified(JsonWriter writer, JsonProperty property, object target)
	{
		if (property.GetIsSpecified == null)
		{
			return true;
		}
		bool flag = property.GetIsSpecified(target);
		if (TraceWriter != null && TraceWriter.LevelFilter >= TraceLevel.Verbose)
		{
			TraceWriter.Trace(TraceLevel.Verbose, JsonPosition.FormatMessage(null, writer.Path, "IsSpecified result for property '{0}' on {1}: {2}".FormatWith(CultureInfo.InvariantCulture, property.PropertyName, property.DeclaringType, flag)), null);
		}
		return flag;
	}
}
