# Nippard Coach

Kişisel kullanım için Jeff Nippard'ın evidence-based prensiplerine dayalı
diyet/antrenman koçu uygulaması. İlk iskelet: backend ↔ Gemini API ↔ uygulama
arasında uçtan uca çalışan basit bir soru-cevap akışı.

## Klasörler

- `backend/` — ASP.NET Core Web API (.NET 10), EF Core + SQLite, Gemini API entegrasyonu
- `app/` — Expo (React Native + react-native-web), hem web hem mobil

## Backend'i çalıştırma

```
cd backend
dotnet user-secrets set "Gemini:ApiKey" "<google-ai-studio-api-key>"
dotnet run
```

API varsayılan olarak `http://localhost:5126` üzerinde ayağa kalkar, geliştirme
modunda `http://localhost:5126/swagger` adresinden test edilebilir.

`Auth:ApiKey` user-secret olarak ayarlanmadığı sürece API anahtarı kontrolü
devre dışıdır (yerel geliştirme için). Cloud'a deploy ederken mutlaka ayarlanmalı:

```
dotnet user-secrets set "Auth:ApiKey" "<kendi-belirleyeceğin-anahtar>"
```

## Uygulamayı çalıştırma

```
cd app
cp .env.example .env   # EXPO_PUBLIC_API_BASE_URL ve EXPO_PUBLIC_API_KEY'i doldur
npm run web             # tarayıcıda aç
npm start                # Expo Go ile telefonda test et (aynı Wi-Fi'da olun)
```

Telefondan test ederken `EXPO_PUBLIC_API_BASE_URL` değerini `localhost` yerine
bilgisayarın yerel ağ IP'sine ayarlamak gerekir (örn. `http://192.168.1.23:5126`).

## Kapsam dışı (sonraki adımlar)

- Gerçek vitamin/besin takip ekranları ve veri modeli
- Nippard video içeriğinin RAG bilgi tabanına dönüştürülmesi
- Oracle Cloud Always Free üzerine deploy + API key koruması
