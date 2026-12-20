using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.ResourceManager;

namespace NationalInstruments.SourceModel.Modeling;

public class Documentation
{
	protected string InternalName { get; set; }

	protected string InternalDescription { get; set; }

	protected Element Owner { get; set; }

	public virtual string Name => InternalName;

	public virtual string Description => InternalDescription;

	public virtual string InstanceName
	{
		get
		{
			if (Owner is IQualifiedObject qualifiedObject && !string.IsNullOrEmpty(QualifiedName.ToStringOrDefault(qualifiedObject.Name)))
			{
				return qualifiedObject.Name.ToString();
			}
			return Name;
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public Documentation(Element owner)
	{
		InternalName = string.Empty;
		InternalDescription = string.Empty;
		Owner = owner;
		Initialize(owner);
	}

	protected virtual void Initialize(Element owner)
	{
		string fullName = owner.GetType().FullName;
		string text = fullName.Remove(0, fullName.LastIndexOf('.') + 1);
		if (owner.File != null)
		{
			InternalName = owner.File.Host.CompositionContainer.GetExportedValue<IResourceManager>().LoadString(owner.GetType(), text + "_Name");
			InternalDescription = owner.File.Host.CompositionContainer.GetExportedValue<IResourceManager>().LoadString(owner.GetType(), text + "_Description");
		}
		if (string.IsNullOrEmpty(InternalName))
		{
			InternalName = text.Remove(0, text.LastIndexOf('.') + 1);
		}
	}
}
