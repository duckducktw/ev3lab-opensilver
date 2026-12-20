using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.X3.Base;

[Export]
public class EditorHelpers
{
	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[Import]
	public IUserInterface UserInterface { get; set; }

	public void OpenDocumentInEditor(string programName)
	{
		IEnumerable<SourceFileReference> source = from projectItem in DocumentManager.ActiveProject.GetDescendantsDepthFirst(null).OfType<SourceFileReference>()
			where projectItem.Name.ToString() == programName
			select projectItem;
		SourceFileReference found = source.FirstOrDefault();
		if (found == null)
		{
			return;
		}
		found.BeginGetSourceFile(null, (SourceFile s, Exception exception) =>
		{
			if (exception == null && found.ReferencedFileLoaded)
			{
				Document document = DocumentManager.BindDocument(found);
				if (document != null)
				{
					UserInterface.ActiveRootVisual.Dispatcher.BeginInvoke((Action)(() =>
					{
						DocumentManager.EditDocument(document, activateExisting: true);
					}));
				}
			}
		});
	}

	public static void PerformActionWhenNoLoadsPending(Project project, Action noLoadsPendingAction, Action projectClosedAction)
	{
		if (project.IsClosed)
		{
			if (projectClosedAction != null)
			{
				projectClosedAction();
			}
		}
		else if (project.LoadsPending)
		{
			PropertyChangedEventHandler propertyChangedCallback = null;
			propertyChangedCallback = (object sender2, PropertyChangedEventArgs e2) =>
			{
				project.PropertyChanged -= propertyChangedCallback;
				if (e2.PropertyName == "LoadsPending")
				{
					((DependencyObject)Application.Current.RootVisual).Dispatcher.BeginInvoke((Action)(() =>
					{
						PerformActionWhenNoLoadsPending(project, noLoadsPendingAction, projectClosedAction);
					}));
				}
			};
			project.PropertyChanged += propertyChangedCallback;
		}
		else
		{
			noLoadsPendingAction();
		}
	}

	public static void PerformActionWhenNoLoadsPending(Project project, Action action)
	{
		PerformActionWhenNoLoadsPending(project, action, null);
	}
}
