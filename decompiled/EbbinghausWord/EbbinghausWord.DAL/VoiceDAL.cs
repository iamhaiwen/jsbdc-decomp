using System.Collections.Generic;
using System.Data.Linq;
using System.Linq;
using EbbinghausWord.Common;
using EbbinghausWord.Entities;

namespace EbbinghausWord.DAL;

public class VoiceDAL
{
	private static SysDataContext _sysDb = new SysDataContext();

	public void AddVoice(TableVoiceEntity tableVoiceEntity)
	{
		_sysDb.TableVoiceEntities.InsertOnSubmit(tableVoiceEntity);
		((DataContext)_sysDb).SubmitChanges();
	}

	public byte[] GetVoiceStream(string english)
	{
		return ((IQueryable<TableVoiceEntity>)_sysDb.TableVoiceEntities).First((TableVoiceEntity x) => x.English == english).Voice;
	}

	public bool IsVoiceExist(string english)
	{
		ExecuteTimer executeTimer = new ExecuteTimer(isOpen: false);
		bool result = ((IQueryable<TableVoiceEntity>)_sysDb.TableVoiceEntities).Count((TableVoiceEntity x) => x.English == english) != 0;
		executeTimer.Show("tmpIsVoiceExist");
		return result;
	}

	public void DeleteVoice(string english)
	{
		TableVoiceEntity tableVoiceEntity = ((IQueryable<TableVoiceEntity>)_sysDb.TableVoiceEntities).First((TableVoiceEntity x) => x.English == english);
		_sysDb.TableVoiceEntities.DeleteOnSubmit(tableVoiceEntity);
		((DataContext)_sysDb).SubmitChanges();
	}

	public List<string> GetEnglishForDownloadByBookId(int bookId)
	{
		List<string> list = null;
		List<string> list2 = null;
		list2 = (from x in BookDAL.GetAllBookWords()
			where x.BookId == bookId
			select x.English).ToList();
		list = ((IQueryable<TableVoiceEntity>)_sysDb.TableVoiceEntities).Select((TableVoiceEntity x) => x.English).ToList();
		return (from x in list2
			join x in list on x equals x into y
			select new
			{
				English = x,
				Count = y.Count()
			} into x
			where x.Count == 0
			select x.English).ToList();
	}

	public List<string> GetAllDownloadedEnglish()
	{
		return ((IQueryable<TableVoiceEntity>)_sysDb.TableVoiceEntities).Select((TableVoiceEntity x) => x.English).ToList();
	}
}
