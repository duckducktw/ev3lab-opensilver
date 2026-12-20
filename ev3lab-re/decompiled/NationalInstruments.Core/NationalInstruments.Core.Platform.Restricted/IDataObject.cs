using System;

namespace NationalInstruments.Core.Platform.Restricted;

public interface IDataObject
{
	object GetData(string dataType);

	object GetData(Type dataType);

	object GetData(string dataType, bool convert);

	bool GetDataPresent(string dataType);

	bool GetDataPresent(Type dataType);

	bool GetDataPresent(string dataType, bool convert);

	string[] GetFormats();

	string[] GetFormats(bool autoConvert);

	void SetData(object data);

	void SetData(string dataType, object data);

	void SetData(Type dataType, object data);

	void SetData(string dataType, object data, bool convert);
}
