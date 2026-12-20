using System.ComponentModel.Composition;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.ActivityEditor.Design.Exports;

[Export(typeof(IPseudoPaths))]
public class PseudopathsWrapper : IPseudoPaths
{
	public string WebServerDirectory => Pseudopaths.WebServerDirectory;
}
