# DigitRecognitionNN - Sinir Ağı ile Rakam Tanıma

## Proje Açıklaması

Bu proje, basit bir **sinir ağı (Neural Network)** implementasyonu kullanarak **1** ve **2** rakamlarını tanıyan bir C# konsol uygulamasıdır. Proje, 5x5 matrisler halinde temsil edilen rakamları öğrenir ve yeni örnekleri sınıflandırabilir.

## Özellikler

### 🧠 Sinir Ağı Mimarisi
- **2 nöronlu basit sinir ağı** (N1 ve N2)
- Her nöron **25 ağırlık değeri** (5x5 matris için)
- **Perceptron benzeri öğrenme algoritması**
- Ayarlanabilir öğrenme katsayısı

### 🔢 Rakam Tanıma
- **Rakam 1**: Dikey çizgi deseni tanıma
- **Rakam 2**: Eğri ve yatay çizgi deseni tanıma
- **5x5 binary matris** girişleri (0 ve 1 değerleri)
- **Çoklu varyasyon desteği** (her rakam için 10 farklı örnek)

### 📊 Öğrenme ve Test
- **Supervised Learning**: Etiketli verilerle eğitim
- **Accuracy hesaplama**: Doğruluk oranı ölçümü
- **Real-time prediction**: Yeni örneklerin sınıflandırılması
- **Epoch tabanlı eğitim**: Tekrarlı öğrenme döngüleri

## Teknik Detaylar

### Sinir Ağı Yapısı

#### Neuron Sınıfı
```csharp
public class Neuron
{
    private double[,] input;    // 5x5 giriş matrisi
    public double[] weights;    // 25 ağırlık değeri
    
    public double Calculate()   // Weighted sum hesaplama
    public void setInputs()     // Giriş verilerini ayarlama
}
```

#### NeuralNetwork Sınıfı
```csharp
public class NeuralNetwork
{
    private Neuron N1, N2;           // İki nöron
    private double learningRate;     // Öğrenme katsayısı
    
    public void Learn()              // Ağırlık güncelleme
    public void TrainNetwork()       // Toplu eğitim
    public double TestAccuracy()     // Doğruluk testi
}
```

### Öğrenme Algoritması

1. **Forward Pass**: Giriş matrisini nöronlara gönder
2. **Prediction**: Her nöronun çıktısını hesapla
3. **Comparison**: Hangi nöron daha büyük çıktı verdi?
4. **Weight Update**: Yanlış tahmin varsa ağırlıkları güncelle

```csharp
// Öğrenme kuralı
if (wrong_prediction) {
    correct_neuron.weights += learningRate * input;
    wrong_neuron.weights -= learningRate * input;
}
```

## Veri Seti

### Rakam 1 Örnekleri
```
Örnek 1:    Örnek 2:    Örnek 3:
0 0 1 0 0   0 0 1 0 0   0 0 1 0 0
0 1 1 0 0   0 1 1 0 0   0 1 1 0 0
0 0 1 0 0   0 0 1 0 0   0 0 1 0 0
0 0 1 0 0   0 0 1 0 0   0 0 1 0 0
0 0 1 0 0   0 1 1 0 0   0 1 1 1 0
```

### Rakam 2 Örnekleri
```
Örnek 1:    Örnek 2:    Örnek 3:
0 1 1 1 0   0 1 1 1 0   0 1 1 1 0
1 0 0 0 1   1 0 0 0 1   1 0 0 0 1
0 0 0 1 0   0 0 0 1 0   0 0 0 1 0
0 0 1 0 0   0 0 1 0 0   0 0 1 0 0
1 1 1 1 1   0 1 1 1 1   1 0 1 1 1
```

## Kullanım

### Gereksinimler
- .NET 8.0 veya üzeri
- C# derleyicisi

### Çalıştırma
```bash
cd DigitRecognitionNN
dotnet run
```

### Parametreler
```csharp
double learningRate = 0.03;  // Öğrenme katsayısı
int epochs = 40;             // Eğitim döngü sayısı
```

## Çıktı Örneği

```
Hedef Değer: 1 , Tahminlediği Değer: 1
Hedef Değer: 1 , Tahminlediği Değer: 1
Hedef Değer: 2 , Tahminlediği Değer: 2
Hedef Değer: 2 , Tahminlediği Değer: 1
...
Doğruluk: 100%

Gönderdiğiniz sayı: 1
Gönderdiğiniz sayı: 1
Gönderdiğiniz sayı: 2
```

## Proje Yapısı

```
DigitRecognitionNN/
├── Program.cs                    # Ana program ve tüm sınıflar
├── DigitRecognitionNN.csproj    # Proje yapılandırması
└── README.md                    # Bu dosya
```

## Algoritma Detayları

### Ağırlık Başlatma
```csharp
// Rastgele ağırlık değerleri [-1, 1] aralığında
weights[i] = rand.NextDouble() * 2 - 1;
```

### Aktivasyon Fonksiyonu
```csharp
// Basit linear activation (weighted sum)
output = Σ(input[i,j] * weights[k])
```

### Karar Verme
```csharp
// En yüksek çıktı veren nöronun sınıfı seçilir
int predictedClass = outputN1 > outputN2 ? 1 : 2;
```

## Performans

- **Eğitim Verisi**: 20 örnek (10 rakam 1, 10 rakam 2)
- **Tipik Doğruluk**: %80-95 arası
- **Eğitim Süresi**: Çok hızlı (saniyeler içinde)
- **Bellek Kullanımı**: Minimal (sadece ağırlıklar)

## Geliştirme Fırsatları

### Olası İyileştirmeler
1. **Daha fazla rakam**: 0-9 arası tüm rakamlar
2. **Daha büyük matrisler**: 7x7, 10x10 gibi
3. **Hidden layer**: Çok katmanlı sinir ağı
4. **Sigmoid activation**: Non-linear aktivasyon fonksiyonları
5. **Momentum**: Daha stabil öğrenme
6. **Cross-validation**: Daha güvenilir test

### Genişletme Önerileri
- GUI arayüzü ekleme
- Gerçek el yazısı tanıma
- Daha karmaşık desenler
- Farklı makine öğrenmesi algoritmaları

## Eğitim Amaçlı Notlar

Bu proje, aşağıdaki kavramları öğrenmek için tasarlanmıştır:
- **Temel sinir ağı mimarisi**
- **Supervised learning prensipleri**
- **Perceptron öğrenme algoritması**
- **Binary classification problemi**
- **Pattern recognition temelleri**

## Lisans

Bu proje eğitim amaçlı geliştirilmiştir.
