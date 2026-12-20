namespace ICSharpCode.SharpZipLib.Silverlight.Core;

public interface INameTransform
{
	string TransformFile(string name);

	string TransformDirectory(string name);
}
