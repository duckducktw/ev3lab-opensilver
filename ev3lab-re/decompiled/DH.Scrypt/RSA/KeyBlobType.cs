namespace RSA;

internal enum KeyBlobType : byte
{
	SimpleBlob = 1,
	PublicKeyBlob = 6,
	PrivateKeyBlob = 7,
	PlainTextKeyBlob = 8,
	OpaqueKeyBlob = 9,
	PublicKeyBlobEx = 10,
	SymmetricWrapKeyBlob = 11
}
