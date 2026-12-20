using System;
using System.ComponentModel;

namespace NationalInstruments.Web.StorageServices.Project;

public class ReadMetadataCompletedEventArgs : AsyncCompletedEventArgs
{
	private ProjectMetadata _metadata;

	public ProjectMetadata Metadata
	{
		get
		{
			RaiseExceptionIfNecessary();
			return _metadata;
		}
	}

	public ReadMetadataCompletedEventArgs(ProjectMetadata metadata)
		: this(metadata, null, canceled: false, null)
	{
	}

	public ReadMetadataCompletedEventArgs(ProjectMetadata metadata, Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
		_metadata = metadata;
	}
}
