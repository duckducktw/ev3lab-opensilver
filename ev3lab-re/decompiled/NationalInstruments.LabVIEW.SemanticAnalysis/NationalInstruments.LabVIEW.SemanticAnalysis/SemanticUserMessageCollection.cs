using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;

namespace NationalInstruments.LabVIEW.SemanticAnalysis;

[SuppressMessage("Microsoft.Naming", "CA1711:IdentifiersShouldNotHaveIncorrectSuffix", Justification = "This does indeed wrap a collection.")]
public class SemanticUserMessageCollection
{
	private List<SemanticUserMessage> _messages;

	private static ReadOnlyCollection<SemanticUserMessage> _nullMessageList = new List<SemanticUserMessage>().AsReadOnly();

	public bool AnyErrorInThisNodeOrItsChildren { get; internal set; }

	public bool AnyWarningInThisNodeOrItsChildren { get; internal set; }

	public ReadOnlyCollection<SemanticUserMessage> Messages
	{
		get
		{
			if (_messages != null)
			{
				return _messages.AsReadOnly();
			}
			return _nullMessageList;
		}
	}

	public void AddMessage(SemanticUserMessage newSemanticUserMessage)
	{
		if (_messages == null)
		{
			_messages = new List<SemanticUserMessage>();
		}
		if (!_messages.Contains(newSemanticUserMessage))
		{
			_messages.Add(newSemanticUserMessage);
		}
	}

	public bool AreAnyMessagesSet()
	{
		if (_messages == null)
		{
			return false;
		}
		return _messages.Count > 0;
	}

	public bool AreAnyMessagesSet(SemanticUserMessageSeverity severity)
	{
		if (_messages == null)
		{
			return false;
		}
		return _messages.Any((SemanticUserMessage error) => error.Severity == severity);
	}

	public bool AreAnyMessagesSet(SemanticUserMessageCategory category)
	{
		if (_messages == null)
		{
			return false;
		}
		return _messages.Any((SemanticUserMessage error) => error.Category == category);
	}

	public bool IsThisMessageSet(SemanticUserMessage messageToTest)
	{
		if (_messages == null)
		{
			return false;
		}
		return _messages.Contains(messageToTest);
	}

	internal void ClearAllMessages()
	{
		if (_messages != null)
		{
			_messages.Clear();
		}
	}

	internal void ClearMessages(SemanticUserMessageCategory category)
	{
		if (_messages != null)
		{
			_messages.DeleteWhere((SemanticUserMessage error) => error.Category == category);
		}
	}

	public override string ToString()
	{
		if (_messages == null || _messages.Count < 1)
		{
			return "No errors or warnings";
		}
		int count = _messages.Count;
		StringBuilder stringBuilder = new StringBuilder();
		int num = 0;
		foreach (SemanticUserMessage message in _messages)
		{
			stringBuilder.Append(message.ToString());
			num++;
			if (num < count)
			{
				stringBuilder.Append(", ");
			}
		}
		return stringBuilder.ToString();
	}
}
