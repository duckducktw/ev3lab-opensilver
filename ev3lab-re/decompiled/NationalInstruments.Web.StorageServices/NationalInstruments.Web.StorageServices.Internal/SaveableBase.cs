using System;
using System.IO;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.StorageServices.Internal;

internal abstract class SaveableBase : IDisposable
{
	public abstract Stream Stream { get; }

	public abstract object UserState { get; }

	public void SaveAsync()
	{
		SaveAsync(null);
	}

	public abstract void SaveAsync(Action<SaveItemCompletedEventArgs> callback);

	public virtual void Dispose()
	{
		GC.SuppressFinalize(this);
		Stream.Dispose();
	}
}
