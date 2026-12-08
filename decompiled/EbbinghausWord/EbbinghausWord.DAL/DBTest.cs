using System;
using System.Data.Linq;
using EbbinghausWord.Common;

namespace EbbinghausWord.DAL;

public static class DBTest
{
	public static void CreateSysDb()
	{
		SysDataContext sysDataContext = new SysDataContext();
		try
		{
			if (!((DataContext)sysDataContext).DatabaseExists())
			{
				ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
				((DataContext)sysDataContext).CreateDatabase();
				executeTimer.Show("CreateDatabase");
				CreateDictionaryTable(sysDataContext);
				executeTimer.Show("CreateDictionaryTable");
				CreateBookWordTable(sysDataContext);
				executeTimer.Show("CreateBookWordTable");
				CreateUserWord(sysDataContext);
				executeTimer.Show("CreateUserWord");
			}
		}
		finally
		{
			((IDisposable)sysDataContext)?.Dispose();
		}
	}

	private static void CreateBookWordTable(SysDataContext db)
	{
	}

	private static void CreateDictionaryTable(SysDataContext db)
	{
	}

	public static void CreateUserWord(SysDataContext db)
	{
	}
}
