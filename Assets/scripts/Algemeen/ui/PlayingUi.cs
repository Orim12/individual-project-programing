using TMPro;
using UnityEngine;

public class PlayingUi : MonoBehaviour
{

    public TMP_Text HealthText;
    public TMP_Text EnemiesDead;
    public TMP_Text Wave;

    void Start()
    {
        Gamestats.Reset(); // fresh run
        EnemiesDead.text = Gamestats.Deaths.ToString();
    }

    public void SetHealth(int Health)
    {
        HealthText.text = Health.ToString();
    }

    public void SetDeaths()
    {
        Gamestats.Deaths++;
        EnemiesDead.text = Gamestats.Deaths.ToString();
    }

    public void SetWaves(int Waves)
    {
        Gamestats.Waves = Waves;
        Wave.text = Waves.ToString();
    }
}
