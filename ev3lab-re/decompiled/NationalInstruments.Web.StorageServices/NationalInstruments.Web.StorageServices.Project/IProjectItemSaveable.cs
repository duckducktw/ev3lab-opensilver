using System;
using System.Diagnostics.CodeAnalysis;
using System.IO;

namespace NationalInstruments.Web.StorageServices.Project;

[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Saveable", Justification = "TODO")]
public interface IProjectItemSaveable : IDisposable
{
	string ItemId { get; }

	Stream Stream { get; }

	event EventHandler<SaveItemCompletedEventArgs> SaveCompleted;

	void SaveAsync();

	void SaveAsync(Action<SaveItemCompletedEventArgs> callback);
}
