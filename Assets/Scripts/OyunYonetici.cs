using System.Collections;
using UnityEngine;
using TMPro;

public class OyunYonetici : MonoBehaviour
{
    // Puan Sistemi
    public int toplamPuan = 0;
    public TextMeshProUGUI puanMetni;

    //Top Yaðdýrma Sistemi
    public GameObject[] topPrefableri; // Top_50, 100, -150'yi buraya sürükleyeceðiz
    public float spawnGecikmesi = 1.5f; // Saniyede kaç top düþeceði
    public float ekranSolSinir = -3.5f;
    public float ekranSagSinir = 3.5f;
    public float spawnYukseklik = 6f; // Ekranýn ne kadar üstünden baþlayacaðý

    public static OyunYonetici instance;

    void Awake()
    {
        // Oyunda sadece 1 tane OyunYonetici olmasýný garantiler
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        PuanGuncelleUI(); // Oyun baþýnda puaný puaný 0 olarak ayarla
        StartCoroutine(TopYagdir()); // Top yaðdýrma döngüsünü baþlat
    }

    // Puan ekleme fonksiyonu
    public void PuanEkle(int puan)
    {
        toplamPuan += puan;
        PuanGuncelleUI();
    }

    // UI'daki yazýyý güncelleme fonksiyonu
    void PuanGuncelleUI()
    {
        puanMetni.text = "Puan: " + toplamPuan;
    }
    IEnumerator TopYagdir()
    {
        // Oyun çalýþtýðý sürece bu döngü devam edecek
        while (true)
        {
            // 1. Rastgele bir X pozisyonu belirle
            float rastgeleX = Random.Range(ekranSolSinir, ekranSagSinir);
            Vector2 spawnPozisyonu = new Vector2(rastgeleX, spawnYukseklik);

            // 2. Prefab listesinden rastgele bir top seç
            int rastgeleIndex = Random.Range(0, topPrefableri.Length);
            GameObject secilenTop = topPrefableri[rastgeleIndex];

            // 3. Seçilen topu, belirlenen pozisyonda oluþtur 
            Instantiate(secilenTop, spawnPozisyonu, Quaternion.identity);

            // 4. Bir sonraki topu doðurmadan önce bekle
            yield return new WaitForSeconds(spawnGecikmesi);
        }
    }
}