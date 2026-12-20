using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows.Threading;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Envoys;

public static class ProjectExtensions
{
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "dispatcher", Justification = "TODO")]
	public static void Save(this Project project, Dispatcher dispatcher, SaveComplete saveComplete)
	{
		if (string.IsNullOrEmpty(project.StoragePath))
		{
			throw new InvalidOperationException("Can't save project with no storage path");
		}
		foreach (Envoy item in project.GetDescendantsDepthFirst(null).OfType<Envoy>())
		{
			if (item == null)
			{
				continue;
			}
			foreach (IProjectService activeService in item.ActiveServices)
			{
				activeService?.OnProjectSave();
			}
		}
		byte[] array = project.File.Save();
		Stream stream = project.StorageManager.BeginSave(project, project.StoragePath);
		stream.Write(array, 0, array.Length);
		SourceFile sourceFile = project.File;
		project.StorageManager.EndSave(stream, null, saveComplete, (bool success, Exception error) =>
		{
			if (success)
			{
				sourceFile.TransactionManager.SetLastUserTransactionAsSaveMarker();
				sourceFile.TransactionManager.DefaultDirtyState = false;
			}
		});
	}
}
