using System.Collections.ObjectModel;

namespace NationalInstruments.GuidedHelpFramework.Model;

public interface IArgumentChoices
{
	ReadOnlyCollection<ArgumentChoice> ArgumentChoices { get; }
}
