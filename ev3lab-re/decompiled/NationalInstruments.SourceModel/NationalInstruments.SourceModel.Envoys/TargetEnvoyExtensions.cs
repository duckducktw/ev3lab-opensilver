using System;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Envoys;

public static class TargetEnvoyExtensions
{
	public static TargetEnvoy AddNewTarget(this Project project, string modelDefinitionType)
	{
		return project.AddNewTarget(project, modelDefinitionType, string.Empty, null);
	}

	public static TargetEnvoy AddNewTarget(this Project project, string modelDefinitionType, QualifiedName name)
	{
		return project.AddNewTarget(project, modelDefinitionType, string.Empty, name);
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	public static TargetEnvoy AddNewTarget(this TargetEnvoy parent, string modelDefinitionType)
	{
		return parent.Project.AddNewTarget(parent, modelDefinitionType, string.Empty, null);
	}

	[SuppressMessage("Microsoft.Design", "CA1011:ConsiderPassingBaseTypesAsParameters", Justification = "TODO")]
	public static TargetEnvoy AddNewTarget(this TargetEnvoy parent, string modelDefinitionType, QualifiedName name)
	{
		return parent.Project.AddNewTarget(parent, modelDefinitionType, string.Empty, name);
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	public static TargetEnvoy AddNewTarget(this Project project, Element parent, string modelDefinitionType, string editorID, QualifiedName name)
	{
		if (!(parent is Project) && !(parent is TargetEnvoy))
		{
			throw new ArgumentException("Parent must be a TargetEnvoy or a project", "parent");
		}
		TargetEnvoy targetEnvoy = project.Host.CreateInstance<TargetEnvoy>();
		targetEnvoy.DocumentTypeIdentifier = modelDefinitionType;
		parent.Children.Add(targetEnvoy);
		targetEnvoy.InitializeNew(modelDefinitionType, editorID, name);
		return targetEnvoy;
	}
}
