using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace NationalInstruments.SourceModel.Modeling;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT007:InternalTypesAreInInternalNamespace", Justification = "TODO")]
internal sealed class TypeFilteredCollectionDebugView<TFilteredElementType, TUnfilteredElementType> where TFilteredElementType : TUnfilteredElementType
{
	private TypeFilteredCollection<TFilteredElementType, TUnfilteredElementType> _collection;

	[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
	public TFilteredElementType[] Items
	{
		get
		{
			TFilteredElementType[] array = new TFilteredElementType[_collection.Count];
			_collection.CopyTo(array, 0);
			return array;
		}
	}

	public TypeFilteredCollectionDebugView(TypeFilteredCollection<TFilteredElementType, TUnfilteredElementType> collection)
	{
		_collection = collection;
	}
}
