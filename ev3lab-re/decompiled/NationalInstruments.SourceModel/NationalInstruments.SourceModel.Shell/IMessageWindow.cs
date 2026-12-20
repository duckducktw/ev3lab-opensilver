using System.Collections.Generic;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Shell;

public interface IMessageWindow
{
	void HighlightMessage(Message message);

	void HighlightMessages(IList<Message> messages);
}
