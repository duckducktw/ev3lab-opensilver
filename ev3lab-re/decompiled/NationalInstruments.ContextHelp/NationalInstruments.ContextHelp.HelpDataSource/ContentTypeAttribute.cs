using System;
using System.ComponentModel.Composition;

namespace NationalInstruments.ContextHelp.HelpDataSource;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
[MetadataAttribute]
public sealed class ContentTypeAttribute : Attribute
{
	private readonly string _contentType;

	public string ContentType => _contentType;

	public ContentTypeAttribute(string contentType)
	{
		_contentType = contentType;
	}
}
