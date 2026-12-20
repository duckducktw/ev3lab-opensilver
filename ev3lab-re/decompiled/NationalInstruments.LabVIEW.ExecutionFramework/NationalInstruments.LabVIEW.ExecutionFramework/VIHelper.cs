using System;
using System.IO;
using System.Reflection;

namespace NationalInstruments.LabVIEW.ExecutionFramework;

internal static class VIHelper
{
	public static string GetPanelXaml(MethodInfo methodInfo)
	{
		object[] customAttributes = methodInfo.GetCustomAttributes(typeof(PanelXamlAttribute), inherit: false);
		if (customAttributes == null || customAttributes.Length != 1)
		{
			throw new ExecutionException("VI Assembly not well formed.  Unable to get the VI caller attribute from the VI.");
		}
		PanelXamlAttribute panelXamlAttribute = customAttributes[0] as PanelXamlAttribute;
		if (panelXamlAttribute.IsResource)
		{
			Stream manifestResourceStream = methodInfo.DeclaringType.Assembly.GetManifestResourceStream(panelXamlAttribute.Xaml);
			using StreamReader streamReader = new StreamReader(manifestResourceStream);
			return streamReader.ReadToEnd();
		}
		return panelXamlAttribute.Xaml;
	}

	public static Type GetDataContextType(MethodInfo methodInfo)
	{
		object[] customAttributes = methodInfo.GetCustomAttributes(typeof(DataContextAttribute), inherit: false);
		if (customAttributes == null || customAttributes.Length != 1)
		{
			throw new ExecutionException("VI Assembly not well formed.  Unable to get the VI caller attribute from the VI.");
		}
		DataContextAttribute dataContextAttribute = customAttributes[0] as DataContextAttribute;
		return methodInfo.Module.Assembly.GetType(dataContextAttribute.DataContextType);
	}

	public static MethodInfo GetVICaller(MethodInfo methodInfo)
	{
		object[] customAttributes = methodInfo.GetCustomAttributes(typeof(VICallerAttribute), inherit: false);
		if (customAttributes == null || customAttributes.Length != 1)
		{
			throw new ExecutionException("VI Assembly not well formed.  Unable to get the VI caller attribute from the VI.");
		}
		VICallerAttribute vICallerAttribute = customAttributes[0] as VICallerAttribute;
		return methodInfo.Module.Assembly.GetType(vICallerAttribute.VIType).GetMethod(vICallerAttribute.MethodName);
	}
}
