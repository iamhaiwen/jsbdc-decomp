namespace EbbinghausWord.Common;

public static class SefeTask
{
	private static bool _isSafeTask = true;

	public static void ResetSafelyTaskFlag()
	{
		_isSafeTask = true;
	}

	public static T SafelyCreateTask<T>() where T : new()
	{
		T result = default(T);
		if (_isSafeTask)
		{
			result = new T();
			_isSafeTask = false;
		}
		return result;
	}
}
