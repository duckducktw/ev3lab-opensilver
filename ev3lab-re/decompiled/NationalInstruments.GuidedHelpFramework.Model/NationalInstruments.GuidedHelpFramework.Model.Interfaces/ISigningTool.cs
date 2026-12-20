using System.Collections.ObjectModel;

namespace NationalInstruments.GuidedHelpFramework.Model.Interfaces;

public interface ISigningTool
{
	ReadOnlyCollection<string> AssetPaths { get; }
}
