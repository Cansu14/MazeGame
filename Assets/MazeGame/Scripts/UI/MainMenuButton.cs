using UnityEngine;


public class MainMenuButton : MonoBehaviour
{
    public GameManager gameManager;

    void OnMouseDown()
    {
        if (gameManager != null)
            gameManager.ReturnToMenu();
    }
}
