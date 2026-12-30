# Как удержать камни на земле при смене LOD в Unity

[English](README.md) · [简体中文](README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · **Русский** · [Türkçe](README.tr.md) · [Українська](README.uk.md) · [Tiếng Việt](README.vi.md) · [Polski](README.pl.md) · [Bahasa Indonesia](README.id.md) · [ไทย](README.th.md)

Упростите камни в Tripo Studio MCP и сравните основание и высоту в Unity. Число треугольников снизилось с 17 924 до 2 084. IoU прямоугольников основания составил 99,89 %.

| LOD 0 · 17,924 △ | LOD 1 · 2,084 △ |
|:--:|:--:|
| ![Near rock cluster](docs/lod0.jpg) | ![Far rock cluster](docs/lod1.jpg) |

## Запуск примера на компьютере

Скопируйте Assets/RockLOD в новый проект со встроенным рендерингом. После импорта выберите пункт меню ниже и перетащите префаб в сцену.

`Tools → Grounded Rock LOD → Build sample`

## Что проверить

Отдалите камеру и проверьте вершину и мелкие камни. Сетка статических столкновений должна оставаться на месте.

**88.4% ↓**　·　IoU **99.278%**　·　2.2567 × 1.8148 × 2.4000 m　·　Tuanjie 1.10.4

[Результаты замеров](docs/results.md) · [Порядок действий и устранение ошибок](docs/workflow.md) · [Инструкция для агента](SKILL.md)

## Как создать свою модель

После установки зависимостей пример работает без интернета. Для создания своей модели используйте Tripo Studio MCP в совместимом агенте. Вставьте запрос ниже, только если подключения ещё нет.

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

Войдите через браузер и проверьте список инструментов. До запуска облачной задачи подтвердите входные данные и оценку расхода кредитов. Не отправляйте данные для входа в чат.

[Tripo Studio MCP · Настройка подключения](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_b_readme_v1) · [Пример создан с помощью ИИ](NOTICE.md) · [JSON](docs/run.json)
