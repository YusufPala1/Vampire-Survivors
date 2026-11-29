using UnityEngine;

public static class SpawnHelper
{
    /// <summary>
    /// Karakterden belirtilen mesafede, kameranın gördüğü rastgele bir 2D pozisyon üretir.
    /// </summary>
    public static Vector3 GetRandomInViewPosition(Transform playerTransform, float distance = 5f, float screenPadding = 0.05f)
    {
        Camera cam = Camera.main;
        if (cam == null || playerTransform == null)
            return playerTransform != null ? playerTransform.position : Vector3.zero;

        int maxAttempts = 30; // Sonsuz döngüyü engellemek için deneme sınırı

        for (int i = 0; i < maxAttempts; i++)
        {
            // 1. 360 derece içinde rastgele bir radyan açı seç
            float randomAngle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(randomAngle), Mathf.Sin(randomAngle), 0f) * distance;
            Vector3 candidatePos = playerTransform.position + offset;

            // 2. Dünya koordinatını kamera ekran koordinatına (0-1) dönüştür
            Vector3 viewportPos = cam.WorldToViewportPoint(candidatePos);

            // 3. Pozisyon kamera sınırları içinde mi kontrol et
            if (viewportPos.x >= screenPadding && viewportPos.x <= (1f - screenPadding) &&
                viewportPos.y >= screenPadding && viewportPos.y <= (1f - screenPadding) &&
                viewportPos.z > 0)
            {
                return candidatePos; // Geçerli nokta bulundu
            }
        }

        // Kamera çok zoom yapmışsa ve 5 metre dışarıda kalıyorsa fallback olarak oyuncu konumunu döner
        return playerTransform.position;
    }
}