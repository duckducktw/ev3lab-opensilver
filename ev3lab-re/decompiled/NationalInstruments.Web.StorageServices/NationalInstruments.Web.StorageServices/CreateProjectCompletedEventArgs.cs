using System;
using System.ComponentModel;

namespace NationalInstruments.Web.StorageServices;

public class CreateProjectCompletedEventArgs : AsyncCompletedEventArgs
{
	private string _projectId;

	public string ProjectId
	{
		get
		{
			RaiseExceptionIfNecessary();
			return _projectId;
		}
	}

	public CreateProjectCompletedEventArgs(string projectId, Exception error, bool canceled, object userState)
		: base(error, canceled, userState)
	{
		_projectId = projectId;
	}
}
