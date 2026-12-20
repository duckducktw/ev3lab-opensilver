using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.PropertyEditing;

[SuppressMessage("Microsoft.Design", "CA1019:DefineAccessorsForAttributeArguments", Justification = "Parameter name would violate other policies and property is not necessary")]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public class PropertyEditorAttribute : Attribute
{
	private readonly string _assemblyQualifiedName;

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Qualifed", Justification = "TODO")]
	public string EditorAssemblyQualifedName => _assemblyQualifiedName;

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "t", Justification = "TODO")]
	private static void VerifyTypeIsOk(Type t)
	{
	}

	public PropertyEditorAttribute(string editorAssemblyQualifiedName)
	{
		_assemblyQualifiedName = editorAssemblyQualifiedName;
	}
}
