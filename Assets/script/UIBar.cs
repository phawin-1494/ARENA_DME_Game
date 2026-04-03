using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class UIBar : MonoBehaviour
{
    public PlayerBehaviour player; // Drag your Player here
    public List<Image> dashIcons;  // Drag your 3 Image components here
    public Color activeColor = Color.white;
    public Color inactiveColor = new Color(1, 1, 1, 0.2f); // Faded

    void Update()
    {
        for (int i = 0; i < dashIcons.Count; i++)
        {
            if (i < player.currentDashes)
            {
                dashIcons[i].fillAmount = 1f;
                dashIcons[i].color = activeColor;
            }
            else if (i == player.currentDashes)
            {
                // The charge currently being refilled
                dashIcons[i].fillAmount = player.GetCooldownProgress();
                dashIcons[i].color = inactiveColor;
            }
            else
            {
                dashIcons[i].fillAmount = 0f;
            }
        }
    }
}