using UnityEngine;

[CreateAssetMenu(fileName = "Gamestats", menuName = "Scriptable Objects/Gamestats")]
public class Gamestats : ScriptableObject
{
    public static int Waves;
    public static int Deaths;

    public static void Reset()
    {
        Waves = 0;
        Deaths = 0;
    }
}


// using UnityEngine;

// public class GameStats : ScriptableObject
// {
//     public static int Waves;
//     public static int Deaths;

//     public static void Reset()
//     {
//         Waves = 0;
//         Deaths = 0;
//     }
// }