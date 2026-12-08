using System;

namespace EbbinghausWord.BLL;

public class MuliDownloadPercentageEventArgs : EventArgs
{
	public int HaveDownloadCount { get; set; }

	public int TotalCount { get; set; }
}
