namespace RSA;

public class RSAParameters
{
	private byte[] m_E = new byte[0];

	private byte[] m_N = new byte[0];

	private byte[] m_P = new byte[0];

	private byte[] m_Q = new byte[0];

	private byte[] m_DP = new byte[0];

	private byte[] m_DQ = new byte[0];

	private byte[] m_IQ = new byte[0];

	private byte[] m_D = new byte[0];

	private byte[] m_Phi = new byte[0];

	public byte[] E
	{
		get
		{
			return m_E;
		}
		set
		{
			m_E = value;
		}
	}

	public byte[] N
	{
		get
		{
			return m_N;
		}
		set
		{
			m_N = value;
		}
	}

	public byte[] P
	{
		get
		{
			return m_P;
		}
		set
		{
			m_P = value;
		}
	}

	public byte[] Q
	{
		get
		{
			return m_Q;
		}
		set
		{
			m_Q = value;
		}
	}

	public byte[] DP
	{
		get
		{
			return m_DP;
		}
		set
		{
			m_DP = value;
		}
	}

	public byte[] DQ
	{
		get
		{
			return m_DQ;
		}
		set
		{
			m_DQ = value;
		}
	}

	public byte[] IQ
	{
		get
		{
			return m_IQ;
		}
		set
		{
			m_IQ = value;
		}
	}

	public byte[] D
	{
		get
		{
			return m_D;
		}
		set
		{
			m_D = value;
		}
	}

	internal byte[] Phi
	{
		get
		{
			return m_Phi;
		}
		set
		{
			m_Phi = value;
		}
	}
}
