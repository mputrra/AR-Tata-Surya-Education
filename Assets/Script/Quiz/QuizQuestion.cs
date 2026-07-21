using System;
using UnityEngine;

/// <summary>
/// Struktur data satu soal. Akan muncul di Inspector sebagai list yang bisa diisi manual
/// pada QuizManager (Serializable, tidak perlu bikin file .asset terpisah).
/// </summary>
[Serializable]
public class QuizQuestion
{
    [TextArea(2, 4)]
    public string pertanyaan;

    [Tooltip("Urutan index harus sama dengan urutan tombol jawaban di scene (0 = tombol paling atas/kiri, dst)")]
    public string[] pilihanJawaban = new string[4];

    [Tooltip("Index jawaban yang benar, mulai dari 0")]
    public int indexJawabanBenar;
}
