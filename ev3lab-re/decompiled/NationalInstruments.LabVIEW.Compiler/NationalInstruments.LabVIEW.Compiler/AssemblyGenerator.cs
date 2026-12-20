using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Reflection.Emit;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.ExecutionFramework;
using NationalInstruments.LabVIEW.ILBackEndCompiler;
using NationalInstruments.LabVIEW.ILBackEndCompiler.Model;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.Compiler;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal class AssemblyGenerator : IDisposable
{
	private Namespace NamespaceModel { get; set; }

	public AssemblyBuilder AssemblyBuilder { get; protected set; }

	public ModuleBuilder ModuleBuilder { get; protected set; }

	public bool Disposed { get; private set; }

	public CLRBackEnd CLRBackEnd { get; private set; }

	protected AssemblyGenerator(AssemblyName assemblyName, IXamlGenerator xamlGenerator)
	{
		NamespaceModel = new Namespace(null, assemblyName.Name, xamlGenerator);
	}

	~AssemblyGenerator()
	{
		Dispose(disposing: false);
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing && CLRBackEnd != null)
		{
			CLRBackEnd.Dispose();
		}
		Disposed = true;
	}

	protected void ThrowIfDisposed()
	{
		if (Disposed)
		{
			throw new ObjectDisposedException(ToString());
		}
	}

	internal void Compile(IList<NationalInstruments.LabVIEW.DFIR.VirtualInstrument> dfirVIs, IList<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> vis)
	{
		Compile(dfirVIs, vis, crossCompile: false);
	}

	internal void Compile(IList<NationalInstruments.LabVIEW.DFIR.VirtualInstrument> dfirVIs, IList<NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument> vis, bool crossCompile)
	{
		List<string> list = new List<string>(vis.Count);
		foreach (NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument vi in vis)
		{
			if (vi.FrontPanel != null)
			{
				XamlPlatformOption platform = XamlPlatformOption.Current;
				if (crossCompile)
				{
					platform = XamlPlatformOption.Silverlight;
				}
				list.Add(vi.FrontPanel.GetXaml(XamlGeneratorOption.CompileTime, platform));
			}
			else
			{
				list.Add(string.Empty);
			}
		}
		Compile(dfirVIs, list);
	}

	internal void Compile(IList<NationalInstruments.LabVIEW.DFIR.VirtualInstrument> dfirVIs, IList<string> panelXamls)
	{
		List<CompiledMethodInfo> list = new List<CompiledMethodInfo>(4);
		List<NationalInstruments.LabVIEW.ILBackEndCompiler.Model.VirtualInstrument> list2 = new List<NationalInstruments.LabVIEW.ILBackEndCompiler.Model.VirtualInstrument>(dfirVIs.Count);
		if (CLRBackEnd == null)
		{
			CLRBackEnd = new CLRBackEnd(AssemblyBuilder, ModuleBuilder);
		}
		int num = 0;
		foreach (NationalInstruments.LabVIEW.DFIR.VirtualInstrument dfirVI in dfirVIs)
		{
			string name = "MyClass";
			Class obj = (Class)NamespaceModel.FindElementByName(name);
			if (obj == null)
			{
				obj = new Class(NamespaceModel, name, Visibility.Public);
			}
			CLRModelBuilder cLRModelBuilder = new CLRModelBuilder(NamespaceModel, obj, panelXamls[num]);
			cLRModelBuilder.BuildModel(dfirVI);
			list.AddRange(cLRModelBuilder.MethodsNeedingCompile);
			list2.Add(cLRModelBuilder.CurrentVI);
			num++;
		}
		CLRBackEnd.CompileTypes(NamespaceModel);
		foreach (CompiledMethodInfo item in list)
		{
			if (item.OriginalMethodInfo is NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument virtualInstrument)
			{
				string viName = virtualInstrument.Name.ToString();
				NationalInstruments.LabVIEW.ILBackEndCompiler.Model.VirtualInstrument virtualInstrument2 = ListHelper.Find(list2, (NationalInstruments.LabVIEW.ILBackEndCompiler.Model.VirtualInstrument v) => v.VIName == viName);
				MethodBuilderInfo mainMethod = virtualInstrument2.MainMethod;
				item.UpdateCompiledMethodInfo((MethodBuilder)mainMethod.CompiledMethod);
			}
		}
		SetupStartupViInfo(list2[0]);
		CLRBackEnd.CompileModel(NamespaceModel);
	}

	private void SetupStartupViInfo(NationalInstruments.LabVIEW.ILBackEndCompiler.Model.VirtualInstrument startupVI)
	{
		startupVI.VerifyArgumentIsNotNull("startupVI");
		ConstructorInfo constructor = typeof(StartupVIAttribute).GetConstructor(new Type[2]
		{
			typeof(string),
			typeof(string)
		});
		CustomAttributeBuilder customAttribute = new CustomAttributeBuilder(constructor, new object[2]
		{
			startupVI.Class.FullName,
			startupVI.VIName
		});
		AssemblyBuilder.SetCustomAttribute(customAttribute);
	}
}
