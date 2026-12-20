using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[MetadataAttribute]
public class CreateNewLargeImageAttribute : Attribute
{
	private readonly string _createNewLargeImage;

	public string CreateNewLargeImage => _createNewLargeImage;

	public CreateNewLargeImageAttribute(string createNewLargeImage)
	{
		_createNewLargeImage = createNewLargeImage;
	}
}
