using System;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Envoys;

[PartCreationPolicy(CreationPolicy.NonShared)]
[Export(typeof(AssemblyReference))]
public sealed class AssemblyReference : Envoy
{
	private const string DesignerResourcesName = "Resources/LabviewDesignerResources.xaml";

	private bool _addedToRootScope;

	private string _assemblyPath;

	private string _assemblyName;

	private Assembly _assembly;

	private ResourceDictionary _designerResources;

	public override Definition Definition
	{
		get
		{
			throw new InvalidOperationException();
		}
	}

	public string AssemblyName => _assemblyName;

	public string AssemblyPath => _assemblyPath;

	[SuppressMessage("Microsoft.Reliability", "CA2001:AvoidCallingProblematicMethods", MessageId = "System.Reflection.Assembly.LoadFile", Justification = "This probably will not stay this way")]
	public Assembly Assembly
	{
		get
		{
			if ((object)_assembly == null)
			{
				if (string.IsNullOrEmpty(_assemblyPath) && !string.IsNullOrEmpty(_assemblyName))
				{
					_assembly = Assembly.Load(_assemblyName);
				}
				if ((object)_assembly != null)
				{
					AddToRootScope();
					InitializeDesignerSupport();
				}
			}
			return _assembly;
		}
	}

	public ImageSource Icon => (ImageSource)(object)ResourceHelpers.LoadBitmapImage(this, "Shell/Images/placeholder_16x16.png");

	public ResourceDictionary DesignerResources => _designerResources;

	private void AddToRootScope()
	{
		if (!_addedToRootScope && RootScope != null && (object)_assembly != null)
		{
			_addedToRootScope = true;
			RootScope.RegisterAssemblyQualifiedObjects(_assembly);
		}
	}

	protected internal override void OnRootScopeChanged(RootScope oldRootScope)
	{
		base.OnRootScopeChanged(oldRootScope);
		AddToRootScope();
	}

	protected override void OnFirstAttach(ContentState oldState)
	{
		base.OnFirstAttach(oldState);
		_ = Assembly;
		AddToRootScope();
	}

	public bool Matches(string assemblyName, string assemblyPath)
	{
		if (string.IsNullOrEmpty(_assemblyName) && !string.IsNullOrEmpty(assemblyName))
		{
			return false;
		}
		if (string.IsNullOrEmpty(_assemblyPath) && !string.IsNullOrEmpty(assemblyPath))
		{
			return false;
		}
		if (!string.IsNullOrEmpty(_assemblyPath) && _assemblyPath != assemblyPath)
		{
			return false;
		}
		if (!string.IsNullOrEmpty(_assemblyName) && _assemblyName != assemblyName)
		{
			return false;
		}
		return true;
	}

	public void Initialize(string assemblyName, string assemblyPath)
	{
		_assemblyName = assemblyName;
		_assemblyPath = assemblyPath;
		Assembly assembly = Assembly;
		if (_assemblyName == null)
		{
			_assemblyName = assembly.FullName;
		}
		Name = new QualifiedName(new AssemblyName(assembly.FullName).Name);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Catch any assembly load failure")]
	[SuppressMessage("Microsoft.Reliability", "CA2001:AvoidCallingProblematicMethods", MessageId = "System.Reflection.Assembly.LoadFile", Justification = "Stupid rule")]
	private void InitializeDesignerSupport()
	{
		try
		{
			_designerResources = ResourceHelpers.LoadDictionary(Assembly, "Resources/LabviewDesignerResources.xaml");
		}
		catch (UriFormatException)
		{
		}
		try
		{
			Host.AddToComposition(Assembly);
		}
		catch (ChangeRejectedException)
		{
		}
	}
}
