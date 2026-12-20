using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace NationalInstruments.SourceModel.Modeling;

public class ValidationContext
{
	public Element Target { get; private set; }

	public ValidationState State { get; private set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<Message> Messages { get; private set; }

	public bool IsValid => !Messages.Where((Message m) => m.Severity == MessageSeverity.Error).Any();

	public ValidationContext(Element target, ValidationState state)
	{
		Target = target;
		State = state;
		Messages = new List<Message>();
	}

	public void Assert(bool condition)
	{
		Assert(condition, string.Empty);
	}

	public void Assert(bool condition, string text)
	{
		if (!condition)
		{
			Messages.Add(new Message(Target, MessageSeverity.Error, "Validation", 0, text));
		}
	}

	public void Fail(string messageText)
	{
		Messages.Add(new Message(Target, MessageSeverity.Error, "Validation", 0, messageText));
	}

	public void Warn(string warningMessage)
	{
		Messages.Add(new Message(Target, MessageSeverity.Warning, "Validation", 0, warningMessage));
	}
}
