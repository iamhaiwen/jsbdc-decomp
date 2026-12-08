namespace EbbinghausWord.Entities;

public class BookVoiceEntity : BaseTableEntity
{
	public int BookId { get; set; }

	public string BookName { get; set; }

	public int TotalWordCount { get; set; }

	public int HasDownloadWordCount { get; set; }

	public string TotalMessage => $"已下载 {HasDownloadWordCount} ，共 {TotalWordCount} 个";

	public string IconPath
	{
		get
		{
			if (TotalWordCount != HasDownloadWordCount)
			{
				return "/Images\\voice-download.png";
			}
			return "/Images\\voice-check.png";
		}
	}

	public bool IsEnabledButton => TotalWordCount != HasDownloadWordCount;
}
