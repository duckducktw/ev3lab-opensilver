using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Microsoft.Silverlight.Testing.Harness;

public static class ResourceUtility
{
	public static string GetAllText(object instance, string fullEmbeddedResourceName)
	{
		if (instance == null)
		{
			throw new ArgumentNullException("instance");
		}
		Type type = instance.GetType();
		using (Stream stream = type.Assembly.GetManifestResourceStream(fullEmbeddedResourceName))
		{
			if (stream != null)
			{
				using (StreamReader streamReader = new StreamReader(stream))
				{
					return streamReader.ReadToEnd();
				}
			}
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "Embedded resource \"{0}\" not found in type \"{1}\"!", new object[2] { fullEmbeddedResourceName, type.Name });
		stringBuilder.AppendLine();
		stringBuilder.AppendLine();
		string[] manifestResourceNames = type.Assembly.GetManifestResourceNames();
		string[] array = manifestResourceNames;
		foreach (string text in array)
		{
			stringBuilder.AppendLine(string.Format(CultureInfo.InvariantCulture, "\t{0} (Embedded Resource)", new object[1] { text }));
		}
		throw new FileNotFoundException(stringBuilder.ToString());
	}
}
