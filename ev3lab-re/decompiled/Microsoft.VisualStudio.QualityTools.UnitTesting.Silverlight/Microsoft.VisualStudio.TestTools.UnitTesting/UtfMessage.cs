using System;
using System.Collections.Generic;
using System.Globalization;
using System.Resources;

namespace Microsoft.VisualStudio.TestTools.UnitTesting;

internal class UtfMessage
{
	private object[] m_array;

	private string m_name;

	private ResourceManager m_rm;

	private Type m_t;

	private static Dictionary<Type, ResourceManager> s_resourceManagers = new Dictionary<Type, ResourceManager>();

	public ResourceManager RM
	{
		get
		{
			if (m_rm == null && !s_resourceManagers.TryGetValue(m_t, out m_rm))
			{
				s_resourceManagers.Add(m_t, m_rm = new ResourceManager(m_t));
			}
			return m_rm;
		}
	}

	internal string Name => m_name;

	internal object[] Params => m_array;

	private UtfMessage()
	{
	}

	public UtfMessage(string name, Type type, ResourceManager resourceManager, object[] array)
	{
		m_name = name;
		m_rm = resourceManager;
		m_array = array;
		m_t = type;
	}

	public static implicit operator string(UtfMessage utfMessage)
	{
		return utfMessage.ToString();
	}

	public override string ToString()
	{
		string text = RM.GetString(Name, CultureInfo.CurrentUICulture);
		object[] array = Params;
		if (array != null)
		{
			return string.Format(CultureInfo.CurrentCulture, text, array);
		}
		return text;
	}
}
