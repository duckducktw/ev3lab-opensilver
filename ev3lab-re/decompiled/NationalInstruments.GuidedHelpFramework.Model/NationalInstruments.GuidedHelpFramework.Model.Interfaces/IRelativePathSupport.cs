namespace NationalInstruments.GuidedHelpFramework.Model.Interfaces;

public interface IRelativePathSupport
{
	string AbsolutizeMediaDictionaryPath(string path);

	string Agnosticize(string path);
}
