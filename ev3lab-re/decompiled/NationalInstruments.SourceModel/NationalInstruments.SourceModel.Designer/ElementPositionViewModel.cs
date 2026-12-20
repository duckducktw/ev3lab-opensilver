using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Animation;
using NationalInstruments.SourceModel.Modeling;

namespace NationalInstruments.SourceModel.Designer;

public class ElementPositionViewModel : ElementViewModel
{
	private double _lastTopValue;

	private double _lastLeftValue;

	private TranslateTransform _positionTransform;

	public virtual double Left
	{
		get
		{
			if (IsSingleViewModel)
			{
				return ((IViewElement)Element).Left;
			}
			return ConvertToDefault((double?)GetProperty((IViewElement viewElement) => viewElement.Left));
		}
	}

	public virtual double Top
	{
		get
		{
			if (IsSingleViewModel)
			{
				return ((IViewElement)Element).Top;
			}
			return ConvertToDefault((double?)GetProperty((IViewElement viewElement) => viewElement.Top));
		}
	}

	public virtual double EffectiveLeft => _lastLeftValue;

	public virtual double EffectiveTop => _lastTopValue;

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public ElementPositionViewModel(Element viewElement)
		: base(viewElement)
	{
		_lastLeftValue = Left;
		_lastTopValue = Top;
	}

	[SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors", Justification = "TODO")]
	public ElementPositionViewModel(IEnumerable<Element> elements)
		: base(elements)
	{
		_lastLeftValue = Left;
		_lastTopValue = Top;
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public override void BindToView(FrameworkElement visual)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		bool flag = visual == Visual;
		base.BindToView(visual);
		if (_positionTransform == null)
		{
			_positionTransform = new TranslateTransform();
			_positionTransform.X = 0.0;
			_positionTransform.Y = 0.0;
			((PresentationFrameworkCollection<Transform>)(object)VisualTransforms.Children).Add((Transform)(object)_positionTransform);
		}
		if (!flag)
		{
			Binding val = new Binding("EffectiveLeft");
			val.Source = this;
			visual.SetBinding(OffsetCanvas.LeftProperty, val);
			Binding val2 = new Binding("EffectiveTop");
			val2.Source = this;
			visual.SetBinding(OffsetCanvas.TopProperty, val2);
			_positionTransform.X = 0.0;
			_positionTransform.Y = 0.0;
			_lastLeftValue = Left;
			_lastTopValue = Top;
		}
		NotifyPropertyChanged("EffectiveLeft");
		NotifyPropertyChanged("EffectiveTop");
	}

	protected override void Rebind(Element oldElement, Element newElement)
	{
		base.Rebind(oldElement, newElement);
		NotifyLeftChanged(finalizingPosition: true);
		NotifyTopChanged(finalizingPosition: true);
	}

	protected override void ViewElementPropertyChanged(object sender, string propertyName)
	{
		base.ViewElementPropertyChanged(sender, propertyName);
		if (propertyName == "Left")
		{
			if (InUserModification)
			{
				NeedUserModificationComplete();
			}
			else
			{
				NotifyLeftChanged(finalizingPosition: false);
			}
		}
		else if (propertyName == "Top")
		{
			if (InUserModification)
			{
				NeedUserModificationComplete();
			}
			else
			{
				NotifyTopChanged(finalizingPosition: false);
			}
		}
	}

	protected override void UserModificationComplete()
	{
		base.UserModificationComplete();
		NotifyLeftChanged(finalizingPosition: false);
		NotifyTopChanged(finalizingPosition: false);
	}

	protected override void OutermostTransactionComplete()
	{
		base.OutermostTransactionComplete();
		if (!IsAnimatingPropertyChanges)
		{
			FinalizePosition();
		}
	}

	protected override void AtomicAnimationComplete(object sender, EventArgs e)
	{
		base.AtomicAnimationComplete(sender, e);
		FinalizePosition();
	}

	private void FinalizePosition()
	{
		if (_positionTransform != null)
		{
			_positionTransform.X = 0.0;
			_positionTransform.Y = 0.0;
		}
		NotifyLeftChanged(finalizingPosition: true);
		NotifyTopChanged(finalizingPosition: true);
	}

	protected virtual double SilverlightHackNudge()
	{
		return 0.0;
	}

	protected void NotifyLeftChanged(bool finalizingPosition)
	{
		if (!finalizingPosition && AnimatePropertyChanges)
		{
			Timeline animation = DocumentEditor.CreateDoubleAnimation(this, (DependencyObject)(object)_positionTransform, "X", _positionTransform.X, Left - _lastLeftValue + SilverlightHackNudge());
			AddToAtomicAnimation(animation);
		}
		else if (_positionTransform != null && TransactionManager.IsTransacting && TransactionManager.InAtomicActionOrNotification)
		{
			_positionTransform.X = Left - _lastLeftValue + SilverlightHackNudge();
		}
		else if (_lastLeftValue != Left)
		{
			_lastLeftValue = Left;
			NotifyPropertyChanged("Left");
			NotifyPropertyChanged("EffectiveLeft");
		}
	}

	protected void NotifyTopChanged(bool finalizingPosition)
	{
		if (!finalizingPosition && AnimatePropertyChanges)
		{
			Timeline animation = DocumentEditor.CreateDoubleAnimation(this, (DependencyObject)(object)_positionTransform, "Y", _positionTransform.Y, Top - _lastTopValue);
			AddToAtomicAnimation(animation);
		}
		else if (_positionTransform != null && TransactionManager.IsTransacting && TransactionManager.InAtomicActionOrNotification)
		{
			_positionTransform.Y = Top - _lastTopValue;
		}
		else if (_lastTopValue != Top)
		{
			_lastTopValue = Top;
			NotifyPropertyChanged("Top");
			NotifyPropertyChanged("EffectiveTop");
		}
	}
}
