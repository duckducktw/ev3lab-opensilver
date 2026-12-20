namespace NationalInstruments.X3.BrickServerShared;

public class GetStorageInfoResponse : BrickServerResponse
{
	public int FlashFreeKB { get; set; }

	public int FlashTotalKB { get; set; }

	public int SDCardFreeKB { get; set; }

	public int SDCardTotalKB { get; set; }
}
