using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows.Threading;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Shell;

public static class DocumentExtensions
{
	public static void Edit(this SourceFileReference reference)
	{
		reference.BeginGetSourceFile(null, EditComplete);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "dispatcher", Justification = "TODO")]
	public static void Delete(this SourceFileReference reference, Dispatcher dispatcher, bool prompt, SaveComplete deleteComplete)
	{
		IDocumentManager exportedValue = reference.Host.GetExportedValue<IDocumentManager>();
		exportedValue.DeleteSourceFileReference(reference, prompt, deleteComplete);
	}

	public static Document GetDocument(this Project project, SourceFile sourceFile)
	{
		IDocumentManager exportedValue = project.Host.GetExportedValue<IDocumentManager>();
		SourceFileReference sourceFileReference = project.FindProjectItem(sourceFile);
		if (sourceFileReference != null)
		{
			return exportedValue.BindDocument(sourceFileReference);
		}
		return null;
	}

	private static void EditComplete(SourceFile sourceFile, Exception e)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (sourceFile == null)
		{
			NIMessageBox.Show((e == null) ? "EditComplete: null sourceFile, null exception" : ("EditComplete EX: " + e.GetType().FullName + ": " + e.Message + "\n" + e.StackTrace + (e.InnerException != null ? ("\nINNER: " + e.InnerException) : "")));
			return;
		}
		try
		{
			IDocumentManager exportedValue = sourceFile.Host.GetExportedValue<IDocumentManager>();
			Document document = exportedValue.BindDocument(sourceFile);
			if (document != null)
			{
				exportedValue.EditDocument(document, activateExisting: true);
			}
		}
		catch (ArgumentException)
		{
			NIMessageBox.Show("The Document cannot be edited");
		}
	}
}
