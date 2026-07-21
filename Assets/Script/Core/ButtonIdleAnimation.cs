using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Tempel di GameObject tombol mana pun (child dari Button - TextMeshPro/Image).
/// Membuat tombol "bernapas" pelan terus-menerus (idle animation) dan mengecil
/// sedikit saat ditekan, supaya tombol terasa dinamis, tidak statis/kaku.
///
/// Tidak butuh setup apa pun selain ditempel langsung ke GameObject tombolnya.
/// </summary>
public class ButtonIdleAnimation : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Animasi Idle (napas pelan)")]
    [Tooltip("Seberapa besar perubahan ukuran saat idle. 0.05 = naik-turun 5% dari ukuran asli")]
    [SerializeField] private float besarNapas = 0.05f;

    [Tooltip("Kecepatan napas. Semakin besar semakin cepat naik-turunnya")]
    [SerializeField] private float kecepatanNapas = 2f;

    [Header("Animasi Saat Ditekan")]
    [Tooltip("Ukuran tombol saat ditekan, 0.9 = mengecil jadi 90%")]
    [SerializeField] private float skalaSaatDitekan = 0.9f;

    [Tooltip("Kecepatan animasi kembali ke ukuran normal setelah dilepas")]
    [SerializeField] private float kecepatanKembali = 10f;

    private Vector3 skalaAsli;
    private bool sedangDitekan = false;

    // Offset acak supaya kalau ada banyak tombol, gerakan napasnya tidak barengan semua (lebih natural)
    private float offsetWaktu;

    private void Awake()
    {
        skalaAsli = transform.localScale;
        offsetWaktu = Random.Range(0f, 10f);
    }

    private void Update()
    {
        if (sedangDitekan)
        {
            // Saat ditekan, kecilkan cepat menuju skalaSaatDitekan
            Vector3 targetTekan = skalaAsli * skalaSaatDitekan;
            transform.localScale = Vector3.Lerp(transform.localScale, targetTekan, Time.deltaTime * kecepatanKembali);
        }
        else
        {
            // Idle: naik-turun halus pakai gelombang sinus, terus-menerus
            float faktorNapas = 1f + Mathf.Sin((Time.time + offsetWaktu) * kecepatanNapas) * besarNapas;
            Vector3 targetIdle = skalaAsli * faktorNapas;
            transform.localScale = Vector3.Lerp(transform.localScale, targetIdle, Time.deltaTime * kecepatanKembali);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        sedangDitekan = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        sedangDitekan = false;
    }
}