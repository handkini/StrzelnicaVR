using UnityEngine;

public class ScoreEntryController : MonoBehaviour
{
    [Header("Komponenty")]
    [SerializeField] private GunShooter gunShooter;
    [SerializeField] private LeaderboardManager leaderboard;
    [SerializeField] private LeaderboardDisplay display;
    [SerializeField] private VRKeyboard keyboard;

    private int pendingScore;
    private bool awaitingNickname;

    private void OnEnable()
    {
        if (gunShooter != null)
        {
            gunShooter.RoundEnded += HandleRoundEnded;
            gunShooter.RoundRestarted += HandleRoundRestarted;
        }

        if (keyboard != null)
        {
            keyboard.NickConfirmed += HandleNickConfirmed;
        }
    }

    private void OnDisable()
    {
        if (gunShooter != null)
        {
            gunShooter.RoundEnded -= HandleRoundEnded;
            gunShooter.RoundRestarted -= HandleRoundRestarted;
        }

        if (keyboard != null)
        {
            keyboard.NickConfirmed -= HandleNickConfirmed;
        }
    }

    private void Start()
    {
        if (keyboard != null)
            keyboard.Close();
    }

    private void HandleRoundEnded(int score)
    {
        if (leaderboard == null || keyboard == null)
            return;

        if (!leaderboard.Qualifies(score))
        {
            Debug.Log("Wynik nie kwalifikuje sie do TOP 10.");
            return;
        }

        pendingScore = score;
        awaitingNickname = true;

        keyboard.Open();

        Debug.Log($"Nowy wynik: {score}. Wpisz nick!");
    }

    private void HandleNickConfirmed(string nickname)
    {
        if (!awaitingNickname || leaderboard == null)
            return;

        bool saved = leaderboard.AddScore(
            nickname,
            pendingScore
        );

        if (saved)
        {
            if (display != null)
                display.Refresh();

            Debug.Log(
                $"Zapisano rekord: {nickname} - {pendingScore} pkt"
            );
        }

        awaitingNickname = false;

        if (keyboard != null)
            keyboard.Close();
    }

    private void HandleRoundRestarted()
    {
        awaitingNickname = false;

        if (keyboard != null)
            keyboard.Close();
    }
}