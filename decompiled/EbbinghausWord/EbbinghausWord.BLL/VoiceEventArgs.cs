using System;
using System.IO;

namespace EbbinghausWord.BLL;

public class VoiceEventArgs : EventArgs
{
	public Stream VoiceFileStream { get; set; }
}
