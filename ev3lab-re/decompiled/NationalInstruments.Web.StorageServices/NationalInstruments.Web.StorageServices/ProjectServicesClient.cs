using System;
using System.ComponentModel.Composition;
using System.Globalization;
using System.Text.RegularExpressions;
using NationalInstruments.Web.StorageServices.Internal;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.StorageServices;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(ProjectServicesClient))]
public abstract class ProjectServicesClient
{
	private static readonly Regex _nameRegex = new Regex("^(([\\w\\.\\- _]+/)*?[\\w\\.\\- _]+?)(?<ext>\\.\\w{1,})?$");

	private static readonly Regex _reservedNameRegex = new Regex("^(([\\w\\- _]+/)*?(con|prn|aux|nul|com1|com2|com3|com4|com5|com6|com7|com8|com9|lpt1|lpt2|lpt3|lpt4|lpt5|lpt6|lpt7|lpt8|lpt9))(?<ext>\\.\\w{1,})?$");

	protected ClientArgs ClientArgs { get; private set; }

	public StorageType StorageType => ClientArgs.Type;

	public event EventHandler<GetProjectsForCurrentUserCompletedEventArgs> GetProjectsForCurrentUserCompleted;

	public event EventHandler<CreateProjectCompletedEventArgs> CreateProjectCompleted;

	protected ProjectServicesClient(ClientArgs clientArgs)
	{
		ClientArgs = clientArgs;
	}

	public static ProjectServicesClient Create(ClientArgs clientArgs)
	{
		if (clientArgs == null)
		{
			throw new ArgumentNullException("clientArgs");
		}
		return clientArgs.Type switch
		{
			StorageType.WebStorage => (ProjectServicesClient)new WebProjectServicesClient(clientArgs), 
			StorageType.LocalStorage => new LocalProjectServicesClient(clientArgs), 
			StorageType.ZipStorage => new ZipProjectServicesClient(clientArgs), 
			_ => throw new NotSupportedException(), 
		};
	}

	public void GetProjectsForCurrentUserAsync()
	{
		GetProjectsForCurrentUserAsync(null);
	}

	public void GetProjectsForCurrentUserAsync(object userState)
	{
		GetProjectsForCurrentUserAsync(userState, null);
	}

	public void GetProjectsForCurrentUserAsync(Action<GetProjectsForCurrentUserCompletedEventArgs> callback)
	{
		GetProjectsForCurrentUserAsync(null, callback);
	}

	public abstract void GetProjectsForCurrentUserAsync(object userState, Action<GetProjectsForCurrentUserCompletedEventArgs> callback);

	protected virtual void OnGetProjectsForCurrentUserCompleted(GetProjectsForCurrentUserCompletedEventArgs args, Action<GetProjectsForCurrentUserCompletedEventArgs> callback)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		callback?.Invoke(args);
		if (GetProjectsForCurrentUserCompleted != null)
		{
			GetProjectsForCurrentUserCompleted(this, args);
		}
	}

	public void CreateProjectAsync(ProjectMetadata metadata)
	{
		if (metadata == null)
		{
			throw new ArgumentNullException("metadata");
		}
		CreateProjectAsync(metadata, null);
	}

	public void CreateProjectAsync(ProjectMetadata metadata, object userState)
	{
		if (metadata == null)
		{
			throw new ArgumentNullException("metadata");
		}
		CreateProjectAsync(metadata, userState, null);
	}

	public void CreateProjectAsync(ProjectMetadata metadata, Action<CreateProjectCompletedEventArgs> callback)
	{
		CreateProjectAsync(metadata, null, callback);
	}

	public abstract void CreateProjectAsync(ProjectMetadata metadata, object userState, Action<CreateProjectCompletedEventArgs> callback);

	protected virtual void OnCreateProjectCompleted(CreateProjectCompletedEventArgs args, Action<CreateProjectCompletedEventArgs> callback)
	{
		if (args == null)
		{
			throw new ArgumentNullException("args");
		}
		callback?.Invoke(args);
		if (CreateProjectCompleted != null)
		{
			CreateProjectCompleted(this, args);
		}
	}

	public abstract IProjectProvider CreateProjectProvider(string projectId);

	public abstract IReadOnlyProjectProvider CreateReadOnlyProjectProvider(string projectId);

	public static bool IsValidItemIdentifier(string id, bool checkExtension)
	{
		Match match = _nameRegex.Match(id);
		if (match.Success)
		{
			if (checkExtension && !match.Groups["ext"].Success)
			{
				return false;
			}
			return !_reservedNameRegex.IsMatch(id.ToLower(CultureInfo.CurrentCulture));
		}
		return false;
	}
}
