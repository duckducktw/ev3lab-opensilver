using System;
using System.Reflection;
using System.Windows.Markup;

namespace NationalInstruments.X3.Plugins;

public class StaticExtension : MarkupExtension
{
	private string _member;

	public string Member
	{
		get
		{
			return _member;
		}
		set
		{
			if (value == null)
			{
				throw new ArgumentNullException("Member");
			}
			_member = value;
		}
	}

	public override object ProvideValue(IServiceProvider serviceProvider)
	{
		if (_member == null)
		{
			throw new InvalidOperationException("member cannot be null");
		}
		int num = _member.IndexOf('.');
		if (num < 0)
		{
			throw new ArgumentException("dotIndex");
		}
		string text = _member.Substring(0, num);
		if (text == string.Empty)
		{
			throw new ArgumentException("typeString");
		}
		object? service = serviceProvider?.GetService(typeof(IXamlTypeResolver));
		IXamlTypeResolver val = (IXamlTypeResolver)((service is IXamlTypeResolver) ? service : null);
		string text2 = _member.Substring(num + 1, _member.Length - num - 1);
		if (text2 == string.Empty)
		{
			throw new ArgumentException("fieldString");
		}
		Type type = null;
		if (val != null)
		{
			type = val.Resolve(text);
		}
		else
		{
			// OpenSilver fallback: IXamlTypeResolver is null; resolve type name across loaded assemblies
			string bareName = text.Contains(":") ? text.Substring(text.IndexOf(':') + 1) : text;
			foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
			{
				try
				{
					foreach (var t in asm.GetTypes())
					{
						if (t.Name == bareName && (t.Namespace?.StartsWith("NationalInstruments.X3.Plugins") == true))
						{
							type = t;
							break;
						}
					}
					if (type != null) break;
				}
				catch { }
			}
			if (type == null)
			{
				throw new ArgumentException("xamlTypeResolver: could not resolve " + text);
			}
		}
		if (type.IsEnum)
		{
			return Enum.Parse(type, text2, ignoreCase: true);
		}
		bool flag = false;
		object result = null;
		object field = type.GetField(text2, BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
		if (field == null)
		{
			field = type.GetProperty(text2, BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			if (field is PropertyInfo)
			{
				result = ((PropertyInfo)field).GetValue(null, null);
				flag = true;
			}
		}
		else if (field is FieldInfo)
		{
			result = ((FieldInfo)field).GetValue(null);
			flag = true;
		}
		if (flag)
		{
			return result;
		}
		throw new ArgumentException("not found");
	}
}
