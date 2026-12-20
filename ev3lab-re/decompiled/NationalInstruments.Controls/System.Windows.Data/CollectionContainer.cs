using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace System.Windows.Data;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal sealed class CollectionContainer : DependencyObject
{
	public static readonly DependencyProperty CollectionProperty;

	public IEnumerable Collection
	{
		get
		{
			return (IEnumerable)((DependencyObject)this).GetValue(CollectionProperty);
		}
		set
		{
			((DependencyObject)this).SetValue(CollectionProperty, (object)value);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1810:InitializeReferenceTypeStaticFieldsInline", Justification = "AUTOGEN: Initializes static members.")]
	static CollectionContainer()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		CollectionProperty = DependencyProperty.Register("Collection", typeof(IEnumerable), typeof(CollectionContainer), new PropertyMetadata((object)null));
	}
}
