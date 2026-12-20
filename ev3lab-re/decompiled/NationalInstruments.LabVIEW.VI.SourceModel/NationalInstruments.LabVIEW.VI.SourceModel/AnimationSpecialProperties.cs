using System;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Media;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public sealed class AnimationSpecialProperties
{
	private const string ScaleX = "ScaleX";

	private const string ScaleY = "ScaleY";

	private const string TranslateX = "TranslateX";

	private const string TranslateY = "TranslateY";

	private const string RotationAngle = "RotationAngle";

	private static string[] _specialPropertyNames = new string[5] { "ScaleX", "ScaleY", "TranslateX", "TranslateY", "RotationAngle" };

	[SuppressMessage("Microsoft.Performance", "CA1819:PropertiesShouldNotReturnArrays", Justification = "Only used in one other place")]
	public static string[] SpecialPropertyNames => _specialPropertyNames;

	private AnimationSpecialProperties()
	{
	}

	public static bool IsSpecialProperty(string propertyName)
	{
		return _specialPropertyNames.FindIndex((string p) => p == propertyName) >= 0;
	}

	public static bool IsRotationAngle(string propertyName)
	{
		return string.Compare("RotationAngle", propertyName, StringComparison.Ordinal) == 0;
	}

	public static bool IsScaleX(string propertyName)
	{
		return string.Compare("ScaleX", propertyName, StringComparison.Ordinal) == 0;
	}

	public static bool IsScaleY(string propertyName)
	{
		return string.Compare("ScaleY", propertyName, StringComparison.Ordinal) == 0;
	}

	public static bool IsTranslateX(string propertyName)
	{
		return string.Compare("TranslateX", propertyName, StringComparison.Ordinal) == 0;
	}

	public static bool IsTranslateY(string propertyName)
	{
		return string.Compare("TranslateY", propertyName, StringComparison.Ordinal) == 0;
	}

	public static object GetSpecialPropertyValue(FrameworkElement selectedElement, string propertyName)
	{
		object obj = null;
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
		object valueProperty = xamlElement.GetValueProperty(new PropertyIdentifier("RenderTransform"));
		TransformGroup val = (TransformGroup)((valueProperty is TransformGroup) ? valueProperty : null);
		if (val == null)
		{
			if (propertyName == "ScaleX" || propertyName == "ScaleY")
			{
				return 1.0;
			}
			return 0.0;
		}
		switch (propertyName)
		{
		case "ScaleX":
		case "ScaleY":
			foreach (Transform item in (PresentationFrameworkCollection<Transform>)(object)val.Children)
			{
				ScaleTransform val4 = (ScaleTransform)(object)((item is ScaleTransform) ? item : null);
				if (val4 != null)
				{
					obj = ((!(propertyName == "ScaleX")) ? ((object)val4.ScaleY) : ((object)val4.ScaleX));
					break;
				}
			}
			if (obj == null)
			{
				obj = 1.0;
			}
			break;
		case "TranslateX":
		case "TranslateY":
			foreach (Transform item2 in (PresentationFrameworkCollection<Transform>)(object)val.Children)
			{
				TranslateTransform val3 = (TranslateTransform)(object)((item2 is TranslateTransform) ? item2 : null);
				if (val3 != null)
				{
					obj = ((!(propertyName == "TranslateX")) ? ((object)val3.Y) : ((object)val3.X));
					break;
				}
			}
			if (obj == null)
			{
				obj = 0.0;
			}
			break;
		default:
			foreach (Transform item3 in (PresentationFrameworkCollection<Transform>)(object)val.Children)
			{
				RotateTransform val2 = (RotateTransform)(object)((item3 is RotateTransform) ? item3 : null);
				if (val2 != null)
				{
					obj = val2.Angle;
					break;
				}
			}
			if (obj == null)
			{
				obj = 0.0;
			}
			break;
		}
		return obj;
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "name", Justification = "TODO")]
	private static void AddTransform(TransformGroup tg, string name)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		ScaleTransform val = new ScaleTransform();
		((PresentationFrameworkCollection<Transform>)(object)tg.Children).Add((Transform)(object)val);
		SkewTransform val2 = new SkewTransform();
		((PresentationFrameworkCollection<Transform>)(object)tg.Children).Add((Transform)(object)val2);
		RotateTransform val3 = new RotateTransform();
		((PresentationFrameworkCollection<Transform>)(object)tg.Children).Add((Transform)(object)val3);
		TranslateTransform val4 = new TranslateTransform();
		((PresentationFrameworkCollection<Transform>)(object)tg.Children).Add((Transform)(object)val4);
	}

	public static void MaybeAddTransform(XamlElement xamlElement, string name)
	{
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Expected Obj, but got Unknown
		bool flag = false;
		object valueProperty = xamlElement.GetValueProperty(new PropertyIdentifier("RenderTransform"));
		TransformGroup val = (TransformGroup)((valueProperty is TransformGroup) ? valueProperty : null);
		if (val != null && val.Children != null)
		{
			foreach (Transform item in (PresentationFrameworkCollection<Transform>)(object)val.Children)
			{
				switch (name)
				{
				case "ScaleX":
				case "ScaleY":
				{
					ScaleTransform val3 = (ScaleTransform)(object)((item is ScaleTransform) ? item : null);
					if (val3 == null)
					{
						break;
					}
					flag = true;
					goto end_IL_00b3;
				}
				case "TranslateX":
				case "TranslateY":
				{
					TranslateTransform val4 = (TranslateTransform)(object)((item is TranslateTransform) ? item : null);
					if (val4 == null)
					{
						break;
					}
					flag = true;
					goto end_IL_00b3;
				}
				case "RotationAngle":
				{
					RotateTransform val2 = (RotateTransform)(object)((item is RotateTransform) ? item : null);
					if (val2 == null)
					{
						break;
					}
					flag = true;
					goto end_IL_00b3;
				}
				}
				continue;
				end_IL_00b3:
				break;
			}
			if (!flag)
			{
				AddTransform(val, name);
			}
		}
		else
		{
			val = new TransformGroup();
			AddTransform(val, name);
		}
		xamlElement.SetValueProperty(new PropertyIdentifier("RenderTransform"), val, useTransactions: false);
	}

	private static int FindTransformIndex(FrameworkElement selectedElement, string name)
	{
		int num = 0;
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)selectedElement);
		object valueProperty = xamlElement.GetValueProperty(new PropertyIdentifier("RenderTransform"));
		TransformGroup val = (TransformGroup)((valueProperty is TransformGroup) ? valueProperty : null);
		if (val == null || val.Children == null)
		{
			return 0;
		}
		foreach (Transform item in (PresentationFrameworkCollection<Transform>)(object)val.Children)
		{
			switch (name)
			{
			case "ScaleX":
			case "ScaleY":
			{
				ScaleTransform val3 = (ScaleTransform)(object)((item is ScaleTransform) ? item : null);
				if (val3 != null)
				{
					return num;
				}
				break;
			}
			case "TranslateX":
			case "TranslateY":
			{
				TranslateTransform val4 = (TranslateTransform)(object)((item is TranslateTransform) ? item : null);
				if (val4 != null)
				{
					return num;
				}
				break;
			}
			case "RotationAngle":
			{
				RotateTransform val2 = (RotateTransform)(object)((item is RotateTransform) ? item : null);
				if (val2 != null)
				{
					return num;
				}
				break;
			}
			}
			num++;
		}
		return num;
	}

	public static string NameToPropertyPath(FrameworkElement selectedElement, string name)
	{
		if (name.Contains("."))
		{
			return "(" + name + ")";
		}
		return name switch
		{
			"ScaleX" => "(UIElement.RenderTransform).Children[" + FindTransformIndex(selectedElement, name) + "].ScaleX", 
			"ScaleY" => "(UIElement.RenderTransform).Children[" + FindTransformIndex(selectedElement, name) + "].ScaleY", 
			"TranslateX" => "(UIElement.RenderTransform).Children[" + FindTransformIndex(selectedElement, name) + "].X", 
			"TranslateY" => "(UIElement.RenderTransform).Children[" + FindTransformIndex(selectedElement, name) + "].Y", 
			"RotationAngle" => "(UIElement.RenderTransform).Children[" + FindTransformIndex(selectedElement, name) + "].Angle", 
			_ => name, 
		};
	}

	public static string PropertyPathToName(string path)
	{
		string[] array = path.Split(new char[1] { '.' });
		if (path.EndsWith(".Color)", StringComparison.CurrentCulture))
		{
			return GetBrushPropertyName(path);
		}
		if (path.StartsWith("(", StringComparison.CurrentCulture) && path.EndsWith(")", StringComparison.CurrentCulture))
		{
			return path.Substring(1, path.Length - 2);
		}
		return array[^1] switch
		{
			"ScaleX" => "ScaleX", 
			"ScaleY" => "ScaleY", 
			"X" => "TranslateX", 
			"Y" => "TranslateY", 
			"Angle" => "RotationAngle", 
			_ => path, 
		};
	}

	private static string GetBrushPropertyName(string path)
	{
		string[] array = path.Split(new char[1] { '.' });
		string text = array[1];
		return text.Substring(0, text.Length - 1);
	}

	public static void SetSpecialPropertyValue(XamlElement xamlElement, string propertyName, object value)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Expected Obj, but got Unknown
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_020f: Expected Obj, but got Unknown
		object valueProperty = xamlElement.GetValueProperty(new PropertyIdentifier("RenderTransform"));
		TransformGroup val = (TransformGroup)((valueProperty is TransformGroup) ? valueProperty : null);
		if (val == null)
		{
			val = new TransformGroup();
		}
		bool flag = false;
		switch (propertyName)
		{
		case "ScaleX":
		case "ScaleY":
			foreach (Transform item in (PresentationFrameworkCollection<Transform>)(object)val.Children)
			{
				ScaleTransform val6 = (ScaleTransform)(object)((item is ScaleTransform) ? item : null);
				if (val6 != null)
				{
					if (propertyName == "ScaleX")
					{
						val6.ScaleX = (double)value;
						flag = true;
					}
					else
					{
						val6.ScaleY = (double)value;
						flag = true;
					}
					break;
				}
			}
			if (!flag)
			{
				ScaleTransform val7 = new ScaleTransform();
				if (propertyName == "ScaleX")
				{
					val7.ScaleX = (double)value;
				}
				else
				{
					val7.ScaleY = (double)value;
				}
				((PresentationFrameworkCollection<Transform>)(object)val.Children).Add((Transform)(object)val7);
			}
			break;
		case "TranslateX":
		case "TranslateY":
			foreach (Transform item2 in (PresentationFrameworkCollection<Transform>)(object)val.Children)
			{
				TranslateTransform val4 = (TranslateTransform)(object)((item2 is TranslateTransform) ? item2 : null);
				if (val4 != null)
				{
					if (propertyName == "TranslateX")
					{
						val4.X = (double)value;
						flag = true;
					}
					else
					{
						val4.Y = (double)value;
						flag = true;
					}
					break;
				}
			}
			if (!flag)
			{
				TranslateTransform val5 = new TranslateTransform();
				if (propertyName == "TranslateX")
				{
					val5.X = (double)value;
				}
				else
				{
					val5.Y = (double)value;
				}
				((PresentationFrameworkCollection<Transform>)(object)val.Children).Add((Transform)(object)val5);
			}
			break;
		default:
			foreach (Transform item3 in (PresentationFrameworkCollection<Transform>)(object)val.Children)
			{
				RotateTransform val2 = (RotateTransform)(object)((item3 is RotateTransform) ? item3 : null);
				if (val2 != null)
				{
					val2.Angle = (double)value;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				RotateTransform val3 = new RotateTransform();
				val3.Angle = (double)value;
				((PresentationFrameworkCollection<Transform>)(object)val.Children).Add((Transform)(object)val3);
			}
			break;
		}
		xamlElement.SetValueProperty(new PropertyIdentifier("RenderTransform"), val, useTransactions: false);
	}
}
