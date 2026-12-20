using System;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Model;

namespace NationalInstruments.X3.X3VI.Design;

[Export(typeof(IX3VIDependencyCreator))]
public class X3VIDependencyCreator : IX3VIDependencyCreator
{
	[Import]
	public X3DocumentSettings X3DocumentSettings { get; set; }

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public CurrentProjectSupport CurrentProjectSupport { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	public string CreateNewX3VI(Element forWho, string prefix, bool persistent)
	{
		if (forWho == null)
		{
			throw new ArgumentNullException("forWho");
		}
		ITransactionManager transactionManager;
		Envoy envoy;
		if (forWho is Project)
		{
			transactionManager = forWho.TransactionManager;
			envoy = null;
		}
		else
		{
			if (forWho.File == null || forWho.File.Envoy == null)
			{
				throw new ArgumentException("forWho is not a Project but forWho.File == null or forWho.File.Envoy == null");
			}
			envoy = forWho.File.Envoy;
			transactionManager = envoy.TransactionManager;
		}
		using IActiveTransaction transaction = ((transactionManager != null && transactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? transactionManager.BeginTransaction("Create New X3VI Dependency", (!persistent) ? TransactionPurpose.NonUser : TransactionPurpose.User) : null);
		string fileName = ((prefix == null) ? "__Dependency_" : prefix);
		X3VIDocument x3VIDocument = (X3VIDocument)NewDocumentHelper.CreateAndName(DocumentManager, "X3VIDocument", ref fileName, envoy, Host, persistent);
		X3DocumentSettings.ChangeX3DocumentSettings(x3VIDocument.Envoy, (X3DocumentSettings t) =>
		{
			t.IsHiddenDependency = true;
		});
		if (persistent)
		{
			using IActiveTransaction transaction2 = ((forWho.TransactionManager != null && forWho.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? forWho.TransactionManager.BeginTransaction("Add dependency", TransactionPurpose.User) : null);
			VIDependency vIDependency = new VIDependency();
			vIDependency.Name = new QualifiedName(fileName);
			forWho.Children.Add(vIDependency);
			transaction2.CheckNullCommit();
		}
		transaction.CheckNullCommit();
		return fileName;
	}

	public void DestroyX3VI(Element forWho, string fileName)
	{
		Element element = forWho.Children.Where((Element t) => t is VIDependency && ((VIDependency)t).Name.ToString().Equals(fileName, StringComparison.Ordinal)).SingleOrDefault();
		if (element != null)
		{
			using (IActiveTransaction transaction = ((forWho.TransactionManager != null && forWho.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? forWho.TransactionManager.BeginTransaction("Remove dependency", TransactionPurpose.User) : null))
			{
				forWho.Children.Remove(element);
				transaction.CheckNullCommit();
				return;
			}
		}
		CurrentProjectSupport.DeleteFile(fileName);
	}
}
