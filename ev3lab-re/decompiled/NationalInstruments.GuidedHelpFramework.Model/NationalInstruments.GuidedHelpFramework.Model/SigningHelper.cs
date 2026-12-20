using System;
using System.ComponentModel.Composition;
using System.Text;
using NationalInstruments.GuidedHelpFramework.Model.Interfaces;
using RSA;
using RSA.SignatureProviders;

namespace NationalInstruments.GuidedHelpFramework.Model;

[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(SigningHelper))]
public class SigningHelper : IPartImportsSatisfiedNotification, IDisposable
{
	private RSACrypto _rsaCrypto;

	private ISignatureProvider _signatureProvider = new EMSAPKCS1v1_5_SHA256();

	private string _publicKeyXML = "<RSAKeyValue><Modulus>l/LlpPzl51BOPg5ONIaNblzd6VNLqJ0RiWcbQcrFm23QmEcKTtPEgxTe0XEZi4XULqf+DQNMIYbC3DIGmukJxQ==</Modulus><Exponent>AAEAAQ==</Exponent></RSAKeyValue>";

	private string _privateKeyXML;

	[Import(typeof(IConfigTokens))]
	public IConfigTokens ConfigTokens { get; set; }

	public SigningHelper()
	{
		_rsaCrypto = new RSACrypto();
		_rsaCrypto.FromXmlString(_publicKeyXML);
	}

	public void OnImportsSatisfied()
	{
		if (!string.IsNullOrEmpty(ConfigTokens.GuidedHelpPrivateKey))
		{
			try
			{
				byte[] array = Convert.FromBase64String(ConfigTokens.GuidedHelpPrivateKey);
				_privateKeyXML = Encoding.UTF8.GetString(array, 0, array.Length);
				_rsaCrypto.FromXmlString(_privateKeyXML);
			}
			catch (Exception)
			{
			}
		}
	}

	internal string CreateSignature(byte[] data)
	{
		if (_privateKeyXML != null)
		{
			byte[] inArray = _rsaCrypto.SignData(data, _signatureProvider);
			return Convert.ToBase64String(inArray);
		}
		return null;
	}

	internal bool CheckSignature(string signature, byte[] data)
	{
		if (string.IsNullOrEmpty(signature))
		{
			return false;
		}
		try
		{
			byte[] encryptedData = Convert.FromBase64String(signature);
			return _rsaCrypto.VerifyData(data, encryptedData, _signatureProvider);
		}
		catch (FormatException)
		{
			return false;
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void Dispose(bool disposing)
	{
	}
}
