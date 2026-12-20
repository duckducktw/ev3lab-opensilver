using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NationalInstruments.X3.Localization;

[CompilerGenerated]
[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
public class GeneralDialogs
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static ResourceManager ResourceManager
	{
		get
		{
			if (object.ReferenceEquals(resourceMan, null))
			{
				ResourceManager resourceManager = new ResourceManager("NationalInstruments.X3.Localization.GeneralDialogs", typeof(GeneralDialogs).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	public static string AboutTitle => ResourceManager.GetString("AboutTitle", resourceCulture);

	public static string BlockImportInstalledBlockListLabel => ResourceManager.GetString("BlockImportInstalledBlockListLabel", resourceCulture);

	public static string BlockImportLoadFrom => ResourceManager.GetString("BlockImportLoadFrom", resourceCulture);

	public static string BlockImportNameListHeader => ResourceManager.GetString("BlockImportNameListHeader", resourceCulture);

	public static string BlockImportSelectBlocksLabel => ResourceManager.GetString("BlockImportSelectBlocksLabel", resourceCulture);

	public static string BlockImportStateExportCompletedWithErrors => ResourceManager.GetString("BlockImportStateExportCompletedWithErrors", resourceCulture);

	public static string BlockImportStateExporting => ResourceManager.GetString("BlockImportStateExporting", resourceCulture);

	public static string BlockImportStateExportSuccessful => ResourceManager.GetString("BlockImportStateExportSuccessful", resourceCulture);

	public static string BlockImportStateIdle => ResourceManager.GetString("BlockImportStateIdle", resourceCulture);

	public static string BlockImportStateImportCompletedWithErrors => ResourceManager.GetString("BlockImportStateImportCompletedWithErrors", resourceCulture);

	public static string BlockImportStateImporting => ResourceManager.GetString("BlockImportStateImporting", resourceCulture);

	public static string BlockImportStateImportSuccessful => ResourceManager.GetString("BlockImportStateImportSuccessful", resourceCulture);

	public static string BlockImportStateSearchComplete => ResourceManager.GetString("BlockImportStateSearchComplete", resourceCulture);

	public static string BlockImportStatusLabel => ResourceManager.GetString("BlockImportStatusLabel", resourceCulture);

	public static string BlockImportTabImport => ResourceManager.GetString("BlockImportTabImport", resourceCulture);

	public static string BlockImportTabManage => ResourceManager.GetString("BlockImportTabManage", resourceCulture);

	public static string BlockImportTitle => ResourceManager.GetString("BlockImportTitle", resourceCulture);

	public static string BlockImportUnknownVersion => ResourceManager.GetString("BlockImportUnknownVersion", resourceCulture);

	public static string BlockImportVersionListHeader => ResourceManager.GetString("BlockImportVersionListHeader", resourceCulture);

	public static string BluetoothPasskeyDetailedText => ResourceManager.GetString("BluetoothPasskeyDetailedText", resourceCulture);

	public static string BluetoothPasskeyLabel => ResourceManager.GetString("BluetoothPasskeyLabel", resourceCulture);

	public static string BluetoothPasskeySimpleText => ResourceManager.GetString("BluetoothPasskeySimpleText", resourceCulture);

	public static string BluetoothPasskeyTitle => ResourceManager.GetString("BluetoothPasskeyTitle", resourceCulture);

	public static string CalibrateButtonText => ResourceManager.GetString("CalibrateButtonText", resourceCulture);

	public static string CalibrateSensorCurrentLabel => ResourceManager.GetString("CalibrateSensorCurrentLabel", resourceCulture);

	public static string CalibrateSensorExplination => ResourceManager.GetString("CalibrateSensorExplination", resourceCulture);

	public static string CalibrateSensorListDefaultHeader => ResourceManager.GetString("CalibrateSensorListDefaultHeader", resourceCulture);

	public static string CalibrateSensorListMaxHeader => ResourceManager.GetString("CalibrateSensorListMaxHeader", resourceCulture);

	public static string CalibrateSensorListMinHeader => ResourceManager.GetString("CalibrateSensorListMinHeader", resourceCulture);

	public static string CalibrateSensorListPortHeader => ResourceManager.GetString("CalibrateSensorListPortHeader", resourceCulture);

	public static string CalibrateSensorListSensorTypeHeader => ResourceManager.GetString("CalibrateSensorListSensorTypeHeader", resourceCulture);

	public static string CalibrateSensorTitle => ResourceManager.GetString("CalibrateSensorTitle", resourceCulture);

	public static string ChangeEffectiveOnEditorRestart => ResourceManager.GetString("ChangeEffectiveOnEditorRestart", resourceCulture);

	public static string ContextHelpTitle => ResourceManager.GetString("ContextHelpTitle", resourceCulture);

	public static string DatasetRemoveValuesFromLabel => ResourceManager.GetString("DatasetRemoveValuesFromLabel", resourceCulture);

	public static string DatasetRemoveValuesTitle => ResourceManager.GetString("DatasetRemoveValuesTitle", resourceCulture);

	public static string DatasetRemoveValuesToLabel => ResourceManager.GetString("DatasetRemoveValuesToLabel", resourceCulture);

	public static string DownloadAsAppAppNameWatermark => ResourceManager.GetString("DownloadAsAppAppNameWatermark", resourceCulture);

	public static string EV3ColorSensor => ResourceManager.GetString("EV3ColorSensor", resourceCulture);

	public static string LanguageChangeDialogText => ResourceManager.GetString("LanguageChangeDialogText", resourceCulture);

	public static string NXTLightSensor => ResourceManager.GetString("NXTLightSensor", resourceCulture);

	public static string NXTSoundSensor => ResourceManager.GetString("NXTSoundSensor", resourceCulture);

	public static string TooltipBrickName => ResourceManager.GetString("TooltipBrickName", resourceCulture);

	public static string TooltipLogFilePreview => ResourceManager.GetString("TooltipLogFilePreview", resourceCulture);

	public static string TooltipRefresh => ResourceManager.GetString("TooltipRefresh", resourceCulture);

	public static string VariableDialogTitle => ResourceManager.GetString("VariableDialogTitle", resourceCulture);

	public static string VariableNameWatermark => ResourceManager.GetString("VariableNameWatermark", resourceCulture);

	public static string VariableTypeBoolean => ResourceManager.GetString("VariableTypeBoolean", resourceCulture);

	public static string VariableTypeBooleanArray => ResourceManager.GetString("VariableTypeBooleanArray", resourceCulture);

	public static string VariableTypeNumeric => ResourceManager.GetString("VariableTypeNumeric", resourceCulture);

	public static string VariableTypeNumericArray => ResourceManager.GetString("VariableTypeNumericArray", resourceCulture);

	public static string VariableTypeText => ResourceManager.GetString("VariableTypeText", resourceCulture);

	public static string WirelessDialogAddButton => ResourceManager.GetString("WirelessDialogAddButton", resourceCulture);

	public static string WirelessDialogChooseNetworkTitle => ResourceManager.GetString("WirelessDialogChooseNetworkTitle", resourceCulture);

	public static string WirelessDialogConnectButton => ResourceManager.GetString("WirelessDialogConnectButton", resourceCulture);

	public static string WirelessDialogDeleteNetworkMessage => ResourceManager.GetString("WirelessDialogDeleteNetworkMessage", resourceCulture);

	public static string WirelessDialogEditButton => ResourceManager.GetString("WirelessDialogEditButton", resourceCulture);

	public static string WirelessDialogEncryptionLabel => ResourceManager.GetString("WirelessDialogEncryptionLabel", resourceCulture);

	public static string WirelessDialogEncryptionNone => ResourceManager.GetString("WirelessDialogEncryptionNone", resourceCulture);

	public static string WirelessDialogEncryptionWPA2 => ResourceManager.GetString("WirelessDialogEncryptionWPA2", resourceCulture);

	public static string WirelessDialogInvalidPasswordMessage => ResourceManager.GetString("WirelessDialogInvalidPasswordMessage", resourceCulture);

	public static string WirelessDialogNetworkNameLabel => ResourceManager.GetString("WirelessDialogNetworkNameLabel", resourceCulture);

	public static string WirelessDialogPasswordLabel => ResourceManager.GetString("WirelessDialogPasswordLabel", resourceCulture);

	public static string WirelessDialogRemoveButton => ResourceManager.GetString("WirelessDialogRemoveButton", resourceCulture);

	public static string WirelessDialogTitle => ResourceManager.GetString("WirelessDialogTitle", resourceCulture);

	public static string WirelessNameWatermark => ResourceManager.GetString("WirelessNameWatermark", resourceCulture);

	public static string WirelessSSIDHeader => ResourceManager.GetString("WirelessSSIDHeader", resourceCulture);

	public static string WirelessStateAvailable => ResourceManager.GetString("WirelessStateAvailable", resourceCulture);

	public static string WirelessStateConnected => ResourceManager.GetString("WirelessStateConnected", resourceCulture);

	public static string WirelessStateUnavailable => ResourceManager.GetString("WirelessStateUnavailable", resourceCulture);

	public static string WirelessStatusHeader => ResourceManager.GetString("WirelessStatusHeader", resourceCulture);

	internal GeneralDialogs()
	{
	}
}
