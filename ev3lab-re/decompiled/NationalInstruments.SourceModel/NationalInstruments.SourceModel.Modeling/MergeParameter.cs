using System.Collections.Generic;
using System.Globalization;

namespace NationalInstruments.SourceModel.Modeling;

public class MergeParameter
{
	public string ReplaceToken { get; private set; }

	public Dictionary<string, string> DataPairs { get; private set; }

	public MergeParameter(string replaceToken, string data)
	{
		ReplaceToken = replaceToken;
		DataPairs = new Dictionary<string, string>();
		data = data.Replace("{", "{{").Replace("}", "}}").Replace("\\;", "{0}")
			.Replace("\\=", "{1}");
		string[] array = data.Split(new char[1] { ';' });
		string[] array2 = array;
		foreach (string text in array2)
		{
			string[] array3 = text.Split(new char[1] { '=' });
			DataPairs.Add(string.Format(CultureInfo.InvariantCulture, array3[0], new object[2] { ';', '=' }), string.Format(CultureInfo.InvariantCulture, array3[1], new object[2] { ';', '=' }));
		}
	}
}
