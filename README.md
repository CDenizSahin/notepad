# 📝 Smart Notepad Uygulaması

Bu, Windows Forms ile geliştirilmiş basit ve kullanışlı bir not defteri uygulamasıdır.

## 🚀 Özellikler

- ✏️ Metin düzenleme ve biçimlendirme
- 💾 Dosya işlemleri (Yeni, Aç, Kaydet, Farklı Kaydet)
- 🔍 Metin arama özelliği
- ✂️ Kopyala, Kes, Yapıştır işlemleri
- 🔤 Yazı tipi ve boyutu değiştirme
- 🎨 Yazı rengini değiştirme
- 🖥️ Tam ekran modu

## 📋 Gereksinimler

- .NET 6.0 veya üzeri
- Windows 10/11 işletim sistemi
- Minimum 2GB RAM
- 500MB boş disk alanı

## 🛠️ Kurulum

1. Projeyi klonlayın:
   ```bash
   git clone https://github.com/CDenizSahin/notepad.git
   ```
2. Proje dizinine gidin:
   ```bash
   cd notepad/SmartNotepad
   ```
3. Uygulamayı çalıştırın:
   ```bash
   dotnet run
   ```
   veya
   ```bash
   SmartNotepad/bin/Debug/net6.0-windows/SmartNotepad.exe
   ```

## 🖥️ Kullanım

1. **Dosya İşlemleri**:
   - `Ctrl + N`: Yeni dosya oluştur
   - `Ctrl + O`: Dosya aç
   - `Ctrl + S`: Kaydet
   - `Ctrl + Shift + S`: Farklı kaydet
   - `Alt + F4`: Çıkış

2. **Düzenleme**:
   - `Ctrl + C`: Kopyala
   - `Ctrl + X`: Kes
   - `Ctrl + V`: Yapıştır
   - `Ctrl + Z`: Geri al
   - `Ctrl + Y`: Yinele

3. **Görünüm**:
   - `F11`: Tam ekran modunu aç/kapat
   - `Ctrl + +`: Yazı boyutunu büyüt
   - `Ctrl + -`: Yazı boyutunu küçült

## 📂 Proje Yapısı

```
notepad/
├── SmartNotepad/
│   ├── MainForm.cs          # Ana form ve iş mantığı
│   ├── MainForm.Designer.cs  # Tasarım dosyası
│   ├── Program.cs           # Uygulama giriş noktası
│   └── SmartNotepad.csproj  # Proje dosyası
└── README.md                # Bu dosya
```

## 🤝 Katkıda Bulunma

1. Bu projeyi fork'layın
2. Yeni bir özellik ekleyin (`git checkout -b feature/yeni-ozellik`)
3. Değişikliklerinizi commit edin (`git commit -am 'Yeni özellik eklendi'`)
4. Branch'inize push işlemi yapın (`git push origin feature/yeni-ozellik`)
5. Pull Request oluşturun

## 📄 Lisans

Bu proje [MIT Lisansı](LICENSE) altında lisanslanmıştır.

## 📞 İletişim

Proje sahibi: [CDenizSahin](https://github.com/CDenizSahin) - denizsahin@example.com

Proje linki: [https://github.com/CDenizSahin/notepad](https://github.com/CDenizSahin/notepad)
