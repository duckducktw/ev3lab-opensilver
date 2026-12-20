using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public class CreateNewSmallImageAttribute : Attribute
{
	private readonly string _createNewSmallImage;

	public string CreateNewSmallImage => _createNewSmallImage;

	public CreateNewSmallImageAttribute(string createNewSmallImage)
	{
		_createNewSmallImage = createNewSmallImage;
	}
}
