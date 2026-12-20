using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Envoys;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(LoaderDefinition))]
[ModelDefinitionType("NationalInstruments.SourceModel.Envoys.AssemblyLoaderDefinition")]
[Export(typeof(Definition))]
[Export(typeof(AssemblyLoaderDefinition))]
public class AssemblyLoaderDefinition : LoaderDefinition
{
	public const string AssemblyModelDefinitionTypeString = "NationalInstruments.SourceModel.Envoys.AssemblyLoaderDefinition";

	private Assembly _assembly;

	public string DesignerResourcesName { get; set; }

	[SuppressMessage("Microsoft.Reliability", "CA2001:AvoidCallingProblematicMethods", MessageId = "System.Reflection.Assembly.LoadFile", Justification = "This probably will not stay this way")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Catch any assembly load failure")]
	public Assembly Assembly
	{
		get
		{
			if ((object)_assembly == null && string.IsNullOrEmpty(Location) && !string.IsNullOrEmpty(Name.ToString()))
			{
				try
				{
					_assembly = Assembly.Load(Name.ToString());
				}
				catch (Exception)
				{
					return null;
				}
			}
			return _assembly;
		}
	}
}
