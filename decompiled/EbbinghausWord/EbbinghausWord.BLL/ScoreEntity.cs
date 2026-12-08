namespace EbbinghausWord.BLL;

public class ScoreEntity
{
	public string Date { get; set; }

	public string Score { get; set; }

	public static ScoreEntity CreateByString(string scoreString)
	{
		string[] array = scoreString.Split(',');
		ScoreEntity scoreEntity = new ScoreEntity();
		scoreEntity.Date = array[0];
		scoreEntity.Score = array[1];
		return scoreEntity;
	}

	public override string ToString()
	{
		return $"{Date},{Score:0.000}";
	}
}
