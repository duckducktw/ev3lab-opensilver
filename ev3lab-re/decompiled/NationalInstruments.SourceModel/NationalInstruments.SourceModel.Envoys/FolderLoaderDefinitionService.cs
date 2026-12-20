using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Threading;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;

namespace NationalInstruments.SourceModel.Envoys;

public class FolderLoaderDefinitionService : ProjectService, ILoaderDefinitionService
{
	private HashSet<string> _outstandingStreams = new HashSet<string>();

	private bool IsDefinitionLoaded()
	{
		if (AssociatedItem != null)
		{
			return AssociatedItem.Definition != null;
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	protected virtual IStorageManager GetStorageManager()
	{
		if (AssociatedItem != null && AssociatedItem.Project != null)
		{
			return AssociatedItem.Project.StorageManager;
		}
		return null;
	}

	public ResourceDictionary GetResourceDictionary(string name)
	{
		return null;
	}

	public virtual void OpenReadStream(string tryPath, Dispatcher dispatcher, OpenStreamComplete callback)
	{
		IStorageManager storageManager = GetStorageManager();
		if (storageManager == null)
		{
			return;
		}
		IStorageManager storageManager2 = ((AssociatedItem.Project != null) ? AssociatedItem.Project.StorageManager : null);
		Project projectToNotifyLoadNoLongerPending = null;
		if (storageManager != storageManager2)
		{
			AssociatedItem.Project.NotifyNonStorageManagerLoadPending();
			projectToNotifyLoadNoLongerPending = AssociatedItem.Project;
		}
		storageManager.OpenReadStream(tryPath, dispatcher, (Stream s, Exception e) =>
		{
			callback(s, e);
			if (projectToNotifyLoadNoLongerPending != null)
			{
				projectToNotifyLoadNoLongerPending.NotifyNonStorageManagerLoadDone();
			}
		});
	}

	protected virtual string GetPathForTarget(QualifiedName target)
	{
		if (AssociatedItem.Definition is LoaderDefinition loaderDefinition)
		{
			try
			{
				return Path.Combine(loaderDefinition.Location, target.ToString());
			}
			catch (ArgumentException)
			{
				return null;
			}
		}
		return null;
	}

	private bool ChildItemWithPathExists(string path)
	{
		if (AssociatedItem != null && AssociatedItem.Project != null && !AssociatedItem.Project.IsClosed && AssociatedItem.TransactionManager != null)
		{
			IEnumerable<SourceFileReference> source = from t in AssociatedItem.Children.OfType<SourceFileReference>()
				where t.FullStoragePath == path
				select t;
			return source.Any();
		}
		return false;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "null DefinitionReference is returned to the caller")]
	public DefinitionReference TryLoadComponent(QualifiedName target)
	{
		if (IsDefinitionLoaded() && AssociatedItem.Definition is LoaderDefinition)
		{
			string tryPath = GetPathForTarget(target);
			if (tryPath != null && !_outstandingStreams.Contains(tryPath) && !ChildItemWithPathExists(tryPath))
			{
				_outstandingStreams.Add(tryPath);
				OpenReadStream(tryPath, AssociatedItem.Project.Host.Dispatcher, (Stream s, Exception e) =>
				{
					_outstandingStreams.Remove(tryPath);
					if (s != null && e == null && AssociatedItem != null && AssociatedItem.Project != null && !AssociatedItem.Project.IsClosed && AssociatedItem.TransactionManager != null && !ChildItemWithPathExists(tryPath))
					{
						using (IActiveTransaction activeTransaction = AssociatedItem.TransactionManager.BeginTransaction("Add project document", TransactionPurpose.UserNonDirtying))
						{
							SourceFileReference sourceFileReference = AssociatedItem.AddSourceFileReference(s, tryPath, persistent: false);
							if (sourceFileReference != null)
							{
								activeTransaction.Commit();
							}
						}
					}
				});
			}
		}
		return null;
	}
}
