using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;

namespace NationalInstruments.Web.StorageServices.Project;

public interface IReadOnlyProjectProvider
{
	StorageType StorageType { get; }

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	string ProjectID { get; }

	event EventHandler<ReadMetadataCompletedEventArgs> ReadMetadataCompleted;

	event EventHandler<ExportToZipCompletedEventArgs> ExportToZipCompleted;

	event EventHandler<CopyToCompletedEventArgs> CopyToCompleted;

	event EventHandler<GetItemsCompletedEventArgs> GetItemsCompleted;

	event EventHandler<ReadItemCompletedEventArgs> ReadItemCompleted;

	void ReadMetadataAsync();

	void ReadMetadataAsync(object userState);

	void ReadMetadataAsync(Action<ReadMetadataCompletedEventArgs> callback);

	void ReadMetadataAsync(object userState, Action<ReadMetadataCompletedEventArgs> callback);

	void ExportToZipAsync();

	void ExportToZipAsync(object userState);

	void ExportToZipAsync(Action<ExportToZipCompletedEventArgs> callback);

	void ExportToZipAsync(object userState, Action<ExportToZipCompletedEventArgs> callback);

	void CopyToAsync(IProjectProvider provider);

	void CopyToAsync(IProjectProvider provider, object userState);

	void CopyToAsync(IProjectProvider provider, Action<CopyToCompletedEventArgs> callback);

	void CopyToAsync(IProjectProvider provider, object userState, Action<CopyToCompletedEventArgs> callback);

	void GetItemsAsync();

	void GetItemsAsync(object userState);

	void GetItemsAsync(Action<GetItemsCompletedEventArgs> callback);

	void GetItemsAsync(object userState, Action<GetItemsCompletedEventArgs> callback);

	void GetItemsAsync(object userState, Action<GetItemsCompletedEventArgs> completedAction, SynchronizationContext context);

	void ReadItemAsync(string id);

	void ReadItemAsync(string id, object userState);

	void ReadItemAsync(string id, Action<ReadItemCompletedEventArgs> callback);

	void ReadItemAsync(string id, object userState, Action<ReadItemCompletedEventArgs> callback);

	void ReadItemAsync(string id, object userState, Action<ReadItemCompletedEventArgs> callback, SynchronizationContext context);
}
