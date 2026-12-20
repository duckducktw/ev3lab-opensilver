namespace NationalInstruments.GuidedHelpFramework.Interfaces;

public interface ISimpleControlButtonSelectorsType
{
	string Name { get; }

	string ContextHelpKey { get; }

	string SelectorImagePath { get; }

	double Weight { get; }
}
