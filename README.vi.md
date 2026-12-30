# Giữ đá sát mặt đất khi đổi LOD trong Unity

[English](README.md) · [简体中文](README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Türkçe](README.tr.md) · [Українська](README.uk.md) · **Tiếng Việt** · [Polski](README.pl.md) · [Bahasa Indonesia](README.id.md) · [ไทย](README.th.md)

Dùng Tripo Studio MCP để giảm lưới đá rồi kiểm tra đáy và đỉnh trong Unity. Số tam giác giảm từ 17.924 xuống 2.084. IoU của hai hình chữ nhật bao đáy là 99,89%.

| LOD 0 · 17,924 △ | LOD 1 · 2,084 △ |
|:--:|:--:|
| ![Near rock cluster](docs/lod0.jpg) | ![Far rock cluster](docs/lod1.jpg) |

## Chạy ví dụ trên máy

Chép Assets/RockLOD vào dự án mới dùng bộ kết xuất tích hợp. Sau khi nhập, chọn lệnh dưới đây rồi kéo prefab vào cảnh.

`Tools → Grounded Rock LOD → Build sample`

## Nội dung cần kiểm tra

Lùi máy quay để quan sát đỉnh và các viên đá nhỏ. Lưới va chạm tĩnh phải giữ nguyên vị trí.

**88.4% ↓**　·　IoU **99.278%**　·　2.2567 × 1.8148 × 2.4000 m　·　Tuanjie 1.10.4

[Kết quả đo](docs/results.md) · [Quy trình và khắc phục sự cố](docs/workflow.md) · [Chỉ dẫn cho tác nhân](SKILL.md)

## Tạo mô hình của bạn

Sau khi cài các phần phụ thuộc, bạn có thể chạy ví dụ ngoại tuyến. Để tạo mô hình mới, hãy dùng Tripo Studio MCP trong một tác nhân tương thích. Chỉ dán yêu cầu dưới đây nếu chưa kết nối.

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

Đăng nhập qua trình duyệt và kiểm tra các công cụ. Xác nhận dữ liệu đầu vào và số tín dụng ước tính trước khi chạy tác vụ trên đám mây. Không cung cấp thông tin đăng nhập trong cuộc trò chuyện.

[Tripo Studio MCP · Hướng dẫn kết nối](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_b_readme_v1) · [Ví dụ do AI tạo](NOTICE.md) · [JSON](docs/run.json)
