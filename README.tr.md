# Unity’de LOD değişirken kayanın zeminde kalmasını sağlama

[English](README.md) · [简体中文](README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · **Türkçe** · [Українська](README.uk.md) · [Tiếng Việt](README.vi.md) · [Polski](README.pl.md) · [Bahasa Indonesia](README.id.md) · [ไทย](README.th.md)

Tripo Studio MCP ile kayayı sadeleştirin ve Unity’de tabanla zirveyi karşılaştırın. Üçgen sayısı 17.924’ten 2.084’e düştü. Taban dikdörtgenlerinin IoU değeri %99,89 oldu.

| LOD 0 · 17,924 △ | LOD 1 · 2,084 △ |
|:--:|:--:|
| ![Near rock cluster](docs/lod0.jpg) | ![Far rock cluster](docs/lod1.jpg) |

## Örneği yerel olarak çalıştırın

Assets/RockLOD klasörünü yerleşik işleme hattını kullanan yeni bir projeye kopyalayın. İçe aktardıktan sonra aşağıdaki menüyü seçip prefabı sahneye sürükleyin.

`Tools → Grounded Rock LOD → Build sample`

## Kontrol edilecek noktalar

Kamerayı uzaklaştırıp zirveye ve küçük taşlara bakın. Statik çarpışma ağı sabit kalmalıdır.

**88.4% ↓**　·　IoU **99.278%**　·　2.2567 × 1.8148 × 2.4000 m　·　Tuanjie 1.10.4

[Ölçüm sonuçları](docs/results.md) · [İş akışı ve sorun giderme](docs/workflow.md) · [Ajan talimatları](SKILL.md)

## Kendi modelinizi oluşturun

Bağımlılıkları yükledikten sonra örneği çevrimdışı çalıştırabilirsiniz. Yeni model için uyumlu bir ajanda Tripo Studio MCP kullanın. Yalnızca bağlantı kurulmamışsa aşağıdaki isteği yapıştırın.

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

Tarayıcıda oturum açıp araçları kontrol edin. Bulut görevinden önce girdileri ve tahmini kredi tutarını doğrulayın. Sohbette oturum bilgilerinizi paylaşmayın.

[Tripo Studio MCP · Bağlantı kılavuzu](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_b_readme_v1) · [Yapay zekâ ile üretilen örnek](NOTICE.md) · [JSON](docs/run.json)
