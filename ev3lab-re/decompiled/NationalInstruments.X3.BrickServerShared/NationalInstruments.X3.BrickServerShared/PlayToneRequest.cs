namespace NationalInstruments.X3.BrickServerShared;

public class PlayToneRequest : BrickServerRequest
{
	public int Tone { get; set; }

	public int Duration { get; set; }
}
