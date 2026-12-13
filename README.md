# VampireSurvivors

Ayrıştırılmış **Manager–Element mimarisi**, **Tek Sorumluluk (Single-Responsibility)**
prensibine dayalı nesne bileşenleri ve **ScriptableObject tabanlı** kart
yükseltme sistemi ile **Unity (C#)** üzerinde geliştirilmiş 2D üstten
görünümlü **Roguelike Hayatta Kalma** oyunu.

## Oynanış ve Temel Mekanikler
* **Otomatik Saldırı ve Çoklu Silah Sistemi:** Yönlü otomatik ateşleme
  mekaniğinin yanı sıra karakter etrafında dönen `Ninja Star` bıçakları
  ve periyodik ateşlenen `Laser Gun` gibi açılabilir silahlar.
* **Kart Tabanlı Seviye Atlama ve Nadirlik Sistemi:** XP kristalleri
  toplandığında farklı nadirlik seviyelerinde rastgele yükseltme kartları
  (bekleme süresi azaltma, mıknatıs menzili, hareket hızı, can yenileme
  ve yeni silahlar) sunan seviye atlama ekranı.
* **Anlık Karakter İstatistikleri (`HERO STATS`):** Seviye, maksimum can,
  silah hasarları, bekleme süreleri, mıknatıs menzili ve öldürme sayısını
  canlı gösteren istatistik paneli.
* **Düşman Dalgaları, Boss'lar ve Kırılabilir Nesneler:** Artan zorlukta
  düşman dalgaları (`CEnemy`, `TEnemy`, `TBoss`) ve kırıldığında can
  küreleri düşüren sandıklar (`Box` / `Chest`).

## Yazılım Mimarisi
Kod tabanı monolitik yapılardan kaçınmak için **merkezi sistem yöneticileri**,
**modüler nesne bileşenleri** ve **polimorfik ScriptableObject** yapısını
birleştirir:

* **Managers ve Spawner'lar (Sistem Katmanı):**
  * `GetInfoManager` ve `GarbageManager`: Sistemler arası veri sorgularını
    merkezileştirir ve sahnedeki artık nesnelerin temizliğini yönetir.
  * `XPManager`: Tecrübe puanı ilerleyişini, mıknatıs çekim alanını ve
    seviye atlama tetikleyicilerini kontrol eder.
  * **Özelleşmiş Spawner'lar:** `EnemySpawner`, `BossSpawner`,
    `ChestSpawner`, `XpSpawner`, `HealthSpawner` ve `MagnetSpawner`
    üretim zamanlamalarını izole şekilde yönetir.
  * **UI Kontrolcüleri:** `LevelUpPanel`, `CardUI`, `CardScript`,
    `PlayerStats` ve `HealthBar` bileşenleri arayüzü olay tabanlı
    günceller.
* **Elements (Modüler Nesne Katmanı):**
  * **Oyuncu Bileşenleri:** Tek sorumluluk ilkesiyle ayrıştırılmış
    scriptler (`PlayerMovement`, `PlayerDirection`, `Fire`,
    `PlayerHealth`, `PlayerXP`, `CollectXp`).
  * **Düşman, Mermi ve Dünya Nesneleri:** Düşman yapay zekası/hasar
    bileşenleri, `Bullet`, `NinjaStar`, `LaserGun` (`EffectController`)
    ve kırılabilir nesne scriptleri.
* **Veri Odaklı Tasarım (ScriptableObjects):**
  * **Polimorfik Kart Hiyerarşisi:** `BaseCardData` sınıfından türeyen
    `BoostCardData` ve `WeaponCardData` yapıları sayesinde çekirdek kod
    değiştirilmeden yeni kartlar ve silahlar eklenebilir.
  * **Varlık Veri Varlıkları:** Düşman, Oyuncu, Kırılabilir Nesne ve XP
    kademeleri (`SmallXp`, `MediumXp`, `HugeXp`) için ayrı veri dosyaları.

## Proje Yapısı
```text
Assets/VampireSurv/
├── Prefabs/            # Kart, Düşman, Mermi, XP ve Drop prefab'ları
├── Scriptable/         # ScriptableObject varlıkları (Cards, Enemy, Player, XP)
└── Scripts/
    ├── Camera/         # Kamera takibi ve kadraj kontrolü
    ├── Destroyable/    # Kırılabilir kutular ve düşen eşya mantığı
    ├── Enemy/          # Modüler düşman hareketi, saldırı ve can yönetimi
    ├── GameManagement/ # GetInfoManager, GarbageManager ve Spawner'lar
    ├── Helpers/        # ClickDetector, SceneHelper
    ├── Player/         # Movement, Direction, Fire, Health, XP, CollectXp
    ├── Projectile/     # Bullet, NinjaStar, LaserGun/
    ├── Scriptable/     # BaseCardData, BoostCardData, WeaponCardData, XpData
    ├── UI/             # HealthBar, LevelUpPanel, CardUI, PlayerStats
    └── XP/             # XPManager, NStar
```
