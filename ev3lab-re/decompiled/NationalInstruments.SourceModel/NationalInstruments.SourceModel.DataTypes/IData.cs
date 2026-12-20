using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.DataTypes;

public interface IData
{
	IDataType DataType { get; }

	object Data { get; }

	T GetScalarValue<T>(T defaultValue);

	void SetScalarValue<T>(T value);

	T GetNamedValue<T>(T defaultValue, string name);

	void SetNamedValue<T>(string name, T value);

	T GetIndexedValue<T>(T defaultValue, long index);

	void SetIndexedValue<T>(T value, long index);

	T GetIndexedValue<T>(T defaultValue, long index1, long index2);

	void SetIndexedValue<T>(T value, long index, long index2);

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "indices", Justification = "TODO")]
	T GetIndexedValue<T>(T defaultValue, params long[] indices);

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "indices", Justification = "TODO")]
	void SetIndexedValue<T>(T value, params int[] indices);

	long GetArrayLength(int rank);

	IData GetIndexedData(long index);

	IData GetIndexedData(long index1, long index2);

	[SuppressMessage("Microsoft.Naming", "CA1726:UsePreferredTerms", MessageId = "indices", Justification = "TODO")]
	IData GetIndexedData(params long[] indices);

	IData GetNamedData(string name);
}
