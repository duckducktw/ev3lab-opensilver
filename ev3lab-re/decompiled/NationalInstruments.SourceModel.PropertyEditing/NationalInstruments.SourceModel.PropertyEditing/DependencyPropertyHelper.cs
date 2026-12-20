using System;
using System.Reflection;
using System.Windows;

namespace NationalInstruments.SourceModel.PropertyEditing;

public static class DependencyPropertyHelper
{
	private static Memo<FieldInfo, bool> _isAttachedPropertyMemo = new FuncMemo<FieldInfo, bool>((FieldInfo fieldInfo) => fieldInfo.IsAttachedProperty());

	public static Memo<FieldInfo, bool> IsAttachedPropertyMemo => _isAttachedPropertyMemo;

	private static bool IsAttachedProperty(this FieldInfo info)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if ((object)info.FieldType != typeof(DependencyProperty))
		{
			return false;
		}
		_ = (DependencyProperty)info.GetValue(null);
		int num = info.Name.LastIndexOf("Property", StringComparison.Ordinal);
		if (num == -1)
		{
			return false;
		}
		string text = info.Name.Substring(0, num);
		string name = "Set" + text;
		string name2 = "Get" + text;
		BindingFlags bindingAttr = BindingFlags.Static | BindingFlags.Public;
		MethodInfo method = info.DeclaringType.GetMethod(name2, bindingAttr);
		MethodInfo method2 = info.DeclaringType.GetMethod(name, bindingAttr);
		if ((object)method != null)
		{
			return (object)method2 != null;
		}
		return false;
	}
}
