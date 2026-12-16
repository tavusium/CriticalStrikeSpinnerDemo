using UnityEngine;

public class UIMainScreenManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created


    public void ShowMainScreen()
    {
        gameObject.SetActive(true);
    }

    public void HideMainScreen()
    {
        gameObject.SetActive(false);
    }


}
