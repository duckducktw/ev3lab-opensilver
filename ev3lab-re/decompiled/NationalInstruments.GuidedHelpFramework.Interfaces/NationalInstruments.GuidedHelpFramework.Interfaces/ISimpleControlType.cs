namespace NationalInstruments.GuidedHelpFramework.Interfaces;

public interface ISimpleControlType
{
	string Name { get; set; }

	string ContextHelpKey { get; set; }

	string SelectorImagePath { get; set; }

	ISimpleControl CreateControl();
}
