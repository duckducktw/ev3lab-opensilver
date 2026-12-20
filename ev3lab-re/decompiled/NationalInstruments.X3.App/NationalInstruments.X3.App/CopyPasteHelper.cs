using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.LauncherShared;

namespace NationalInstruments.X3.App;

[Export(typeof(ICopyPasteHelper))]
public class CopyPasteHelper : ICopyPasteHelper
{
	[Import]
	public IClient Client { get; set; }

	public void GetClipboardContents(ClipboardCallback callback)
	{
		Client.IssueRequest(new GetClipboardRequest(), (object sender, RequestCompletedEventArgs e) =>
		{
			if (e.Error == null && !e.Cancelled)
			{
				GetClipboardResponse getClipboardResponse = e.Response as GetClipboardResponse;
				callback(getClipboardResponse.ClipboardDataType, getClipboardResponse.ClipboardContents);
			}
		});
	}
}
