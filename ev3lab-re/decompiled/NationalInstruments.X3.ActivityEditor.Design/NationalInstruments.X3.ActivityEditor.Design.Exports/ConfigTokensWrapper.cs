using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;
using NationalInstruments.X3.Base;

namespace NationalInstruments.X3.ActivityEditor.Design.Exports;

[Export(typeof(IConfigTokens))]
public class ConfigTokensWrapper : IConfigTokens
{
	[Import(typeof(ConfigTokens))]
	public ConfigTokens ConfigTokens { get; set; }

	public string GuidedHelpPrivateKey
	{
		get
		{
			return ConfigTokens.LEGOActivityPrivateKey;
		}
		set
		{
			ConfigTokens.LEGOActivityPrivateKey = value;
		}
	}

	public bool AllowOver30MB => ConfigTokens.AllowOver30MB;
}
