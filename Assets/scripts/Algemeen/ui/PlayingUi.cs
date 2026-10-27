using TMPro;
using UnityEngine;

public class PlayingUi : MonoBehaviour
{

    public TMP_Text HealthText;
    public TMP_Text EnemiesDead;
    public TMP_Text Wave;

    void Start()
    {
        GameStats.Reset(); // fresh run
        EnemiesDead.text = GameStats.Deaths.ToString();
    }

    public void SetHealth(int Health)
    {
        HealthText.text = Health.ToString();
    }

    public void SetDeaths()
    {
        GameStats.Deaths++;
        EnemiesDead.text = GameStats.Deaths.ToString();
    }

    public void SetWaves(int Waves)
    {
        GameStats.Waves = Waves;
        Wave.text = Waves.ToString();
    }
}
