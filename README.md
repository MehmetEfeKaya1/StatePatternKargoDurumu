# C# ile State Tasarım Deseni Örneği: Kargo Durum Takibi

Bu proje, **State (Durum) Tasarım Deseni**'nin C# programlama dili ile nasıl uygulanacağını gösteren basit bir konsol uygulamasıdır. Behavioral tasarım desenlerinden biri olan State deseni, bir nesnenin iç durumu değiştiğinde davranışını değiştirmesine olanak tanır.

## 🎯 Projenin Amacı

Bu desenin temel amacı, bir nesnenin (Context) durumuna bağlı olarak farklı davranışlar sergilemesini sağlamaktır. Bunu yaparken, `if-else` veya `switch-case` blokları kullanarak karmaşık bir durum yönetimi yapmaktansa, her durumu kendi sınıfı içinde soyutlarız.

Bu örnekte, bir kargo siparişinin (`KargoSiparis`) hayat döngüsü ele alınmıştır.

## 🛠️ Uygulanan Durumlar (States)

Siparişin geçebileceği 4 farklı durum tanımlanmıştır:

1.  **`SiparişAlındı`**: Siparişin sisteme ilk düştüğü başlangıç durumu.
2.  **`Hazırlanıyor`**: Siparişin paketlendiği ve kargoya verilmek için hazırlandığı durum.
3.  **`KargoyaVerildi`**: Siparişin kargo firmasına teslim edildiği durum.
4.  **`TeslimEdildi`**: Siparişin alıcıya ulaştığı son durum (terminal state).

## 🚀 Nasıl Çalışır?

1.  **`IKargoDurum` Arayüzü (Interface):** Tüm durum sınıflarının (`SiparişAlındı`, `Hazırlanıyor` vb.) uygulamak zorunda olduğu ortak bir `SiparişiKontrolEt()` metodu tanımlar.
2.  **Somut Durum Sınıfları (Concrete States):** Her durum (`Hazırlanıyor` gibi), kendi `SiparişiKontrolEt()` metodunu uygular. Bu metot içinde kendi mantığını çalıştırır (örn: "Kargo hazırlanıyor..." mesajı basar) ve ardından *bir sonraki duruma geçişi* tetikler.
3.  **`KargoSipariş` Sınıfı (Context):** O anki mevcut durumu (`kargoDurum`) içinde tutan ana sınıftır.
4.  **`Program.cs` (Client):** `KargoSipariş` nesnesini oluşturur ve `SiparisKontrolEt()` metodunu tekrar tekrar çağırır. Her çağrıda, `KargoSipariş` sınıfı bu isteği o anki durum nesnesine devreder ve durum nesnesi bir sonraki duruma geçişi sağlar.

### Çıktı

Uygulama çalıştırıldığında, `SiparisKontrolEt()` metodunun her çağrısında durumun otomatik olarak nasıl değiştiğini gösteren aşağıdaki gibi bir çıktı üretir:

```
Sipariş alındı, hazırlık aşamasına geçiliyor.
Kargo hazırlanıyor, paketleme işlemleri devam ediyor.
Sipariş kargoya verildi
Kargo teslim edildi, süreç tamamlandı.
```

## 📜 Kullanım

Projeyi klonlayın ve Visual Studio veya tercih ettiğiniz bir C# ortamında çalıştırın.
