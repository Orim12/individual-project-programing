using TMPro;
using UnityEngine;

public class DeathUi : MonoBehaviour
{

    public TMP_Text Wave;
    public TMP_Text Death;

    void Start()
    {
        Wave.text = GameStats.Waves.ToString();
        Death.text = GameStats.Deaths.ToString();
    }
}
