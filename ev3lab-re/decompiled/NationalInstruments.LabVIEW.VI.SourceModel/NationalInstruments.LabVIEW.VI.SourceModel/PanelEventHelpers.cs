using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;
using NationalInstruments.SourceModel.Modeling.Proxy.TypeConverters;
using NationalInstruments.SourceModel.PropertyEditing;

namespace NationalInstruments.LabVIEW.VI.SourceModel;

public class PanelEventHelpers : IPanelEventHelpers
{
	private bool _importSatisfied;

	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<TypeConverter, ITypeConverterMetadata>> TypeConverters { get; set; }

	public Canvas FindFrontPanelCanvas(FrameworkElement el)
	{
		if (el == null)
		{
			return null;
		}
		if (el is FrontPanelCanvas)
		{
			return (Canvas)(object)((el is Canvas) ? el : null);
		}
		FrontPanelCanvas frontPanelCanvas = el.Parent as FrontPanelCanvas;
		while (frontPanelCanvas == null && el != null)
		{
			DependencyObject parent = el.Parent;
			el = (FrameworkElement)(object)((parent is FrameworkElement) ? parent : null);
			if (el != null)
			{
				frontPanelCanvas = el as FrontPanelCanvas;
			}
		}
		return (Canvas)(object)frontPanelCanvas;
	}

	private XamlElement FindControlByXamlName(XamlElement panelElement, string xamlName)
	{
		if (string.CompareOrdinal(xamlName, panelElement.XamlName) == 0)
		{
			return panelElement;
		}
		foreach (XamlElement child in panelElement.Children)
		{
			if (child.XamlName != null && string.CompareOrdinal(child.XamlName, xamlName) == 0)
			{
				return child;
			}
			if (child.Children.Count > 0)
			{
				XamlElement xamlElement2 = FindControlByXamlName(child, xamlName);
				if (xamlElement2 != null)
				{
					return xamlElement2;
				}
			}
		}
		return null;
	}

	private string ControlNameFromDisplayNameInternal(XamlElement panelElement, string displayName)
	{
		if (string.CompareOrdinal(displayName, panelElement.Name.ToString()) == 0)
		{
			return displayName;
		}
		foreach (XamlElement child in panelElement.Children)
		{
			if (child.Name != null && string.CompareOrdinal(child.Name.ToString(), displayName) == 0)
			{
				return child.XamlName;
			}
			if (child.Children.Count > 0)
			{
				string text = ControlNameFromDisplayNameInternal(child, displayName);
				if (text != null)
				{
					return text;
				}
			}
		}
		return null;
	}

	public string ControlNameFromDisplayName(Panel parent, string displayName)
	{
		XamlElement panelElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)parent);
		return ControlNameFromDisplayNameInternal(panelElement, displayName);
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<string> PopulateAnimationList(Canvas parent, string controlName)
	{
		List<string> list = new List<string>();
		if (controlName == null)
		{
			return list;
		}
		XamlElement panelElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)parent);
		XamlElement xamlElement = FindControlByXamlName(panelElement, controlName);
		if (xamlElement != null && !(xamlElement is FrontPanel))
		{
			IEnumerable<GenericAnimation> animations = FrontPanelModelElementHelper.GetAnimations((FrontPanelModelElement)xamlElement);
			foreach (GenericAnimation item in animations)
			{
				list.Add(item.Name);
			}
		}
		list.Sort();
		return list;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<string> PopulatePropertyNameList(Canvas parent, string controlName, Type typeMatch)
	{
		return PopulatePropertyNameList(parent, controlName, typeMatch, mustConvertFromString: false);
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<string> PopulatePropertyNameList(Canvas parent, string controlName, Type typeMatch, bool mustConvertFromString)
	{
		List<string> list = new List<string>();
		if (controlName == null)
		{
			return list;
		}
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)parent);
		if (string.CompareOrdinal(controlName, xamlElement.Name.ToString()) == 0)
		{
			list = PopulatePropertyNameList((DependencyObject)(object)parent, typeMatch, mustConvertFromString);
		}
		else
		{
			XamlElement xamlElement2 = FindControlByXamlName(xamlElement, controlName);
			if (xamlElement2 != null)
			{
				list = PopulatePropertyNameList(xamlElement2, typeMatch, mustConvertFromString);
			}
		}
		list.Sort();
		return list;
	}

	private List<string> PopulatePropertyNameList(XamlElement modelElement, Type typeMatch, bool mustConvertFromString)
	{
		if (mustConvertFromString && !_importSatisfied)
		{
			CompositionBatch batch = new CompositionBatch();
			batch.AddPart(this);
			modelElement.Host.CompositionContainer.Compose(batch);
			_importSatisfied = true;
		}
		List<string> list = new List<string>();
		IEnumerable<PropertyEntry> properties = modelElement.Properties;
		foreach (PropertyEntry item in properties)
		{
			if (((object)typeMatch == null || (object)item.PropertyType == typeMatch) && ((mustConvertFromString && CanConvertFromString(item.PropertyType)) || !mustConvertFromString) && PropertyIsBindable(modelElement, item) && !ExcludePropertyByName(item.PropertyName))
			{
				list.Add(item.PropertyName);
			}
		}
		list.Sort();
		return list;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<string> PopulatePropertyNameList(DependencyObject element, Type typeMatch, bool mustConvertFromString)
	{
		if (mustConvertFromString && !_importSatisfied)
		{
			XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual(element);
			CompositionBatch batch = new CompositionBatch();
			batch.AddPart(this);
			xamlElement.Host.CompositionContainer.Compose(batch);
			_importSatisfied = true;
		}
		List<string> list = new List<string>();
		if (DesignerNodeHelpers.GetModelForVisual(element) is XamlElement { Properties: var properties } xamlElement2)
		{
			foreach (PropertyEntry item in properties)
			{
				if (((object)typeMatch == null || (object)item.PropertyType == typeMatch) && ((mustConvertFromString && CanConvertFromString(item.PropertyType)) || !mustConvertFromString) && PropertyIsBindable(xamlElement2, item) && !ExcludePropertyByName(item.PropertyName))
				{
					list.Add(item.PropertyName);
				}
			}
		}
		list.Sort();
		return list;
	}

	private static bool ExcludePropertyByName(string propertyName)
	{
		if (!propertyName.StartsWith("DesignerNodeProperties", StringComparison.Ordinal) && !propertyName.StartsWith("ControlMapInfo", StringComparison.Ordinal) && !propertyName.StartsWith("AnimationProperties", StringComparison.Ordinal))
		{
			return propertyName.StartsWith("EventProperties", StringComparison.Ordinal);
		}
		return true;
	}

	private static bool PropertyIsBindable(XamlElement element, PropertyEntry entry)
	{
		if (entry.Browsable == EditorBrowsableState.Always && !entry.IsReadOnly && element.IsDependencyProperty(entry.PropertyName))
		{
			return DataItemHelpers.IsTypeSupportedByBinding(BuiltinDataType.FromType(entry.PropertyType));
		}
		return false;
	}

	private bool CanConvertFromString(Type targetType)
	{
		if ((object)targetType == typeof(string))
		{
			return true;
		}
		bool result = false;
		Lazy<TypeConverter, ITypeConverterMetadata> lazy = TypeConverters.FirstOrDefault((Lazy<TypeConverter, ITypeConverterMetadata> i) => (object)i.Metadata.ConvertedType == targetType);
		if (lazy != null)
		{
			try
			{
				if (lazy.Value.CanConvertFrom(null, typeof(string)))
				{
					result = true;
				}
			}
			catch (NotSupportedException)
			{
				result = false;
			}
			catch (FormatException)
			{
				result = false;
			}
			catch (NullReferenceException)
			{
				result = false;
			}
		}
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "This is what the converter throws")]
	public bool CanConvertString(FrameworkElement element, string name, string value)
	{
		Type targetType = null;
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)element);
		if (!_importSatisfied)
		{
			CompositionBatch batch = new CompositionBatch();
			batch.AddPart(this);
			xamlElement.Host.CompositionContainer.Compose(batch);
			_importSatisfied = true;
		}
		bool result = false;
		IEnumerable<PropertyEntry> properties = xamlElement.Properties;
		foreach (PropertyEntry item in properties)
		{
			if (item.PropertyName == name)
			{
				targetType = item.PropertyType;
				break;
			}
		}
		if ((object)targetType == null)
		{
			return false;
		}
		if (!CanConvertFromString(targetType))
		{
			return false;
		}
		if ((object)targetType == typeof(string))
		{
			return true;
		}
		Lazy<TypeConverter, ITypeConverterMetadata> lazy = TypeConverters.FirstOrDefault((Lazy<TypeConverter, ITypeConverterMetadata> i) => (object)i.Metadata.ConvertedType == targetType);
		if (lazy != null)
		{
			TypeConverter value2 = lazy.Value;
			try
			{
				value2.ConvertFrom(null, CultureInfo.CurrentCulture, value);
				result = true;
			}
			catch (NotSupportedException)
			{
				result = false;
			}
			catch (FormatException)
			{
				result = false;
			}
			catch (NullReferenceException)
			{
				result = false;
			}
		}
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<string> PopulateControlList(Canvas parent)
	{
		int indent = 1;
		List<string> list = new List<string>();
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)parent);
		if (xamlElement != null)
		{
			list.Add(xamlElement.Name.ToString());
			PopulateControlChildren(xamlElement, list, indent);
		}
		return list;
	}

	private void PopulateControlChildren(XamlElement parent, List<string> clist, int indent)
	{
		string text = string.Empty;
		for (int i = 0; i < indent; i++)
		{
			text += "    ";
		}
		foreach (XamlElement child in parent.Children)
		{
			if (!(child is FrontPanelModelElement frontPanelModelElement) || frontPanelModelElement.GetOwnerElement() == null)
			{
				string text2 = child.Name.ToString();
				if (!string.IsNullOrEmpty(text2))
				{
					clist.Add(text + text2);
				}
				if (child.Children.Count > 0)
				{
					indent++;
					PopulateControlChildren(child, clist, indent);
				}
			}
		}
	}
}
