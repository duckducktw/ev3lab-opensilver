namespace HashProviders;

public interface IHashProvider
{
	byte[] ComputeHash(byte[] inputData);
}
