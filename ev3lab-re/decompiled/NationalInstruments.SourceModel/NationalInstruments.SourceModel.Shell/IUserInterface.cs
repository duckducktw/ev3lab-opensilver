using System;
using System.Collections.Generic;
using System.Windows;

namespace NationalInstruments.SourceModel.Shell;

public interface IUserInterface
{
	DocumentEditControl ActiveDocumentEditor { get; }

	Document ActiveDocument { get; }

	DependencyObject ActiveRootVisual { get; }

	IEnumerable<IDesignerItem> ActiveSelection { get; }

	string RootDirectory { get; }

	event EventHandler<SelectedChangedArgs> SelectedChanged;

	event EventHandler<ActiveDocumentChangedArgs> ActiveDocumentChanged;

	event EventHandler<ActiveEditorChangedArgs> ActiveEditorChanged;

	void AddApplicationResources(IProvidePresentationResources resourceProvider);

	void RemoveApplicationResources(IProvidePresentationResources resourceProvider);

	void AddApplicationResources(ResourceDictionary resources);

	void RemoveApplicationResources(ResourceDictionary resources);
}
