using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Envoys;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(EmbeddedProjectReference))]
public class EmbeddedProjectReference : DefinitionReference
{
	public override SourceFile ReferencedFile => Project.File;

	internal override void AddEnvoyKeywords()
	{
		base.AddEnvoyKeywords();
		AddBindingKeywords("EmbeddedReference", immediate: false);
	}

	internal override void InitializationComplete()
	{
		base.InitializationComplete();
		((Namespace)Definition.Parent).Name = Name;
		Definition.Name = Name;
	}

	public override bool Validate(ValidationContext context)
	{
		if (context.State == ValidationState.PostParse)
		{
			Namespace obj = File.Namespaces.Where((Namespace n) => n.Name == Name).First();
			UpdateDefinition(obj.Definitions[0]);
		}
		return base.Validate(context);
	}

	public override void RemoveFromProject()
	{
		if (Project == null)
		{
			return;
		}
		if (ReferencedFile != null)
		{
			Namespace obj = ReferencedFile.Namespaces.Where((Namespace c) => c.Name == Name).FirstOrDefault();
			if (obj != null)
			{
				using IActiveTransaction transaction = ((ReferencedFile.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? ReferencedFile.TransactionManager.BeginTransaction("Remove Project Item", TransactionPurpose.User) : null);
				ReferencedFile.Children.Remove(obj);
				transaction.CheckNullCommit();
			}
		}
		base.RemoveFromProject();
	}
}
