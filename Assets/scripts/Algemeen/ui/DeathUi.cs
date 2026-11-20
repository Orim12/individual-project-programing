using TMPro;
using UnityEngine;

public class DeathUi : MonoBehaviour
{

    public TMP_Text Wave;
    public TMP_Text Death;

    void Start()
    {
        Wave.text = Gamestats.Waves.ToString();
        Death.text = Gamestats.Deaths.ToString();
    }
}
