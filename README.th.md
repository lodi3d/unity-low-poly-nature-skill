# ทำให้ก้อนหินติดพื้นเมื่อเปลี่ยน LOD ใน Unity

[English](README.md) · [简体中文](README.zh.md) · [繁體中文](README.zh-Hant.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Português](README.pt.md) · [Italiano](README.it.md) · [Русский](README.ru.md) · [Türkçe](README.tr.md) · [Українська](README.uk.md) · [Tiếng Việt](README.vi.md) · [Polski](README.pl.md) · [Bahasa Indonesia](README.id.md) · **ไทย**

ใช้ Tripo Studio MCP ลดโพลิกอนของหินแล้วเปรียบเทียบฐานและยอดใน Unity จำนวนสามเหลี่ยมลดจาก 17,924 เหลือ 2,084 รูป ค่า IoU ของกรอบฐานแนวนอนเท่ากับ 99.89%

| LOD 0 · 17,924 △ | LOD 1 · 2,084 △ |
|:--:|:--:|
| ![Near rock cluster](docs/lod0.jpg) | ![Far rock cluster](docs/lod1.jpg) |

## รันตัวอย่างบนเครื่อง

คัดลอก Assets/RockLOD ไปยังโปรเจกต์ใหม่ที่ใช้ระบบเรนเดอร์ในตัว หลังนำเข้าให้เลือกเมนูด้านล่างแล้วลากพรีแฟบลงในฉาก

`Tools → Grounded Rock LOD → Build sample`

## สิ่งที่ต้องตรวจสอบ

เลื่อนกล้องออกเพื่อตรวจยอดหินและก้อนหินเล็ก ๆ เมชสำหรับการชนแบบคงที่ต้องอยู่ที่เดิม

**88.4% ↓**　·　IoU **99.278%**　·　2.2567 × 1.8148 × 2.4000 m　·　Tuanjie 1.10.4

[ผลการวัด](docs/results.md) · [ขั้นตอนและการแก้ปัญหา](docs/workflow.md) · [คำแนะนำสำหรับเอเจนต์](SKILL.md)

## สร้างโมเดลของคุณเอง

เมื่อติดตั้งเครื่องมือแล้วจะรันตัวอย่างแบบออฟไลน์ได้ หากต้องการสร้างโมเดลใหม่ ให้ใช้ Tripo Studio MCP ในเอเจนต์ที่รองรับ วางคำขอด้านล่างเฉพาะเมื่อยังไม่ได้เชื่อมต่อ

```text
Install Tripo Studio MCP for me. Install the Skill from https://github.com/Tripo-Developer/Tripo-Studio-MCP and connect to https://msapi.tripo3d.ai/mcp using OAuth. Open the browser for sign-in, then verify the tools are available.
```

เข้าสู่ระบบผ่านเบราว์เซอร์แล้วตรวจสอบรายการเครื่องมือ ยืนยันข้อมูลนำเข้าและจำนวนเครดิตโดยประมาณก่อนเริ่มงานบนคลาวด์ อย่าส่งข้อมูลเข้าสู่ระบบในแชต

[Tripo Studio MCP · วิธีเชื่อมต่อ](https://studio.tripo3d.ai/mcp?utm_source=github&utm_medium=referral&utm_campaign=geo_2027w01&utm_content=m14_b_readme_v1) · [ตัวอย่างที่สร้างด้วย AI](NOTICE.md) · [JSON](docs/run.json)
