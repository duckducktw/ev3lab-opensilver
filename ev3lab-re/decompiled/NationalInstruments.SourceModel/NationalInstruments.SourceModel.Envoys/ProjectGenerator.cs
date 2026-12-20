using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Persistence;

namespace NationalInstruments.SourceModel.Envoys;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal sealed class ProjectGenerator : XmlModelGenerator, IModelGenerator
{
	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	public override void Generate(Element model, PropertyContext propertyContext)
	{
		if (model is Project)
		{
			GenerateProject(model as Project);
		}
		else if (model is SourceFileReference)
		{
			GenerateSourceFileReference(model as SourceFileReference);
		}
		else if (model is TargetEnvoy)
		{
			GenerateTarget(model as TargetEnvoy);
		}
		else if (model is AssemblyReference)
		{
			GenerateAssemblyReference(model as AssemblyReference);
		}
		else if (model is ProjectSettings)
		{
			GenerateProjectSettings(model as ProjectSettings);
		}
		else if (model is EmbeddedProjectReference)
		{
			GenerateProjectReference(model as EmbeddedProjectReference);
		}
		else
		{
			GenerateModelElement(model);
		}
		XmlWriter.Flush();
	}

	private void GenerateProject(Project project)
	{
		XmlWriter.WriteStartElement("Project", "http://www.ni.com/Project.xsd");
		GenerateChildren(project.Children);
		XmlWriter.WriteEndElement();
	}

	private void GenerateEnvoyAttributes(Envoy item)
	{
		if (!string.IsNullOrEmpty(item.DocumentTypeIdentifier))
		{
			XmlWriter.WriteAttributeString("DocumentTypeIdentifier", item.DocumentTypeIdentifier);
		}
		if (item.Name != null)
		{
			string value = item.Name.ToEncodedString();
			if (!string.IsNullOrEmpty(value))
			{
				XmlWriter.WriteAttributeString("Name", value);
			}
		}
		if (item.BindingKeywords.Any())
		{
			string value2 = string.Join(",", item.BindingKeywords);
			XmlWriter.WriteAttributeString("Bindings", value2);
		}
	}

	private void GenerateDefintionAttributes(DefinitionReference item)
	{
		if (!string.IsNullOrEmpty(item.OverridingModelDefinitionType))
		{
			XmlWriter.WriteAttributeString("OverridingDocumentTypeIdentifier", item.OverridingModelDefinitionType);
		}
		GenerateEnvoyAttributes(item);
	}

	private void GenerateSourceFileReference(SourceFileReference item)
	{
		if (item.Persistent && !string.IsNullOrEmpty(item.StoragePath))
		{
			item.UpdateRelativeStoragePath(force: false);
			XmlWriter.WriteStartElement("SourceFileReference");
			XmlWriter.WriteAttributeString("StoragePath", item.FullStoragePath);
			XmlWriter.WriteAttributeString("RelativeStoragePath", item.RelativeStoragePath);
			GenerateDefintionAttributes(item);
			GenerateChildren(item.Children);
			XmlWriter.WriteEndElement();
		}
	}

	private void GenerateTarget(TargetEnvoy item)
	{
		XmlWriter.WriteStartElement("Target");
		GenerateDefintionAttributes(item);
		GenerateChildren(item.Children);
		XmlWriter.WriteEndElement();
	}

	private void GenerateProjectReference(EmbeddedProjectReference item)
	{
		XmlWriter.WriteStartElement("DefinitionReference");
		GenerateDefintionAttributes(item);
		GenerateChildren(item.Children);
		XmlWriter.WriteEndElement();
	}

	private void GenerateAssemblyReference(AssemblyReference item)
	{
		XmlWriter.WriteStartElement("ProjectReference");
		XmlWriter.WriteAttributeString("ReferenceName", item.AssemblyName);
		XmlWriter.WriteAttributeString("ReferencePath", item.AssemblyPath);
		XmlWriter.WriteEndElement();
	}

	private void GenerateProjectSettings(ProjectSettings item)
	{
		XmlWriter.WriteStartElement("ProjectSettings");
		GenerateChildren(item.Children);
		XmlWriter.WriteEndElement();
	}

	private void GenerateChildren(IParentChildCollection<Element> children)
	{
		foreach (Element child in children)
		{
			Generate(child, PropertyContext.EmptyContext);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily", Justification = "TODO")]
	private void GenerateModelElement(Element element)
	{
		if (element is IModel)
		{
			IModelGenerator modelGenerator = (element as IModel).CreateGenerator();
			modelGenerator.Initialize(XmlWriter, null);
			modelGenerator.Generate(element, PropertyContext.EmptyContext);
			return;
		}
		throw new InvalidOperationException("Model element does not implement generate");
	}
}
