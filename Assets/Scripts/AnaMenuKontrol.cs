using UnityEngine;
using UnityEngine.SceneManagement;

public class AnaMenuKontrol : MonoBehaviour
{
    //fonksiyonu BAÞLA butonu çaðýracak
    public void OyunuBaslat()
    {
        SceneManager.LoadScene("OyunSahnesi");
    }

    //fonksiyon ÇIKIÞ butonu çaðýracak
    public void OyundanCik()
    {
        Application.Quit();

        Debug.Log("Çýkýþ butonuna basýldý!");
    }
}