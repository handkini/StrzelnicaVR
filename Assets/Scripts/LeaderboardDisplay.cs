using System.Text;
using UnityEngine;
using TMPro;

public class LeaderboardDisplay : MonoBehaviour
{
    [Header("Ranking")]
    [SerializeField] private LeaderboardManager leaderboard;
    [SerializeField] private TMP_Text leaderboardText;

    private void Start()
    {
        Refresh();
    }

    public void Refresh()
    {
        if (leaderboard == null || leaderboardText == null)
        {
            Debug.LogWarning("Nie przypisano rankingu lub tekstu!");
            return;
        }

        StringBuilder text = new StringBuilder();

        text.AppendLine("<color=#F5D58B><b>TOP 10</b></color>");
        text.AppendLine();

        for (int i = 0; i < 10; i++)
        {
            if (i < leaderboard.Entries.Count)
            {
                LeaderboardEntry entry = leaderboard.Entries[i];

                text.AppendLine(
                    $"{i + 1}. {entry.nick} - {entry.score} pkt"
                );
            }
            else
            {
                text.AppendLine($"{i + 1}. ---");
            }
        }

        leaderboardText.text = text.ToString();
    }
}