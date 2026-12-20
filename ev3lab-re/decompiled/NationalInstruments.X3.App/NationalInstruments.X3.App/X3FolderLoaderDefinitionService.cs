using System;
using System.ComponentModel.Composition;
using System.IO;
using System.Windows;
using System.Windows.Resources;
using System.Windows.Threading;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Storage;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.App;

public class X3FolderLoaderDefinitionService : FolderLoaderDefinitionService
{
	[Import]
	public IVILibService VILibService { get; set; }

	public override void OpenReadStream(string tryPath, Dispatcher dispatcher, OpenStreamComplete callback)
	{
		if (GetStorageManager() != null)
		{
			base.OpenReadStream(tryPath, dispatcher, callback);
			return;
		}
		AssociatedItem.Project.NotifyNonStorageManagerLoadPending();
		OpenStreamComplete callbackWithNotify = (Stream s, Exception e) =>
		{
			callback(s, e);
			if (AssociatedItem != null && AssociatedItem.Project != null)
			{
				AssociatedItem.Project.NotifyNonStorageManagerLoadDone();
			}
		};
		if (dispatcher != null)
		{
			dispatcher.PlatformBeginInvokeBackground(() =>
			{
				InternalOpenReadStream(tryPath, callbackWithNotify);
			});
		}
		else
		{
			InternalOpenReadStream(tryPath, callbackWithNotify);
		}
	}

	protected override string GetPathForTarget(QualifiedName target)
	{
		if (AssociatedItem != null)
		{
			string viLibName = AssociatedItem.Name.ToString();
			return VILibService.GetPath(viLibName, target);
		}
		return null;
	}

	private void InternalOpenReadStream(string tryPath, OpenStreamComplete callback)
	{
		if (AssociatedItem != null && AssociatedItem.Project != null)
		{
			X3Log.DebugLog.Assert(AssociatedItem.Project.LoadsPending, "Warning: Loads should always be pending here");
			string uriString = tryPath.Replace('\\', '/');
			StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri(uriString, UriKind.Relative)).Result;
			if (resourceStream != null)
			{
				callback(resourceStream.Stream, null);
				return;
			}
		}
		callback(null, new FileNotFoundException("File not found:" + tryPath));
	}

	protected override IStorageManager GetStorageManager()
	{
		if (AssociatedItem != null && AssociatedItem.Project != null && AssociatedItem.Project.StorageManager is ZipStorageManager)
		{
			ZipStorageManager zipStorageManager = (ZipStorageManager)AssociatedItem.Project.StorageManager;
			return zipStorageManager.BackingStorageManager;
		}
		return null;
	}
}
