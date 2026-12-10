using UnityEngine;

// Win scene entry point. Keeps the existing scene component and GUID.
public class VictoryScreen : MonoBehaviour
{
    private void Start()
    {
        SkyResultsScreen.OpenVictory();
    }
}
