namespace EbbinghausWord.BLL;

public class BackupManager
{
	public static void BackupWorkbook()
	{
		WordBookManager.WordBook.SaveUserWordBookFile(SystemConfig.BackupFileName);
	}

	public static void ResotreWorkbook()
	{
		WordBookManager.WordBook = StoreManager.OpenFile(SystemConfig.BackupFileName);
		StoreManager.SaveUserWordbook();
		WordBookManager.IsNeedReflesh = true;
	}

	public static bool IsExistBackup()
	{
		return StoreManager.IsFileExist(SystemConfig.BackupFileName);
	}

	public static string GetBackupDate()
	{
		if (!IsExistBackup())
		{
			return "(无)";
		}
		return StoreManager.GetFileLastWriteTime(SystemConfig.BackupFileName).ToString("yyyy-MM-dd HH:mm:ss");
	}
}
