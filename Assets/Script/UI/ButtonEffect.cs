using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Tempel di GameObject tombol manapun (yang punya komponen Button).
/// 3 fitur dalam 1 script:
/// 1. Animasi idle: tombol berdenyut halus (naik-turun skala) selagi TIDAK ditekan.
/// 2. Animasi tekan: tombol mengecil sesaat saat ditekan, lalu kembali normal saat dilepas.
/// 3. Sound effect: bunyi klik setiap tombol ditekan.
///
/// Tidak perlu setup manual satu-satu ke tiap tombol lewat OnClick() -- cukup tempel script ini,
/// isi AudioClip klik-nya, dan animasi otomatis jalan sendiri.
/// </summary>
[RequireComponent(typeof(Button))]
public class ButtonEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("Animasi Idle (saat tombol TIDAK sedang ditekan)")]
    [SerializeField] private bool aktifkanAnimasiIdle = true;
    [SerializeField] private float kecepatanIdle = 2f;
    [Tooltip("Seberapa besar naik-turun ukuran tombol, contoh 0.03 = berdenyut 3%")]
    [SerializeField] private float besarDenyutIdle = 0.03f;

    [Header("Animasi Saat Ditekan")]
    [Range(0.5f, 1f)]
    [SerializeField] private float skalaSaatDitekan = 0.9f;
    [SerializeField] private float kecepatanAnimasiTekan = 12f;

    [Header("Sound Effect Klik")]
    [SerializeField] private AudioClip soundKlik;
    [Tooltip("Kosongkan saja, AudioSource akan dibuat otomatis kalau soundKlik diisi")]
    [SerializeField] private AudioSource audioSourceSfx;

    private Button tombol;
    private Vector3 skalaAsli;
    private bool bolehIdle = true;
    private float offsetWaktuIdle;

    private void Awake()
    {
        tombol = GetComponent<Button>();
        skalaAsli = transform.localScale;

        // Offset acak supaya kalau ada banyak tombol di layar, denyutnya tidak seragam/serentak
        offsetWaktuIdle = Random.Range(0f, 10f);

        if (soundKlik != null && audioSourceSfx == null)
        {
            audioSourceSfx = gameObject.AddComponent<AudioSource>();
            audioSourceSfx.playOnAwake = false;
        }
    }

    private void OnEnable()
    {
        tombol.onClick.AddListener(PutarSoundKlik);
        transform.localScale = skalaAsli;
        bolehIdle = true;
    }

    private void OnDisable()
    {
        tombol.onClick.RemoveListener(PutarSoundKlik);
        StopAllCoroutines();
        transform.localScale = skalaAsli;
    }

    private void Update()
    {
        if (!aktifkanAnimasiIdle) return;
        if (!bolehIdle) return;
        if (!tombol.interactable) return;

        float denyut = 1f + Mathf.Sin((Time.unscaledTime + offsetWaktuIdle) * kecepatanIdle) * besarDenyutIdle;
        transform.localScale = skalaAsli * denyut;
    }

    // Dipanggil otomatis oleh Unity Event System saat jari/mouse mulai menekan tombol
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!tombol.interactable) return;

        bolehIdle = false;
        StopAllCoroutines();
        StartCoroutine(AnimasiKeSkala(skalaAsli * skalaSaatDitekan));
    }

    // Dipanggil otomatis saat jari/mouse dilepas dari tombol
    public void OnPointerUp(PointerEventData eventData)
    {
        StopAllCoroutines();
        StartCoroutine(KembaliKeSkalaAsliLaluIdle());
    }

    private IEnumerator KembaliKeSkalaAsliLaluIdle()
    {
        yield return AnimasiKeSkala(skalaAsli);
        bolehIdle = true;
    }

    private IEnumerator AnimasiKeSkala(Vector3 target)
    {
        while (Vector3.Distance(transform.localScale, target) > 0.001f)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, target, Time.unscaledDeltaTime * kecepatanAnimasiTekan);
            yield return null;
        }
        transform.localScale = target;
    }

    private void PutarSoundKlik()
    {
        if (soundKlik == null) return;

        if (audioSourceSfx != null)
        {
            audioSourceSfx.PlayOneShot(soundKlik);
        }
    }
}
