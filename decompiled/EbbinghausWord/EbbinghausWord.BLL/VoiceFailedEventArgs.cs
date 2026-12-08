using System;

namespace EbbinghausWord.BLL;

public class VoiceFailedEventArgs : EventArgs
{
	public string ErrorWord { get; set; }
}
