namespace NationalInstruments.Data.Descriptors;

public interface IOpDigitPosition<TData> : IDataTypeDescriptor<TData>
{
	int GetLargestIntegralDigitPosition(TData value);

	int GetLargestFractionalDigitPosition(TData value);
}
