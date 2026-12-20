using System;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.X3VI.Design;

public static class NewDocumentHelper
{
	public static void CreateAndEdit(IDocumentManager documentManager, string docTypeName, Envoy parent, ICompositionHost host)
	{
		Document document = Create(documentManager, docTypeName, parent, host);
		document?.DocumentManager.EditDocument(document, activateExisting: true);
	}

	public static Document Create(IDocumentManager documentManager, string docTypeName, Envoy parent, ICompositionHost host)
	{
		string fileName = null;
		return CreateAndName(documentManager, docTypeName, ref fileName, parent, host, persistent: true);
	}

	public static Document CreateAndName(IDocumentManager documentManager, string docTypeName, ref string fileName, Envoy parent, ICompositionHost host, bool persistent)
	{
		using IActiveTransaction transaction = ((documentManager.ActiveProject.TransactionManager != null && documentManager.ActiveProject.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? documentManager.ActiveProject.TransactionManager.BeginTransaction("Add To Project", TransactionPurpose.User) : null);
		Document document = documentManager.CreateNewDocument(docTypeName, parent, persistent);
		if (document != null)
		{
			if (document is X3VIDocument x3VIDocument && host != null)
			{
				using IActiveTransaction activeTransaction = x3VIDocument.VirtualInstrument.TransactionManager.BeginTransaction("Add StartBlock to Program", TransactionPurpose.NonUser);
				StartBlock item = ConfigurableMethodCall.Create<StartBlock>(host);
				x3VIDocument.VirtualInstrument.BlockDiagram.Children.Add(item);
				activeTransaction.Commit();
			}
			if (fileName == null)
			{
				fileName = ((SourceFileReference)document.Envoy).Name.Head;
			}
			else
			{
				if (!(docTypeName == "X3VIDocument"))
				{
					throw new ArgumentException("To use this method for renaming you must pass in a docType of DocumentTypeStrings.X3VIDocument or implement this function to add the right extensions otherwise.");
				}
				fileName = ((SourceFileReference)document.Envoy).Project.GetUniqueStorageName(AddProgramExtension(fileName));
			}
			((SourceFileReference)document.Envoy).FullStoragePath = fileName;
			((SourceFileReference)document.Envoy).FullStoragePathChanged(wasPreviouslySaved: true);
		}
		transaction.CheckNullCommit();
		return document;
	}

	private static string AddProgramExtension(string filename)
	{
		string text = ".ev3p";
		if (filename.EndsWith(text, StringComparison.OrdinalIgnoreCase))
		{
			return filename;
		}
		return filename + text;
	}
}
