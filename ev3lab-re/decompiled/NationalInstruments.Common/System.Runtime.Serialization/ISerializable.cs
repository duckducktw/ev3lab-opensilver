namespace System.Runtime.Serialization;

internal interface ISerializable
{
	void GetObjectData(SerializationInfo info, StreamingContext context);
}
