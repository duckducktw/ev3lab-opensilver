using System;
using System.IO;
using System.Reflection;
using System.Xml;

namespace NationalInstruments.X3.Shared;

public static class ConfigTokensUtility
{
	public static void GetPropertiesFromStream(object objectWithProperties, Stream s)
	{
		try
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.IgnoreWhitespace = true;
			xmlReaderSettings.IgnoreComments = true;
			using XmlReader xmlReader = XmlReader.Create(s, xmlReaderSettings);
			xmlReader.Read();
			xmlReader.Read();
			while (xmlReader.MoveToNextAttribute())
			{
				try
				{
					string name = xmlReader.Name;
					string value = xmlReader.Value;
					PropertyInfo property = objectWithProperties.GetType().GetProperty(name);
					if ((object)property == null)
					{
						continue;
					}
					if ((object)property.PropertyType == typeof(string))
					{
						property.SetValue(objectWithProperties, value, null);
						continue;
					}
					Type[] types = new Type[1] { typeof(string) };
					MethodInfo method = property.PropertyType.GetMethod("Parse", types);
					if ((object)method != null)
					{
						object[] parameters = new object[1] { value };
						object value2 = method.Invoke(null, parameters);
						property.SetValue(objectWithProperties, value2, null);
					}
				}
				catch (Exception)
				{
				}
			}
		}
		catch (Exception)
		{
		}
	}
}
