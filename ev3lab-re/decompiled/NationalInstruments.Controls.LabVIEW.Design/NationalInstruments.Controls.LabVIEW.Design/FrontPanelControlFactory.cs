using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Linq;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.LabVIEW.VI.Design;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.DataTypes;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.Controls.LabVIEW.Design;

[Export(typeof(ICreateControls))]
[PartCreationPolicy(CreationPolicy.NonShared)]
public class FrontPanelControlFactory : ICreateControls
{
	[Import]
	public ICompositionHost Host { get; set; }

	public IEnumerable<PaletteElementLeaf> GetControlsForTerminal(Terminal terminal, bool indicator)
	{
		return GetControlsForType(terminal.DataType, indicator);
	}

	private PaletteElementLeaf GetPaletteElementForType(string uniqueID, IDataType type)
	{
		DesignerPaletteBase frontPanelPalette = VIXamlDocumentEditControl.GetFrontPanelPalette(Host);
		PaletteElementLeaf paletteElementLeaf = frontPanelPalette.GetPaletteElement(uniqueID) as PaletteElementLeaf;
		if ((string.Equals(uniqueID, "NumericTextControl", StringComparison.CurrentCulture) || string.Equals(uniqueID, "NumericTextIndicator", StringComparison.CurrentCulture)) && type.TypeCode != BuiltinDataType.Double.TypeCode)
		{
			PaletteElementLeaf paletteElementLeaf2 = paletteElementLeaf;
			string newValue = type.TypeCode switch
			{
				TypeCode.Single => "SingleNumericTextBox", 
				TypeCode.Int16 => "Int16NumericTextBox", 
				TypeCode.Int32 => "Int32NumericTextBox", 
				TypeCode.Int64 => "Int64NumericTextBox", 
				TypeCode.UInt16 => "UInt16NumericTextBox", 
				TypeCode.UInt32 => "UInt32NumericTextBox", 
				TypeCode.UInt64 => "UInt64NumericTextBox", 
				TypeCode.Byte => "UInt8NumericTextBox", 
				TypeCode.SByte => "Int8NumericTextBox", 
				_ => "DoubleNumericTextBox", 
			};
			string target = paletteElementLeaf2.Target.Replace("DoubleNumericTextBox", newValue);
			paletteElementLeaf = new PaletteElementLeaf(paletteElementLeaf2.Display, paletteElementLeaf2.ImagePath.ToString(), paletteElementLeaf2.ToolTip, target, paletteElementLeaf2.UniqueId + type.TypeCode, paletteElementLeaf2.Weight);
		}
		return paletteElementLeaf;
	}

	public IEnumerable<PaletteElementLeaf> GetControlsForType(IDataType type, bool indicator)
	{
		List<PaletteElementLeaf> list = new List<PaletteElementLeaf>();
		string frontPanelControlFromType = GetFrontPanelControlFromType(type, indicator);
		if (!string.IsNullOrEmpty(frontPanelControlFromType))
		{
			PaletteElementLeaf paletteElementForType = GetPaletteElementForType(frontPanelControlFromType, type);
			if (paletteElementForType == null)
			{
				throw new InvalidOperationException("Could not get palette element for given uniqueID and type: " + frontPanelControlFromType + " " + type.ToString());
			}
			list.Add(paletteElementForType);
		}
		return list;
	}

	public XamlElement CreateXamlElement(PaletteElementLeaf element, IDataType type, bool indicator, Element mergeLocation)
	{
		if (element == null || type == null || mergeLocation == null)
		{
			throw new ArgumentException("Argument must be non-null.");
		}
		MergeScript script = MergeScript.FromString(element.Target, Host);
		MergeScriptResolver mergeScriptResolver = new MergeScriptResolver(script, Host);
		IActiveTransaction activeTransaction = mergeLocation.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User);
		MergeResult mergeResult = mergeScriptResolver.Merge(mergeLocation);
		activeTransaction.Commit();
		XamlElement xamlElement = mergeResult.ElementsAdded.OfType<XamlElement>().FirstOrDefault();
		if (xamlElement != null)
		{
			InitializeCreatedXamlElement(xamlElement, type, indicator);
		}
		return xamlElement;
	}

	private void InitializeCreatedXamlElement(XamlElement proxy, IDataType type, bool indicator)
	{
		if (type.IsArray)
		{
			IActiveTransaction activeTransaction = null;
			string frontPanelControlFromType = GetFrontPanelControlFromType(type.GetElementType(), indicator);
			if (!string.IsNullOrEmpty(frontPanelControlFromType))
			{
				activeTransaction = proxy.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser);
				IDataType elementType = type.GetElementType();
				FrontPanel firstAncestorOfType = proxy.GetFirstAncestorOfType<FrontPanel>();
				XamlElement xamlElement = CreateFrontPanelControlFromID(frontPanelControlFromType, elementType, firstAncestorOfType);
				activeTransaction.Commit();
				InitializeCreatedXamlElement(xamlElement, type.GetElementType(), indicator);
				activeTransaction = proxy.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser);
				DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(Host);
				MovementHelper context = new MovementHelper(activeDesigner);
				ReparentingInformation reparentingInformation = new ReparentingInformation((Element)xamlElement, context);
				(proxy as IDesignerParent).AddChildren(new ReparentingInformation[1] { reparentingInformation });
				(proxy as IDesignerParent).FinishPlacement(new ReparentingInformation[1] { reparentingInformation });
				activeTransaction.Commit();
			}
			activeTransaction = proxy.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser);
			proxy.SetValueProperty(new PropertyIdentifier("ArrayRank"), type.GetArrayRank());
			activeTransaction.Commit();
		}
	}

	private XamlElement CreateFrontPanelControlFromID(string uniqueID, IDataType type, Element mergeLocation)
	{
		PaletteElementLeaf paletteElementForType = GetPaletteElementForType(uniqueID, type);
		string text = ((paletteElementForType != null) ? paletteElementForType.Target : string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			throw new InvalidOperationException("Failed to load front panel object from uniqueID and type: " + uniqueID + " " + type.ToString());
		}
		MergeScript script = MergeScript.FromString(text, Host);
		MergeScriptResolver mergeScriptResolver = new MergeScriptResolver(script, Host);
		MergeResult mergeResult = mergeScriptResolver.Merge(mergeLocation);
		XamlElement xamlElement = mergeResult.ElementsAdded.OfType<XamlElement>().FirstOrDefault();
		if (xamlElement == null)
		{
			throw new InvalidOperationException("Failure merging item:" + uniqueID);
		}
		return xamlElement;
	}

	private string GetFrontPanelControlFromType(IDataType sourceType, bool indicator)
	{
		string result = string.Empty;
		if (sourceType.IsArray && !string.IsNullOrEmpty(GetFrontPanelControlFromType(sourceType.GetElementType(), indicator)))
		{
			result = "ArrayControl";
		}
		else if (!indicator)
		{
			if (sourceType == BuiltinDataType.Boolean)
			{
				result = "BoolCtrl5";
			}
			else if (sourceType == BuiltinDataType.String)
			{
				result = "StringCtrl";
			}
			else if (sourceType.IsNumeric())
			{
				result = "NumericTextControl";
			}
		}
		else if (sourceType == BuiltinDataType.Boolean)
		{
			result = "BoolCtrl";
		}
		else if (sourceType == BuiltinDataType.String)
		{
			result = "StringInd";
		}
		else if (sourceType.IsNumeric())
		{
			result = "NumericTextIndicator";
		}
		return result;
	}
}
