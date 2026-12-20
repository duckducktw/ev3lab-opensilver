using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;

namespace NationalInstruments.SourceModel.Shell;

public abstract class PresentationResourceProvider : IProvidePresentationResources
{
	private Uri _dictionaryUri;

	private Uri _applicationDictionaryUri;

	protected PresentationResourceProvider(string resourceName)
		: this(resourceName, null)
	{
	}

	protected PresentationResourceProvider(string resourceName, string applicationResourceName)
	{
		if (!string.IsNullOrEmpty(resourceName))
		{
			_dictionaryUri = ResourceHelpers.MakeResourceUri(GetType(), resourceName);
		}
		if (!string.IsNullOrEmpty(applicationResourceName))
		{
			_applicationDictionaryUri = ResourceHelpers.MakeResourceUri(GetType(), applicationResourceName);
		}
	}

	public virtual ResourceDictionary GetResources()
	{
		if (_dictionaryUri != null)
		{
			return LoadDictionary(_dictionaryUri);
		}
		return null;
	}

	public virtual ResourceDictionary GetApplicationResources()
	{
		if (_applicationDictionaryUri != null)
		{
			return LoadDictionary(_applicationDictionaryUri);
		}
		return null;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private ResourceDictionary LoadDictionary(Uri resourceUri)
	{
		// OpenSilver port: ResourceDictionary.Source is a no-op auto-property in OpenSilver;
		// load via compiled XAML factory in ResourceHelpers.LoadDictionary instead.
		ResourceDictionary val = ResourceHelpers.LoadDictionary(resourceUri);
		if (val == null)
		{
			val = new ResourceDictionary();
		}
		val.Source = resourceUri;
		return val;
	}
}
