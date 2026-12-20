using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using NationalInstruments.LabVIEW.DFIR;
using NationalInstruments.LabVIEW.DFIRVIModelTranslation;
using NationalInstruments.LabVIEW.SemanticAnalysis;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.LabVIEW.Compiler;

public sealed class VICompileSpec : ICompileSpec
{
	private NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument _sourceVI;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRF004:InstanceFieldsArePrefixedWithUnderscore", Justification = "TODO")]
	private NationalInstruments.LabVIEW.DFIR.VirtualInstrument _cachedDFIRVI;

	private IAnalyzerTarget _analyzerTarget;

	private Dictionary<string, VICompileSpec> _viAndDependencies;

	private Dictionary<string, VICompileSpec> VIAndDependencies
	{
		get
		{
			if (_viAndDependencies == null)
			{
				_viAndDependencies = new Dictionary<string, VICompileSpec>();
				_viAndDependencies.Add(VIName, this);
				RecursivelyGenerateCompileSpecsForDependencies(this, _viAndDependencies);
			}
			return _viAndDependencies;
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIRVI", Justification = "TODO")]
	public NationalInstruments.LabVIEW.DFIR.VirtualInstrument DFIRVI
	{
		get
		{
			if (_cachedDFIRVI == null)
			{
				_cachedDFIRVI = RegenerateDFIRVI();
			}
			return _cachedDFIRVI;
		}
	}

	public string VIName => _sourceVI.Name.ToString();

	public string VINamespace
	{
		get
		{
			if (_sourceVI.File.Namespaces.Count != 0)
			{
				return _sourceVI.File.Namespaces[0].Name.ToString();
			}
			return _sourceVI.File.Envoy.Project.Name.ToString();
		}
	}

	public static VICompileSpec CreateVICompileSpec(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument sourceVI, IAnalyzerTarget analyzerTarget)
	{
		return new VICompileSpec(sourceVI, analyzerTarget);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<VICompileSpec> GetVICompileSpecsForThisAndDependentVIs()
	{
		return VIAndDependencies.Values.ToList();
	}

	private static void RecursivelyGenerateCompileSpecsForDependencies(VICompileSpec sourceVISpec, Dictionary<string, VICompileSpec> viAndDependencies)
	{
		foreach (string allDependencyName in sourceVISpec.GetAllDependencyNames())
		{
			if (!viAndDependencies.ContainsKey(allDependencyName))
			{
				VICompileSpec dependentVICompileSpec = sourceVISpec.GetDependentVICompileSpec(allDependencyName);
				if (dependentVICompileSpec != null)
				{
					viAndDependencies.Add(allDependencyName, dependentVICompileSpec);
					RecursivelyGenerateCompileSpecsForDependencies(dependentVICompileSpec, viAndDependencies);
				}
			}
		}
	}

	public VICompileSpec(NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument sourceVI, IAnalyzerTarget analyzerTarget)
	{
		sourceVI.VerifyArgumentIsNotNull("sourceVI");
		analyzerTarget.VerifyArgumentIsNotNull("analyzerTarget");
		_sourceVI = sourceVI;
		_analyzerTarget = analyzerTarget;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "DFIR", Justification = "TODO")]
	public NationalInstruments.LabVIEW.DFIR.VirtualInstrument GetCopyOfSourceDFIR()
	{
		return RegenerateDFIRVI();
	}

	public string GetXaml(XamlPlatformOption platform)
	{
		return _sourceVI.FrontPanel.GetXaml(XamlGeneratorOption.CompileTime, platform);
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	public IEnumerable<string> GetAllDependencyNames()
	{
		foreach (IQualifiedDependency dependency in _sourceVI.GetExternalDependencies(QualifiedDependentDepths.All))
		{
			yield return dependency.Name.ToString();
		}
	}

	public ICompileSpec GetCompileSpec(string name)
	{
		name.VerifyArgumentIsNotNull("name");
		if (VIAndDependencies.TryGetValue(name, out var value))
		{
			return value;
		}
		return null;
	}

	private VICompileSpec GetDependentVICompileSpec(string name)
	{
		name.VerifyArgumentIsNotNull("name");
		foreach (IQualifiedDependency externalDependency in _sourceVI.GetExternalDependencies(QualifiedDependentDepths.All))
		{
			IQualifiedObject qualifiedObject = externalDependency.QualifiedObjects.FirstOrDefault();
			if (qualifiedObject != null && qualifiedObject is NationalInstruments.LabVIEW.VI.SourceModel.VirtualInstrument sourceVI && string.CompareOrdinal(externalDependency.Name.ToString(), name) == 0)
			{
				return new VICompileSpec(sourceVI, _analyzerTarget);
			}
		}
		return null;
	}

	private NationalInstruments.LabVIEW.DFIR.VirtualInstrument RegenerateDFIRVI()
	{
		DFIRBuilder dFIRBuilder = new DFIRBuilder();
		_sourceVI.AcceptVisitor(dFIRBuilder);
		NationalInstruments.LabVIEW.DFIR.VirtualInstrument dFIRVI = dFIRBuilder.DFIRVI;
		SemanticAnalyzer semanticAnalyzer = new SemanticAnalyzer(dFIRVI, _analyzerTarget);
		semanticAnalyzer.CheckSemantics();
		if (semanticAnalyzer.AnyErrors())
		{
			throw new SemanticAnalysisException(dFIRVI, dFIRVI, semanticAnalyzer.ListAllNodeUserMessages(includeWarnings: false), "We cannot compile the VI named " + dFIRVI.Name + "; Semantic analysis found errors in it.\nLook at the Messages window for more information.");
		}
		return dFIRVI;
	}
}
