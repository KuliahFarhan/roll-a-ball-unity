# Roll-a-Ball

Game 3D untuk tugas Pemodelan 3D, dibuat dengan Unity 6.3 LTS (`6000.3.23f1`). Kendalikan hamster dalam kapsul bulat dan kumpulkan 12 koin Rp sambil menghindari musuh yang mengejar bola. Gunakan dua ramp untuk mencapai koin di jalur terangkat dan manfaatkan tembok serta balok untuk memutar dari kejaran musuh.

## Menjalankan project

1. Clone repository dan buka foldernya melalui **Add** di Unity Hub.
2. Buka scene `Assets/Scenes/Roll-a-Ball.unity`.
3. Tekan **Play**. Gunakan **WASD** atau **tombol panah** untuk menggerakkan bola. Tahan **Shift** untuk sprint dan tekan **Spasi** untuk melompat saat bola menapak lantai atau ramp.

## Level dan timer

| Level | Waktu | Robot |
|---|---:|---:|
| 1 | 60 detik | 1 |
| 2 | 40 detik | 3 |

Kumpulkan semua 12 koin sebelum waktu habis. Setelah menang di Level 1, klik **Level Berikutnya**. Tekan **R** atau klik **Reset** untuk mengulang level aktif dengan waktu dan skor awal.

## Build Windows

Buka **File → Build Profiles**, pilih **Windows**, dan pastikan scene `Roll-a-Ball` dan `Roll-a-Ball Level 2` aktif dan berurutan di **Scene List**. Pilih **Build** dan simpan hasilnya ke `Builds/Windows`. Jalankan `Roll-a-Ball.exe` dari folder output bersama file dan direktori yang dibuat Unity.

## Referensi

- [Unity Learn · 3D Beginner Game: Roll-a-Ball](https://learn.unity.com/project/roll-a-ball)
