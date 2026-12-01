using UnityEngine;
using UnityEngine.UI;

public class PowerupStatusDisplay : MonoBehaviour
{
    public Text statusText;
    public PlayerController prototypePlayer;
    public PlayerControllerX challengePlayer;

    private static readonly Color AvailableColor = new Color(1.0f, 0.82f, 0.15f);
    private static readonly Color ActiveColor = new Color(0.2f, 1.0f, 0.45f);
    private static readonly Color MissingColor = new Color(0.8f, 0.8f, 0.8f);

    private void Update()
    {
        if (statusText == null) return;

        bool isActive = prototypePlayer != null
            ? prototypePlayer.hasPowerup
            : challengePlayer != null && challengePlayer.hasPowerup;

        float secondsRemaining = prototypePlayer != null
            ? prototypePlayer.powerupTimeRemaining
            : challengePlayer != null ? challengePlayer.powerupTimeRemaining : 0.0f;

        if (isActive)
        {
            statusText.text = $"POWER-UP ACTIVO  {secondsRemaining:0.0}s";
            statusText.color = ActiveColor;
            return;
        }

        if (GameObject.FindGameObjectWithTag("Powerup") != null)
        {
            statusText.text = "POWER-UP DISPONIBLE";
            statusText.color = AvailableColor;
        }
        else
        {
            statusText.text = "SIN POWER-UP";
            statusText.color = MissingColor;
        }
    }
}
