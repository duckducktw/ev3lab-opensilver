using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Design;

public partial class EventPropertyDialog : BaseWindow
{
	private FrameworkElement _referencedElement;



	public bool DialogOK { get; set; }

	public EventPropertyDialog(EventInfo eventInfo, FrameworkElement referencedElement)
	{
		InitializeComponent();
		_eventInfoProps.UpdateEventInfo(eventInfo);
		_referencedElement = referencedElement;
		if (_referencedElement != null)
		{
			PanelEventHelpers panelEventHelpers = new PanelEventHelpers();
			_eventInfoProps.EventInfo.TopLevelCanvas = panelEventHelpers.FindFrontPanelCanvas(_referencedElement);
			List<string> propertyNameList = panelEventHelpers.PopulatePropertyNameList((DependencyObject)(object)_referencedElement, null, mustConvertFromString: false);
			_eventInfoProps.UpdatePropertyNameList(propertyNameList);
		}
	}

	private void OnOK(object sender, RoutedEventArgs e)
	{
		HandleOK(NIMessageBoxModes.Standard);
	}

	internal void HandleOK(NIMessageBoxModes messageBoxMode)
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		NIMessageBox.Mode = messageBoxMode;
		EventInfo ev = GetNewEventInfo();
		if (ev.EventActionType == EventInfoActionType.RunAnimation && string.IsNullOrEmpty(ev.EventAnimationActionInfo.AnimationName))
		{
			NIMessageBox.Show((string)((FrameworkElement)this).Resources[(object)"AnimationNameError"], (string)((FrameworkElement)this).Resources[(object)"ErrorBoxTitle"], (MessageBoxButton)0);
		}
		else if (ev.EventActionType == EventInfoActionType.SetPropertyValue)
		{
			if (string.IsNullOrEmpty(ev.EventSetPropertyActionInfo.PropertyValue))
			{
				NIMessageBox.Show((string)((FrameworkElement)this).Resources[(object)"PropertyValueError"], (string)((FrameworkElement)this).Resources[(object)"ErrorBoxTitle"], (MessageBoxButton)0);
				return;
			}
			if (string.IsNullOrEmpty(ev.EventSetPropertyActionInfo.PropertyName))
			{
				NIMessageBox.Show((string)((FrameworkElement)this).Resources[(object)"PropertyNameError"], (string)((FrameworkElement)this).Resources[(object)"ErrorBoxTitle"], (MessageBoxButton)0);
				return;
			}
			if (ev.EventSetPropertyActionInfo.IsConstant)
			{
				FrameworkElement val = null;
				XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_referencedElement);
				if (ev.EventSetPropertyActionInfo.ControlName == xamlElement.Name.ToString())
				{
					val = _referencedElement;
				}
				else
				{
					PanelEventHelpers panelEventHelpers = new PanelEventHelpers();
					FrameworkElement visualElement = (FrameworkElement)(object)panelEventHelpers.FindFrontPanelCanvas(_referencedElement);
					XamlElement xamlElement2 = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)visualElement);
					FrameworkElementModel frameworkElementModel = xamlElement2.GetDescendantsDepthFirst(null).OfType<FrameworkElementModel>().FirstOrDefault((FrameworkElementModel x) => x.XamlName == ev.EventSetPropertyActionInfo.ControlName);
					if (string.CompareOrdinal(ev.EventSetPropertyActionInfo.ControlName, xamlElement2.Name.ToString()) == 0)
					{
						frameworkElementModel = (FrameworkElementModel)xamlElement2;
					}
					if (frameworkElementModel != null)
					{
						DesignerEditControl activeDesigner = DesignerEditControl.GetActiveDesigner(frameworkElementModel.Host);
						FrameworkElement reference = activeDesigner.TryGetVisualForModel(frameworkElementModel);
						object obj = frameworkElementModel.ProxiedObjectFromReference(reference);
						val = (FrameworkElement)((obj is FrameworkElement) ? obj : null);
					}
				}
				if (val != null && !ev.PanelEventHelpers.CanConvertString(val, ev.EventSetPropertyActionInfo.PropertyName, ev.EventSetPropertyActionInfo.PropertyValue))
				{
					NIMessageBox.Show((string)((FrameworkElement)this).Resources[(object)"PropertyValueConversionError"], (string)((FrameworkElement)this).Resources[(object)"ErrorBoxTitle"], (MessageBoxButton)0);
					return;
				}
			}
			DialogOK = true;
			Close();
		}
		else
		{
			string errorMessageReturn;
			switch (FrontPanelRunTimeSupport.CheckScript(ev.EventScriptActionInfo, out errorMessageReturn))
			{
			case ScriptErrors.ScriptError:
				NIMessageBox.Show(errorMessageReturn, (string)((FrameworkElement)this).Resources[(object)"ScriptErrorBoxTitle"], (MessageBoxButton)0);
				break;
			case ScriptErrors.NoError:
				DialogOK = true;
				Close();
				break;
			}
		}
	}

	private void OnCancel(object sender, RoutedEventArgs e)
	{
		DialogOK = false;
		Close();
	}

	public EventInfo GetNewEventInfo()
	{
		return _eventInfoProps.EventInfo;
	}

}
