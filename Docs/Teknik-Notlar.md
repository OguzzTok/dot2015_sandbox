# The Finder • Sunum notları

## Kısa tanıtım

Pip ormanın kaybolan üç tohumunu arıyor. Fener hem etrafı aydınlatıyor hem de oyuncunun basabileceği yüzeyleri değiştiriyor. Önce kolay bir uçurumda öğrenilen bu kural, son geçitte bir ayna ile birlikte kullanılıyor. Sarı yapraklar isteğe bağlı, her bölümün sonundaki büyük tohum ise zorunlu.

## Editörde gösterilecekler

1. **Assets/Finder/01 Woods.unity** sahnesini aç. Grid altındaki Terrain nesnesini seç. Tilemap hücrelerine yaklaşıp zemini ve aradaki atlama boşluklarını göster. İlk bölüm 180, ikinci 210, üçüncü 240 hücre genişliğinde.
2. **Prefabs/Pip** üzerinde SpriteRenderer, Rigidbody2D, BoxCollider2D ve PipMotion bileşenlerini göster. Hareket sabit fizik adımında hesaplanıyor. Yerden ayrıldıktan hemen sonra da zıplama kabul ediliyor. Space erken bırakılınca yukarı hız sınırlandırılıyor.
3. **Prefabs/Beam** üzerinde BoxCollider2D'yi göster. F basılıyken yakın basamaklar katılaşıyor. Fener kapanınca kısa süre sonra çarpışma kapanıyor. Lantern nesnesi üzerindeki URP Light2D de aynı girdiye tepki veriyor.
4. **FinderGame.cs** içinde grup numarası aynı olan düğmelerin, aynaların ve kapıların birbirini nasıl etkilediğini göster. Kutu fizik ile itiliyor. Aynanın yönü E ile değişiyor, ardından F ile ışık veriliyor.
5. **FinderEffects.cs** içinde kamera ilerledikçe farklı hızlarla kayan katmanları ve tekrar kullanılan parçacıkları göster. Parçacık havuzu, her kıvılcımda yeni nesne oluşturma ihtiyacını azaltıyor.
6. **Kayıt** için bir kontrol taşını geç, Esc ile ana menüye dön ve Devam Et'i seç. Yerel PlayerPrefs bölüm, son kontrol noktası, toplanan yapraklar, süre ve seçenekleri saklar. Bulmaca nesneleri tekrar girişte başlangıç durumuna gelir.
7. **Build Profiles** sahne listesinde üç bölümün sırasını kontrol et. Windows paketini açarken EXE ve yanındaki veri klasörleri birlikte olmalı.

## Bulmaca ipuçları

- Uzun atlama için yatay hareketi sürdürürken Space tuşunu basılı tut. R ile son kontrol noktasına dönebilirsin.
- Altın platformlar için F tuşunu basılı tut. Enerji bitmeden güvenli yere çıkıp tuşu bırak.
- Kutuyu plakaya doğru it. Geçit açıldığında kutunun üstünden atlayabilirsin.
- Zamanlı kapının ikinci taşında E tuşuna basıp koş. Gölgelere yaklaşırken feneri açık tut.
- Ayna için önce E, sonra F kullan. Sal kıyıya yaklaşınca üzerine zıpla. Son tohumun ardından kapıda E tuşuna bas.

## Yapay zekâ beyanı

Oyun adı, kapsamı ve yaratıcı yönü öğrenci tarafından belirlendi. Kod, bölüm düzeni, proje için çizilen görseller, testler ve belgeler OpenAI Codex yardımıyla hazırlandı. Ön tasarımda Imagegen, özgün müzik ve ses efektlerinde OpenAI Sound kullanıldı.
