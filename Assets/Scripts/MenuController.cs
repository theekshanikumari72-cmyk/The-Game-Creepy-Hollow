using UnityEngine;

public class MenuController : MonoBehaviour
{
    public GameObject panel1;
    public GameObject panel2;

    public void OnNextButton()
    {
        panel1.SetActive(false);
        panel2.SetActive(true);
    }

    public void OnStartButton()
    {
        panel2.SetActive(false);
        GameManager.instance.StartGame();
    }

    // New method to hide panels safely
    public void HidePanels()
    {
        if (panel1 != null) panel1.SetActive(false);
        if (panel2 != null) panel2.SetActive(false);
    }
}

