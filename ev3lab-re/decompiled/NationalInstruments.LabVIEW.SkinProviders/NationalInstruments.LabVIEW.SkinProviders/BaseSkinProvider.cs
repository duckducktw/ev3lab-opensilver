using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using NationalInstruments.LabVIEW.ExecutionFramework.Interfaces;

namespace NationalInstruments.LabVIEW.SkinProviders;

public abstract class BaseSkinProvider : ISkinProvider
{
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public string AssemblyPrefix => "/NationalInstruments.LabVIEW.SkinProviders.";

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	public string ComponentPrefix => ";component/";

	public virtual string Postfix => string.Empty;

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "element", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "uri", Justification = "TODO")]
	public static void ApplySkinToElement(FrameworkElement element, Uri uri)
	{
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private string GetAssemblyName(Type t)
	{
		string[] array = t.Assembly.FullName.Split(new char[1] { ',' });
		return array[0];
	}

	public string SkinPathFromType(Type t, bool forSilverlight)
	{
		string assemblyName = GetAssemblyName(t);
		if (!assemblyName.StartsWith("NationalInstruments.Controls.", StringComparison.Ordinal))
		{
			return string.Empty;
		}
		string text = assemblyName.Split(new char[1] { '.' })[^1];
		string text2 = AssemblyPrefix + text + ComponentPrefix + text + "." + Postfix;
		if (forSilverlight)
		{
			text2 += ".Silverlight";
		}
		return text2 + ".xaml";
	}
}
