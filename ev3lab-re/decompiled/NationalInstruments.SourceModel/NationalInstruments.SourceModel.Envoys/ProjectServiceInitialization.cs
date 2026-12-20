using System.ComponentModel.Composition;
using NationalInstruments.Composition;

namespace NationalInstruments.SourceModel.Envoys;

public class ProjectServiceInitialization<T> : IProjectServiceInitialization where T : ProjectService, new()
{
	[Import]
	public ICompositionHost Host { get; set; }

	public IProjectService BindToProjectItem(Envoy envoy)
	{
		if (VerifyBinding(envoy))
		{
			ProjectService projectService = CreateService();
			projectService.Attach(envoy);
			return projectService;
		}
		return null;
	}

	protected virtual ProjectService CreateService()
	{
		return Host.CreateInstance<T>();
	}

	protected virtual bool VerifyBinding(Envoy envoy)
	{
		return true;
	}
}
