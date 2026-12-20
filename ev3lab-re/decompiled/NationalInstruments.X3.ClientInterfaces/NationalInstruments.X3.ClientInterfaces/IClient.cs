using System;

namespace NationalInstruments.X3.ClientInterfaces;

public interface IClient : IClientBase, IFileSystemClient, IDisposable
{
	event EventHandler<ServerShutdownArgs> OnServerShutdown;

	event EventHandler<GetMainMenuArgs> OnGetMainMenu;

	event EventHandler<OpenFileFromShellArgs> OnOpenFileFromShell;

	event EventHandler<FileDialogFinishedEventArgs> OnFileDialogFinished;

	void StartShutdown();
}
