using System;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.Web.StorageServices.Project;

public interface IProjectProvider : IReadOnlyProjectProvider
{
	event EventHandler<SaveMetadataCompletedEventArgs> SaveMetadataCompleted;

	event EventHandler<DeleteCompletedEventArgs> DeleteCompleted;

	event EventHandler<DeleteItemCompletedEventArgs> DeleteItemCompleted;

	event EventHandler<RenameItemCompletedEventArgs> RenameItemCompleted;

	void SaveMetadataAsync(ProjectMetadata metadata);

	void SaveMetadataAsync(ProjectMetadata metadata, object userState);

	void SaveMetadataAsync(ProjectMetadata metadata, Action<SaveMetadataCompletedEventArgs> callback);

	void SaveMetadataAsync(ProjectMetadata metadata, object userState, Action<SaveMetadataCompletedEventArgs> callback);

	void DeleteAsync();

	void DeleteAsync(object userState);

	void DeleteAsync(Action<DeleteCompletedEventArgs> callback);

	void DeleteAsync(object userState, Action<DeleteCompletedEventArgs> callback);

	IProjectItemSaveable BeginSaveItem(string id);

	IProjectItemSaveable BeginSaveItem(string id, object userState);

	void DeleteItemAsync(string id);

	void DeleteItemAsync(string id, object userState);

	void DeleteItemAsync(string id, Action<DeleteItemCompletedEventArgs> callback);

	void DeleteItemAsync(string id, object userState, Action<DeleteItemCompletedEventArgs> callback);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dest", Justification = "TODO")]
	void RenameItemAsync(string srcId, string destId);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dest", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	void RenameItemAsync(string srcId, string destId, object userState);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dest", Justification = "TODO")]
	void RenameItemAsync(string srcId, string destId, Action<RenameItemCompletedEventArgs> callback);

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "src", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "dest", Justification = "TODO")]
	void RenameItemAsync(string srcId, string destId, object userState, Action<RenameItemCompletedEventArgs> callback);

	new bool Equals(object value);
}
