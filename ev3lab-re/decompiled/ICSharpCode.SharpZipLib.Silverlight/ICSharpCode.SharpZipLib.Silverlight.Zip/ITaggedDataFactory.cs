namespace ICSharpCode.SharpZipLib.Silverlight.Zip;

internal interface ITaggedDataFactory
{
	ITaggedData Create(short tag, byte[] data, int offset, int count);
}
