using System.Diagnostics;

namespace EbbinghausWord.Common;

public class ExecuteTimer
{
	private readonly Stopwatch _stopwatch = new Stopwatch();

	private int _counter;

	private bool _isOpen;

	public ExecuteTimer(bool isOpen)
	{
		if (isOpen)
		{
			_stopwatch.Start();
			_counter = 0;
		}
		_isOpen = isOpen;
	}

	public void Show(string message)
	{
		if (_isOpen)
		{
			_stopwatch.Stop();
			_stopwatch.Reset();
			_stopwatch.Start();
		}
	}

	public void Show()
	{
		if (_isOpen)
		{
			_stopwatch.Stop();
			_stopwatch.Reset();
			_stopwatch.Start();
		}
	}
}
