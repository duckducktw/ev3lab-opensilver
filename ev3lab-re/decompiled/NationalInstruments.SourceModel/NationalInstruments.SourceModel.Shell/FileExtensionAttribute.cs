using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Shell;

[MetadataAttribute]
[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[SuppressMessage("Microsoft.Performance", "CA1813:AvoidUnsealedAttributes", Justification = "TODO")]
public class FileExtensionAttribute : Attribute
{
	private readonly string _fileExtension;

	public string FileExtension => _fileExtension;

	public FileExtensionAttribute(string fileExtension)
	{
		_fileExtension = fileExtension;
	}
}
