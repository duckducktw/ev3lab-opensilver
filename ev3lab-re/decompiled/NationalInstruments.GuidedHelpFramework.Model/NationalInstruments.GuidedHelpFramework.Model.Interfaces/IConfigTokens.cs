namespace NationalInstruments.GuidedHelpFramework.Model.Interfaces;

public interface IConfigTokens
{
	string GuidedHelpPrivateKey { get; set; }

	bool AllowOver30MB { get; }
}
