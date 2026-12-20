using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;

namespace NationalInstruments.X3.Model;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(GuidedHelpJavascriptEngine))]
public class GuidedHelpJavascriptEngine : IWeakEventListener, IPartImportsSatisfiedNotification
{
	[Import]
	public InternalGuidedHelpAPI ActivityAPI { get; set; }

	[Import]
	public PaletteModel PaletteModel { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public IClient Client { get; set; }

	public DocumentManager DocumentManager => (DocumentManager)Host.GetExportedValue<IDocumentManager>();

	public void OnImportsSatisfied()
	{
		WeakEventManagerBase<IGuidedHelpJavascript, GuidedHelpJavascriptEventManager>.AddListener(ActivityAPI, this);
	}

	private void RaiseJavascriptFunctionException(string functionName)
	{
		throw new ArgumentException("ActivityJavascriptFunction(): Incorrect Parameter Count for " + functionName);
	}

	public bool ReceiveWeakEvent(Type managerType, object weakSender, EventArgs weakEvent)
	{
		if ((object)managerType == typeof(GuidedHelpJavascriptEventManager))
		{
			IList<string> parameters = ((GuidedHelpJavascriptEventArgs)weakEvent).Parameters;
			if (parameters.Count == 0)
			{
				throw new ArgumentException("No parameters for ActivityJavascriptFunction");
			}
			string text = parameters[0];
			string text2;
			if ((text2 = text) != null && text2 == "ShowPaletteItem")
			{
				if (((IHaveGlassSheet)Application.Current.RootVisual).IsGlassShown)
				{
					MessageDialog.ShowError(MessagesWarningsErrors.ActivityActionPopupOpenError);
				}
				else
				{
					if (parameters.Count != 2)
					{
						RaiseJavascriptFunctionException(text);
					}
					PaletteModel.OnGoToPaletteEvent(parameters[1]);
				}
			}
		}
		return true;
	}
}
