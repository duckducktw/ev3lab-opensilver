using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Windows;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Envoys;

public class AssemblyLoaderDefinitionService : ProjectService, ILoaderDefinitionService
{
	private ResourceDictionary DesignerResources { get; set; }

	private bool IsDefinitionLoaded()
	{
		return AssociatedItem.Definition != null;
	}

	[SuppressMessage("Microsoft.Reliability", "CA2001:AvoidCallingProblematicMethods", MessageId = "System.Reflection.Assembly.LoadFile", Justification = "Stupid rule")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Catch any assembly load failure")]
	private void InitializeDesignerSupport()
	{
		AssemblyLoaderDefinition assemblyLoaderDefinition = AssociatedItem.Definition as AssemblyLoaderDefinition;
		Assembly assembly = null;
		if (assemblyLoaderDefinition != null)
		{
			assembly = assemblyLoaderDefinition.Assembly;
		}
		if ((object)assembly != null && !string.IsNullOrEmpty(assemblyLoaderDefinition.DesignerResourcesName))
		{
			try
			{
				DesignerResources = ResourceHelpers.LoadDictionary(assembly, assemblyLoaderDefinition.DesignerResourcesName);
			}
			catch (UriFormatException)
			{
			}
			try
			{
				AssociatedItem.Host.AddToComposition(assembly);
			}
			catch (ChangeRejectedException)
			{
			}
		}
	}

	public ResourceDictionary GetResourceDictionary(string name)
	{
		if (AssociatedItem.Definition is AssemblyLoaderDefinition assemblyLoaderDefinition && assemblyLoaderDefinition.DesignerResourcesName != name)
		{
			assemblyLoaderDefinition.DesignerResourcesName = name;
		}
		if (DesignerResources == null)
		{
			InitializeDesignerSupport();
		}
		return DesignerResources;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "null DefinitionReference is returned to the caller")]
	public DefinitionReference TryLoadComponent(QualifiedName target)
	{
		if (IsDefinitionLoaded())
		{
			AssemblyLoaderDefinition assemblyLoaderDefinition = AssociatedItem.Definition as AssemblyLoaderDefinition;
			bool flag = false;
			if (assemblyLoaderDefinition != null && AssociatedItem.Project != null)
			{
				Assembly assembly = assemblyLoaderDefinition.Assembly;
				if ((object)assembly != null)
				{
					Type type = null;
					string text = QualifiedName.MakeTypeName(target);
					if (text != null)
					{
						type = assembly.GetType(text, throwOnError: false);
					}
					if ((object)type != null)
					{
						IQualifiedObject qobject = (IQualifiedObject)BuiltinDataType.FromType(type);
						assemblyLoaderDefinition.AddQualifiedObject(qobject);
						ConstructorInfo[] constructors = type.GetConstructors(BindingFlags.Instance | BindingFlags.Public);
						foreach (ConstructorInfo constructorInfo in constructors)
						{
							IQualifiedObject qobject2 = (IQualifiedObject)BuiltinConstructorInfo.FromConstructorInfo(constructorInfo);
							assemblyLoaderDefinition.AddQualifiedObject(qobject2);
						}
						flag = true;
					}
					else
					{
						string text2 = QualifiedName.MakeTypeName(target.Branch);
						if (!string.IsNullOrEmpty(text2))
						{
							type = assembly.GetType(text2, throwOnError: false);
						}
						if ((object)type != null)
						{
							try
							{
								MethodInfo method = type.GetMethod(target.Leaf, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
								if ((object)method != null)
								{
									IQualifiedObject qobject3 = (IQualifiedObject)BuiltinMethodInfo.FromMethodInfo(method);
									assemblyLoaderDefinition.AddQualifiedObject(qobject3);
									flag = true;
								}
							}
							catch (Exception)
							{
							}
						}
					}
				}
			}
			if (!flag)
			{
				return null;
			}
			return AssociatedItem as DefinitionReference;
		}
		return null;
	}
}
