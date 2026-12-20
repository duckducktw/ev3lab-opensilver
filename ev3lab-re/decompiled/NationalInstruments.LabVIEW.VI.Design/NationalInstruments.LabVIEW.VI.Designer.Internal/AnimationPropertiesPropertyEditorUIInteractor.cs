using System.Collections.Generic;
using System.Windows;
using System.Windows.Media.Animation;
using NationalInstruments.LabVIEW.FrontPanelRuntime;
using NationalInstruments.SourceModel.Designer;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Modeling.Proxy;

namespace NationalInstruments.LabVIEW.VI.Designer.Internal;

internal class AnimationPropertiesPropertyEditorUIInteractor
{
	private IAnimationPropertiesPropertyUIInteractorTarget _parent;

	public AnimationPropertiesPropertyEditorUIInteractor(IAnimationPropertiesPropertyUIInteractorTarget parent)
	{
		_parent = parent;
	}

	public void AddClick()
	{
		int num = 1;
		string text = "Animation";
		if (_parent.AnimationProperties != null && _parent.AnimationProperties.Animations.Count > 0)
		{
			bool flag = true;
			while (flag)
			{
				flag = false;
				for (int i = 0; i < _parent.AnimationProperties.Animations.Count; i++)
				{
					if (_parent.AnimationProperties.Animations[i].Name == text + num)
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					num++;
				}
			}
		}
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_parent.SelectedItem);
		List<GenericAnimation> list = _parent.CreateCollectionForEditing(_parent.AnimationProperties);
		GenericAnimation genericAnimation = new GenericAnimation(_parent.SelectedItem);
		genericAnimation.Name = text + num;
		genericAnimation.IsExpanded = true;
		Storyboard.SetTargetName((Timeline)(object)genericAnimation.Storyboard, xamlElement.XamlName);
		list.Add(genericAnimation);
		using IActiveTransaction activeTransaction = xamlElement.TransactionManager.BeginTransaction("Add animation and update property pane", TransactionPurpose.User);
		using (IActiveTransaction activeTransaction2 = xamlElement.TransactionManager.BeginTransaction("Add animation", TransactionPurpose.User))
		{
			_parent.AddAnimation(genericAnimation);
			activeTransaction2.Commit();
		}
		AnimationsContainer animationsContainer = new AnimationsContainer();
		animationsContainer.Animations = list;
		_parent.AnimationProperties = animationsContainer;
		activeTransaction.Commit();
	}

	public void DeleteClick(GenericAnimation animation)
	{
		List<GenericAnimation> list = _parent.CreateCollectionForEditing(_parent.AnimationProperties);
		int num = 0;
		foreach (GenericAnimation item in list)
		{
			if (string.CompareOrdinal(item.Name, animation.Name) != 0)
			{
				num++;
				continue;
			}
			break;
		}
		list.RemoveAt(num);
		XamlElement xamlElement = (XamlElement)DesignerNodeHelpers.GetModelForVisual((DependencyObject)(object)_parent.SelectedItem);
		using IActiveTransaction activeTransaction = xamlElement.TransactionManager.BeginTransaction("Remove animation", TransactionPurpose.User);
		using (IActiveTransaction activeTransaction2 = xamlElement.TransactionManager.BeginTransaction("Remove animation", TransactionPurpose.User))
		{
			_parent.RemoveAnimation(animation);
			activeTransaction2.Commit();
		}
		AnimationsContainer animationsContainer = new AnimationsContainer();
		animationsContainer.Animations = list;
		_parent.AnimationProperties = animationsContainer;
		activeTransaction.Commit();
	}
}
