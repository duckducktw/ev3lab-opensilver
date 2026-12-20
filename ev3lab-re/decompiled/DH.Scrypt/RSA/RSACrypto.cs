using System;
using System.ComponentModel;
using System.IO;
using System.Text;
using System.Xml;
using Exceptions;
using RSA.PaddingProviders;
using RSA.SignatureProviders;
using Utils;

namespace RSA;

public sealed class RSACrypto
{
	public delegate void KeysGenerated(object sender);

	private int m_bitLength = 512;

	private bool m_isBusy;

	private BackgroundWorker m_worker1;

	private BackgroundWorker m_worker2;

	private int m_primeProgress;

	private RSAParameters m_RSAParams = new RSAParameters();

	private IPaddingProvider m_PaddingProvider = new OAEP();

	private bool m_KeyLoaded;

	public IPaddingProvider PaddingProvider
	{
		get
		{
			return m_PaddingProvider;
		}
		set
		{
			if (value != null)
			{
				m_PaddingProvider = value;
				return;
			}
			throw new ArgumentException("Supplied value must be a new instance of a padding provider.");
		}
	}

	public int MaxMessageLength
	{
		get
		{
			if (m_isBusy)
			{
				throw new CryptographicException("Operation cannot be performed while a current key generation operation is in progress.");
			}
			if (!m_KeyLoaded)
			{
				throw new CryptographicException("No key has been loaded.  You must import a key or make a call to GenerateKeys() before getting this property.");
			}
			return m_PaddingProvider.GetMaxMessageLength(m_RSAParams);
		}
	}

	public event KeysGenerated OnKeysGenerated;

	public RSACrypto()
	{
	}

	public RSACrypto(int cipherStrength)
	{
		if (cipherStrength > 4096 || cipherStrength < 256 || cipherStrength % 8 != 0)
		{
			throw new ArgumentException("cipherStrength must be a value in the range of 256 tp 4096 and must be a multiple of 8.");
		}
		m_bitLength = cipherStrength / 2;
	}

	public string ToXmlString(bool includePrivate)
	{
		if (!m_KeyLoaded)
		{
			return string.Empty;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<RSAKeyValue>");
		stringBuilder.Append("<Modulus>" + Convert.ToBase64String(m_RSAParams.N) + "</Modulus>");
		stringBuilder.Append("<Exponent>" + Convert.ToBase64String(m_RSAParams.E) + "</Exponent>");
		if (includePrivate)
		{
			stringBuilder.Append("<P>" + Convert.ToBase64String(m_RSAParams.P) + "</P>");
			stringBuilder.Append("<Q>" + Convert.ToBase64String(m_RSAParams.Q) + "</Q>");
			if (m_RSAParams.DP.Length > 0)
			{
				stringBuilder.Append("<DP>" + Convert.ToBase64String(m_RSAParams.DP) + "</DP>");
			}
			if (m_RSAParams.DQ.Length > 0)
			{
				stringBuilder.Append("<DQ>" + Convert.ToBase64String(m_RSAParams.DQ) + "</DQ>");
			}
			if (m_RSAParams.IQ.Length > 0)
			{
				stringBuilder.Append("<InverseQ>" + Convert.ToBase64String(m_RSAParams.IQ) + "</InverseQ>");
			}
			stringBuilder.Append("<D>" + Convert.ToBase64String(m_RSAParams.D) + "</D>");
		}
		stringBuilder.Append("</RSAKeyValue>");
		return stringBuilder.ToString();
	}

	public void FromXmlString(string xmlString)
	{
		RSAParameters rSAParameters = new RSAParameters();
		using (XmlReader xmlReader = XmlReader.Create(new StringReader(xmlString)))
		{
			int num = 0;
			while (xmlReader.Read())
			{
				if (xmlReader.Value.Trim().Length > 0)
				{
					switch (num)
					{
					case 1:
						rSAParameters.N = Convert.FromBase64String(xmlReader.Value);
						num = 0;
						break;
					case 2:
						rSAParameters.E = Convert.FromBase64String(xmlReader.Value);
						num = 0;
						break;
					case 3:
						rSAParameters.P = Convert.FromBase64String(xmlReader.Value);
						num = 0;
						break;
					case 4:
						rSAParameters.Q = Convert.FromBase64String(xmlReader.Value);
						num = 0;
						break;
					case 5:
						rSAParameters.DP = Convert.FromBase64String(xmlReader.Value);
						num = 0;
						break;
					case 6:
						rSAParameters.DQ = Convert.FromBase64String(xmlReader.Value);
						num = 0;
						break;
					case 7:
						rSAParameters.IQ = Convert.FromBase64String(xmlReader.Value);
						num = 0;
						break;
					case 8:
						rSAParameters.D = Convert.FromBase64String(xmlReader.Value);
						num = 0;
						break;
					}
				}
				XmlNodeType nodeType = xmlReader.NodeType;
				if (nodeType == XmlNodeType.Element)
				{
					switch (xmlReader.Name.ToUpper())
					{
					case "MODULUS":
						num = 1;
						break;
					case "EXPONENT":
						num = 2;
						break;
					case "P":
						num = 3;
						break;
					case "Q":
						num = 4;
						break;
					case "DP":
						num = 5;
						break;
					case "DQ":
						num = 6;
						break;
					case "INVERSEQ":
						num = 7;
						break;
					case "D":
						num = 8;
						break;
					}
				}
			}
		}
		if (rSAParameters.P.Length > 0 && rSAParameters.Q.Length > 0)
		{
			rSAParameters.Phi = new BigInteger((new BigInteger(rSAParameters.P) - 1) * (new BigInteger(rSAParameters.Q) - 1)).getBytes();
		}
		if (Validate_Key_Data(rSAParameters))
		{
			m_RSAParams = rSAParameters;
			m_KeyLoaded = true;
		}
	}

	public void ImportParameters(RSAParameters @params)
	{
		if (Validate_Key_Data(@params))
		{
			m_RSAParams.D = @params.D;
			m_RSAParams.N = @params.N;
			m_RSAParams.DP = @params.DP;
			m_RSAParams.DQ = @params.DQ;
			m_RSAParams.E = @params.E;
			m_RSAParams.IQ = @params.IQ;
			m_RSAParams.P = @params.P;
			m_RSAParams.Q = @params.Q;
			m_RSAParams.Phi = new BigInteger((new BigInteger(@params.P) - 1) * (new BigInteger(@params.Q) - 1)).getBytes();
			m_KeyLoaded = true;
		}
	}

	public RSAParameters ExportParameters()
	{
		RSAParameters rSAParameters = new RSAParameters();
		if (m_KeyLoaded)
		{
			return m_RSAParams;
		}
		return null;
	}

	public void ImportCspBlob(byte[] rawData)
	{
		using (MemoryStream input = new MemoryStream(rawData))
		{
			using BinaryReader reader = new BinaryReader(input);
			BlobHeader header = BlobHeader.FromBinary(reader);
			if (header.BlobType == KeyBlobType.PublicKeyBlob)
			{
				ImportParameters(PublicKeyBlob.FromBinary(reader, header).ToRSAParameters());
				return;
			}
			if (header.BlobType == KeyBlobType.PrivateKeyBlob)
			{
				ImportParameters(PrivateKeyBlob.FromBinary(reader, header).ToRSAParameters());
				return;
			}
		}
		throw new CryptographicException("Invalid key blob data");
	}

	public byte[] ExportCspBlob(bool includePrivateParameters)
	{
		RSAParameters rSAParameters = ExportParameters();
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter writer = new BinaryWriter(memoryStream);
		if (includePrivateParameters)
		{
			PrivateKeyBlob.FromRSAParameters(rSAParameters).ToBinary(writer);
		}
		else
		{
			PublicKeyBlob.FromRSAParameters(rSAParameters).ToBinary(writer);
		}
		return memoryStream.ToArray();
	}

	public void GenerateKeys()
	{
		GenerateKeys(m_bitLength * 2, 65537);
	}

	public void GenerateKeys(int cipherStrength)
	{
		GenerateKeys(cipherStrength, 65537);
	}

	public void GenerateKeys(int cipherStrength, int exponent)
	{
		if (cipherStrength > 4096 || cipherStrength < 256 || cipherStrength % 8 != 0)
		{
			throw new ArgumentException("cipherStrength must be a value between 256 and 4096 and must be a multiple of 8.");
		}
		if (m_isBusy)
		{
			throw new CryptographicException("Operation cannot be performed while a current key generation operation is in progress.");
		}
		m_KeyLoaded = false;
		m_isBusy = true;
		m_bitLength = cipherStrength / 2;
		BigInteger bigInteger = new BigInteger(Math.Abs((long)exponent));
		if (bigInteger % 2 == 0)
		{
			bigInteger += (BigInteger)1;
		}
		m_RSAParams.E = bigInteger.getBytesRaw();
		m_primeProgress = 0;
		m_worker1 = new BackgroundWorker();
		m_worker2 = new BackgroundWorker();
		m_worker1.RunWorkerCompleted += OnPrimeGenerated;
		m_worker2.RunWorkerCompleted += OnPrimeGenerated;
		Generate_Primes();
	}

	private void Generate_Primes()
	{
		m_worker1.DoWork += Generate_P;
		m_worker2.DoWork += Generate_Q;
		m_worker1.RunWorkerAsync();
		m_worker2.RunWorkerAsync();
	}

	private void Generate_P(object sender, DoWorkEventArgs e)
	{
		DateTime now = DateTime.Now;
		int seed = now.Millisecond * (now.Second + now.Minute) / now.Month * now.Year;
		byte[] array = new byte[m_bitLength + 1];
		array = new BigInteger(BigInteger.genPseudoPrime(m_bitLength, new Random(seed))).getBytesRaw();
		m_RSAParams.P = array;
	}

	private void Generate_Q(object sender, DoWorkEventArgs e)
	{
		DateTime now = DateTime.Now;
		int seed = (now.Year + now.Second + now.Minute + now.Millisecond) / 3;
		byte[] array = new byte[m_bitLength + 1];
		array = new BigInteger(BigInteger.genPseudoPrime(m_bitLength, new Random(seed))).getBytesRaw();
		m_RSAParams.Q = array;
	}

	private void BuildKeys()
	{
		BigInteger bigInteger = new BigInteger(m_RSAParams.P);
		BigInteger bigInteger2 = new BigInteger(m_RSAParams.Q);
		BigInteger bigInteger3 = new BigInteger(m_RSAParams.E);
		BigInteger bigInteger4 = new BigInteger(0L);
		BigInteger bigInteger5 = new BigInteger(0L);
		BigInteger bigInteger6 = new BigInteger(0L);
		BigInteger bigInteger7 = new BigInteger(0L);
		BigInteger bigInteger8 = new BigInteger(0L);
		BigInteger bigInteger9 = new BigInteger(0L);
		if (bigInteger < bigInteger2)
		{
			BigInteger bigInteger10 = bigInteger;
			bigInteger = bigInteger2;
			bigInteger2 = bigInteger10;
			bigInteger10 = null;
			m_RSAParams.P = bigInteger.getBytesRaw();
			m_RSAParams.Q = bigInteger2.getBytesRaw();
		}
		bigInteger4 = bigInteger * bigInteger2;
		m_RSAParams.N = bigInteger4.getBytesRaw();
		bigInteger9 = (bigInteger - 1) * (bigInteger2 - 1);
		m_RSAParams.Phi = bigInteger9.getBytesRaw();
		while (bigInteger9.gcd(bigInteger3) > 1)
		{
			bigInteger3 += (BigInteger)2;
			for (; !bigInteger3.isProbablePrime(); bigInteger3 += (BigInteger)2)
			{
			}
		}
		m_RSAParams.E = bigInteger3.getBytesRaw();
		bigInteger5 = bigInteger3.modInverse(bigInteger9);
		m_RSAParams.D = bigInteger5.getBytesRaw();
		bigInteger6 = bigInteger3.modInverse(bigInteger - 1);
		m_RSAParams.DP = bigInteger6.getBytesRaw();
		bigInteger7 = bigInteger3.modInverse(bigInteger2 - 1);
		m_RSAParams.DQ = bigInteger7.getBytesRaw();
		bigInteger8 = bigInteger2.modInverse(bigInteger);
		m_RSAParams.IQ = bigInteger8.getBytesRaw();
		m_KeyLoaded = true;
		m_isBusy = false;
		OnKeysGenerated(this);
	}

	private void OnPrimeGenerated(object sender, RunWorkerCompletedEventArgs e)
	{
		m_primeProgress += 50;
		if (m_primeProgress != 100)
		{
			return;
		}
		BigInteger bigInteger = new BigInteger(m_RSAParams.P);
		BigInteger bigInteger2 = new BigInteger(m_RSAParams.Q);
		if (bigInteger == bigInteger2)
		{
			m_primeProgress = 50;
			m_worker2.DoWork += Generate_Q;
			m_worker2.RunWorkerAsync();
			return;
		}
		if (bigInteger < bigInteger2)
		{
			BigInteger bigInteger3 = new BigInteger(bigInteger);
			bigInteger = bigInteger2;
			bigInteger2 = bigInteger3;
			m_RSAParams.P = bigInteger.getBytesRaw();
			m_RSAParams.Q = bigInteger2.getBytesRaw();
		}
		BuildKeys();
	}

	public byte[] Encrypt(byte[] dataBytes)
	{
		if (m_isBusy)
		{
			throw new CryptographicException("Operation cannot be performed while a current key generation operation is in progress.");
		}
		if (!m_KeyLoaded)
		{
			throw new CryptographicException("No key has been loaded.  You must import a key or make a call to GenerateKeys() before encrypting.");
		}
		return DoEncrypt(AddEncryptionPadding(dataBytes));
	}

	public byte[] EncryptPrivate(byte[] databytes)
	{
		if (m_isBusy)
		{
			throw new CryptographicException("Operation cannot be performed while a current key generation operation is in progress.");
		}
		if (!m_KeyLoaded)
		{
			throw new CryptographicException("No key has been loaded.  You must import a key or make a call to GenerateKeys() before encrypting.");
		}
		return DoEncryptPrivate(AddEncryptionPadding(databytes));
	}

	private byte[] AddEncryptionPadding(byte[] dataBytes)
	{
		return m_PaddingProvider.EncodeMessage(dataBytes, m_RSAParams);
	}

	private byte[] DoEncrypt(byte[] dataBytes)
	{
		if (m_RSAParams.E == null || m_RSAParams.N == null || m_RSAParams.E.Length == 0 || m_RSAParams.N.Length == 0)
		{
			throw new CryptographicException("Invalid Key.");
		}
		return encryptData(dataBytes, m_RSAParams.E, m_RSAParams.N);
	}

	private byte[] DoEncryptPrivate(byte[] dataBytes)
	{
		if (!Validate_Private_Key())
		{
			return null;
		}
		return encryptData(dataBytes, m_RSAParams.D, m_RSAParams.N);
	}

	private byte[] encryptData(byte[] dataBytes, byte[] bytExponent, byte[] bytModulus)
	{
		if (dataBytes.Length > bytModulus.Length)
		{
			throw new CryptographicException("Data length cannot be larger than the modulus.  Specify a larger cipher strength in the constructor and generate a new key pair, or consider encrypting a smaller amount of data.");
		}
		BigInteger bigInteger = new BigInteger(dataBytes, dataBytes.Length);
		BigInteger bigInteger2 = bigInteger.modPow(new BigInteger(bytExponent), new BigInteger(bytModulus));
		return bigInteger2.getBytesRaw();
	}

	public byte[] SignData(byte[] dataBytes, ISignatureProvider signatureProvider)
	{
		if (m_isBusy)
		{
			throw new CryptographicException("Operation cannot be performed while a current key generation operation is in progress.");
		}
		if (!m_KeyLoaded)
		{
			throw new CryptographicException("No key has been loaded.  You must import a key or make a call to GenerateKeys() before performing data operations.");
		}
		return DoEncryptPrivate(signatureProvider.EncodeSignature(dataBytes, m_RSAParams));
	}

	public byte[] Decrypt(byte[] encryptedBytes)
	{
		if (m_isBusy)
		{
			throw new CryptographicException("Operation cannot be performed while a current key generation operation is in progress.");
		}
		if (!m_KeyLoaded)
		{
			throw new CryptographicException("No key has been loaded.  You must import a key or make a call to GenerateKeys() before performing data operations.");
		}
		byte[] dataBytes = DoDecrypt(ref encryptedBytes);
		return RemoveEncryptionPadding(dataBytes);
	}

	public byte[] DecryptPublic(byte[] encryptedBytes)
	{
		if (m_isBusy)
		{
			throw new CryptographicException("Operation cannot be performed while a current key generation operation is in progress.");
		}
		if (!m_KeyLoaded)
		{
			throw new CryptographicException("No key has been loaded.  You must import a key or make a call to GenerateKeys() before performing data operations.");
		}
		byte[] dataBytes = DoDecryptPublic(ref encryptedBytes);
		return m_PaddingProvider.DecodeMessage(dataBytes, m_RSAParams);
	}

	private byte[] DoDecrypt(ref byte[] encryptedBytes)
	{
		if (Validate_Private_Key())
		{
			return decryptData(encryptedBytes, m_RSAParams.D, m_RSAParams.N);
		}
		throw new CryptographicException("Invalid Key.");
	}

	private byte[] DoDecryptPublic(ref byte[] encryptedBytes)
	{
		if (m_RSAParams.E.Length == 0 || m_RSAParams.N.Length == 0)
		{
			throw new CryptographicException("Invalid Key.");
		}
		return decryptData(encryptedBytes, m_RSAParams.E, m_RSAParams.N);
	}

	private byte[] decryptData(byte[] dataBytes, byte[] bytExponent, byte[] bytModulus)
	{
		BigInteger bigInteger = new BigInteger(dataBytes, dataBytes.Length);
		return bigInteger.modPow(new BigInteger(bytExponent), new BigInteger(bytModulus)).getBytesRaw();
	}

	private byte[] RemoveEncryptionPadding(byte[] dataBytes)
	{
		return m_PaddingProvider.DecodeMessage(dataBytes, m_RSAParams);
	}

	public bool VerifyData(byte[] unsignedData, byte[] encryptedData, ISignatureProvider signatureProvider)
	{
		if (m_isBusy)
		{
			throw new CryptographicException("Operation cannot be performed while a current key generation operation is in progress.");
		}
		if (!m_KeyLoaded)
		{
			throw new CryptographicException("No key has been loaded.  You must import a key or make a call to GenerateKeys() before performing data operations.");
		}
		return signatureProvider.VerifySignature(unsignedData, DoDecryptPublic(ref encryptedData), m_RSAParams);
	}

	private bool Validate_Key_Data(RSAParameters @params)
	{
		bool result = true;
		if (@params.N.Length <= 0)
		{
			throw new CryptographicException("Value for Modulus (N) is missing or invalid.");
		}
		if (@params.E.Length <= 0)
		{
			throw new CryptographicException("Value for Public Exponent (E) is missing or invalid.");
		}
		if (@params.D.Length > 0 || @params.P.Length > 0 || @params.Q.Length > 0)
		{
			if (@params.P.Length <= 0)
			{
				throw new CryptographicException("Value for P is missing or invalid.");
			}
			if (@params.Q.Length <= 0)
			{
				throw new CryptographicException("Value for Q is missing or invalid.");
			}
			if (@params.D.Length <= 0)
			{
				throw new CryptographicException("Value for Private Exponent (D) is missing or invalid.");
			}
			if (@params.P.Length != @params.N.Length / 2 || @params.Q.Length != @params.N.Length / 2)
			{
				throw new CryptographicException("Invalid Key.");
			}
			BigInteger bigInteger = new BigInteger(@params.N);
			BigInteger bigInteger2 = new BigInteger(@params.P);
			BigInteger bigInteger3 = new BigInteger(@params.Q);
			BigInteger bigInteger4 = new BigInteger(bigInteger2 * bigInteger3);
			if (!(bigInteger4 == bigInteger))
			{
				throw new CryptographicException("Invalid Key.");
			}
			bigInteger4 = null;
		}
		return result;
	}

	private bool Validate_Private_Key()
	{
		bool result = true;
		if (m_RSAParams.N.Length + m_RSAParams.E.Length + m_RSAParams.P.Length + m_RSAParams.Q.Length + m_RSAParams.D.Length == 0)
		{
			throw new CryptographicException("Invalid key");
		}
		if (m_RSAParams.P.Length != m_RSAParams.N.Length / 2 || m_RSAParams.Q.Length != m_RSAParams.N.Length / 2)
		{
			throw new CryptographicException("Invalid Key.");
		}
		return result;
	}
}
