# Як утримати каміння на землі під час зміни LOD в Unity

[English](README.md) · [简体中文](README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Türkçe](README.tr.md) · **Українська** · [Tiếng Việt](README.vi.md) · [Polski](README.pl.md) · [Bahasa Indonesia](README.id.md) · [ไทย](README.th.md)

Спростіть каміння в Tripo Studio MCP і порівняйте основу й висоту в Unity. Кількість трикутників зменшилася з 17 924 до 2 084. IoU прямокутників основи становить 99,89 %.

| LOD 0 · 17,924 △ | LOD 1 · 2,084 △ |
|:--:|:--:|
| ![Near rock cluster](docs/lod0.jpg) | ![Far rock cluster](docs/lod1.jpg) |

## Запуск прикладу на комп’ютері

Скопіюйте Assets/RockLOD у новий проєкт із вбудованим рендерингом. Після імпорту виберіть наведений пункт меню та перетягніть префаб у сцену.

`Tools → Grounded Rock LOD → Build sample`

## Що перевірити

Віддаліть камеру й перевірте верхівку та дрібні камені. Статична сітка зіткнень має залишатися на місці.

**88.4% ↓**　·　IoU **99.278%**　·　2.2567 × 1.8148 × 2.4000 m　·　Tuanjie 1.10.4

[Результати вимірювань](docs/results.md) · [Послідовність дій і виправлення помилок](docs/workflow.md) · [Вказівки для агента](SKILL.md)

## Як створити власну модель

Після встановлення залежностей приклад працює без інтернету. Для створення моделі використовуйте Tripo Studio MCP у сумісному агенті. Вставте запит нижче, лише якщо підключення ще немає.

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

Увійдіть через браузер і перевірте список інструментів. До запуску хмарного завдання підтвердьте вхідні дані та очікувані витрати кредитів. Не надсилайте облікові дані в чат.

[Tripo Studio MCP · Налаштування](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_b_readme_v1) · [Приклад створено за допомогою ШІ](NOTICE.md) · [JSON](docs/run.json)
