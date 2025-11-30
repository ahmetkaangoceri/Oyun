using UnityEngine;

public class SepetKontrol : MonoBehaviour
{
    public float hareketHizi = 10f;
    public float solSinir = -3.5f;
    public float sagSinir = 3.5f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    //a/d tuşlarına basılıp basılmadığına bakar ona göre değer artar veya azalır
    void Update()
    {
        float yatayGirdi = Input.GetAxis("Horizontal");
        rb.linearVelocity = new Vector2(yatayGirdi * hareketHizi, 0f);
    }

    void LateUpdate()
    {
        Vector3 mevcutKonum = transform.position;
        mevcutKonum.x = Mathf.Clamp(mevcutKonum.x, solSinir, sagSinir);
        transform.position = mevcutKonum;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Sepete çarpan objede 'Top' scripti var mı
        Top carpanTop = other.gameObject.GetComponent<Top>();

        // 2. Eğer çarpan şey bir 'Top' ise (boş değilse):
        if (carpanTop != null)
        {
            // 3. OyunYonetici'ye git ve topun puanını ekle
            OyunYonetici.instance.PuanEkle(carpanTop.puanDegeri);

            // 4. çarpan topu yok et (yakaladık)
            Destroy(other.gameObject);
        }
    }
}