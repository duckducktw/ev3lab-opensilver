using System;
using System.Collections.Generic;
using System.Linq;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.Base;

public class VIDependency : Content, IQualifiedDependency, IQualifiedDependent
{
	public List<VirtualInstrument> _resolved = new List<VirtualInstrument>();

	private static readonly Version VersionVIDependencyEnvoysFixed = new Version(1, 0, 2, 10);

	public VirtualInstrument VirtualInstrument
	{
		get
		{
			IQualifiedObject qualifiedObject = QualifiedObjects.FirstOrDefault();
			if (qualifiedObject != null)
			{
				return (VirtualInstrument)qualifiedObject;
			}
			return null;
		}
	}

	public IEnumerable<IQualifiedDependency> Dependencies
	{
		get
		{
			yield return this;
		}
	}

	public IQualifiedScope ParentScope => this.GetParentScope();

	public IQualifiedDependent Dependent => this;

	public string DependentPropertyName => "Name";

	public QualifiedName Name { get; set; }

	public IEnumerable<IQualifiedObject> QualifiedObjects => _resolved.OfType<IQualifiedObject>();

	protected override void OnEveryParentChanged(Element oldParent, ParentChangeReason reason)
	{
		base.OnEveryParentChanged(oldParent, reason);
		bool persistent = Parent != null;
		SourceFile sourceFile = ((Parent == null) ? oldParent.File : File);
		if (sourceFile != null && sourceFile.Envoy != null)
		{
			SourceFileReference sourceFileReference = (SourceFileReference)(from t in sourceFile.Envoy.Project.GetDescendantsBreadthFirst(null)
				where t is SourceFileReference && ((SourceFileReference)t).Name == Name
				select t).SingleOrDefault();
			if (sourceFileReference == null)
			{
				X3Log.DebugLog.Assert(condition: false, " Always expected to have sourceFileReference");
				return;
			}
			_ = sourceFileReference.Persistent;
			sourceFileReference.Persistent = persistent;
		}
	}

	public bool CanResolve(IQualifiedObject dependency)
	{
		return dependency is VirtualInstrument;
	}

	public DependencyResolutionResult EvaluateResolve(IQualifiedObject matchingObject)
	{
		_resolved.Add((VirtualInstrument)matchingObject);
		Element parent = ((VirtualInstrument)matchingObject).File.Envoy.Parent;
		if (File.Envoy != parent)
		{
			X3Log.DebugLog.WriteLine("Fixing envoy for VIDependency in: " + File.Envoy.Name.ToString());
			using IActiveTransaction transaction = ((File.Envoy.Project.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? File.Envoy.Project.TransactionManager.BeginTransaction("fixup VIDependency envoy", TransactionPurpose.NonUser) : null);
			File.Envoy.Children.Add(((VirtualInstrument)matchingObject).File.Envoy);
			transaction.CheckNullCommit();
		}
		return DependencyResolutionResult.ObjectResolvesDependency;
	}

	public void EvaluateUnresolve(IQualifiedObject resolvedObject, DependencyUnresolveReason reason)
	{
		_resolved.Remove((VirtualInstrument)resolvedObject);
	}

	public DependencyResolutionResult EvaluateNameChange(IQualifiedObject resolvedObject)
	{
		throw new NotImplementedException();
	}

	public void EnsureStateFromQualifiedObjects()
	{
	}
}
