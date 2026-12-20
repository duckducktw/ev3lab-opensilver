using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.IO;
using System.Linq;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.X3.Base.View.Popup;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls;
using NationalInstruments.X3.X3VI.Design.View.Block.TerminalControls.ValueDisplay;

namespace NationalInstruments.X3.X3VI.Design.View.Block;

public abstract class PopupControlFactory<T>
{
	[ImportMany]
	public IEnumerable<Lazy<IConfigurationType<T>, IConfigurationTypeInfo>> ConfigurationTypes { get; set; }

	[Import]
	public DefinitionParser ValueDisplayDefinitionParser { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	protected abstract void SetCustomTopLeft(PopupControlAndPlacementInfo<T> popupControlAndPlacementInfo);

	protected abstract void CreateEnumSelectorIfPossible(Point point, ICreateTerminalPopup<T> creator, PopupControlAndPlacementInfo<T> popupControlAndPlacementInfo, X3Type x3Type, string definitionPath);

	public PopupControlAndPlacementInfo<T> CreatePopupControlAndPlacementInfo(ICreateTerminalPopup<T> creator, X3Type x3Type, Point point)
	{
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		string text = ((creator.BlockTerminalViewModel != null) ? creator.BlockTerminalViewModel.ConfigurationPath : null);
		PopupControlAndPlacementInfo<T> popupControlAndPlacementInfo = new PopupControlAndPlacementInfo<T>();
		SetCustomTopLeft(popupControlAndPlacementInfo);
		popupControlAndPlacementInfo.Placement = Placement.Custom;
		if (ConfigurationTypes != null)
		{
			if (string.IsNullOrEmpty(text))
			{
				text = "TextBox.custom";
			}
			if (Path.GetExtension(text).Equals(".custom", StringComparison.OrdinalIgnoreCase))
			{
				string nameWithoutExtension = Path.GetFileNameWithoutExtension(text);
				Lazy<IConfigurationType<T>, IConfigurationTypeInfo> lazy = ConfigurationTypes.Where((Lazy<IConfigurationType<T>, IConfigurationTypeInfo> t) =>
				{
					if (!t.Metadata.Identifier.Equals(nameWithoutExtension, StringComparison.OrdinalIgnoreCase))
					{
						return false;
					}
					return (!string.IsNullOrEmpty(t.Metadata.Filter) && !string.IsNullOrEmpty(creator.Filter)) ? t.Metadata.Filter.Equals(creator.Filter, StringComparison.Ordinal) : (string.IsNullOrEmpty(t.Metadata.Filter) == string.IsNullOrEmpty(creator.Filter));
				}).FirstOrDefault();
				if (lazy != null)
				{
					popupControlAndPlacementInfo.ThePopupControl = lazy.Value.Create();
					if (popupControlAndPlacementInfo.ThePopupControl is IAcceptTerminalPopupCreationInfo<T> acceptTerminalPopupCreationInfo)
					{
						acceptTerminalPopupCreationInfo.SetInfoForPopup(point, creator);
					}
					if (popupControlAndPlacementInfo.ThePopupControl is IProvideDynamicPlacementInfo provideDynamicPlacementInfo)
					{
						popupControlAndPlacementInfo.CustomLeft = provideDynamicPlacementInfo.CustomXOffset;
						popupControlAndPlacementInfo.CustomTop = provideDynamicPlacementInfo.CustomYOffset;
						popupControlAndPlacementInfo.PopupPositionAroundOrigin = provideDynamicPlacementInfo.PopupPositionAroundOrigin;
					}
					else
					{
						popupControlAndPlacementInfo.CustomLeft += lazy.Metadata.CustomLeftOffset;
						popupControlAndPlacementInfo.CustomTop += lazy.Metadata.CustomTopOffset;
						popupControlAndPlacementInfo.PopupPositionAroundOrigin = lazy.Metadata.PopupPositionAroundOrigin;
					}
				}
			}
			else
			{
				CreateEnumSelectorIfPossible(point, creator, popupControlAndPlacementInfo, x3Type, text);
			}
		}
		if (popupControlAndPlacementInfo.ThePopupControl == null)
		{
			return null;
		}
		return popupControlAndPlacementInfo;
	}
}
