using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Envoys;

public abstract class ProjectService : IProjectService
{
	private Envoy _associatedItem;

	public Envoy AssociatedItem => _associatedItem;

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public virtual void Attach(Envoy associatedItem)
	{
		_associatedItem = associatedItem;
	}

	public virtual void Detach()
	{
		_associatedItem = null;
	}

	public virtual void OnProjectSave()
	{
	}
}
