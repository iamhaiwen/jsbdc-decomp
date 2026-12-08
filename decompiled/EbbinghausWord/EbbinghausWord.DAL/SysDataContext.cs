using System;
using System.Data.Linq;
using EbbinghausWord.Entities;

namespace EbbinghausWord.DAL;

public class SysDataContext : DataContext
{
	public static string DBConnectionString = "Data Source=isostore:/Sys.sdf;Case Sensitive = true;Max Database Size=256;";

	public Table<TableUserWordEntity> TableUserWordEntities;

	public Table<TableVoiceEntity> TableVoiceEntities;

	public SysDataContext()
		: base(DBConnectionString)
	{
	}

	public static void CreateDb()
	{
		SysDataContext sysDataContext = new SysDataContext();
		try
		{
			if (!((DataContext)sysDataContext).DatabaseExists())
			{
				((DataContext)sysDataContext).CreateDatabase();
			}
		}
		finally
		{
			((IDisposable)sysDataContext)?.Dispose();
		}
	}
}
