# Công cụ và quy trình phát triển

**Ngày kiểm tra:** 09/12/2026

## Công cụ chính

| Công cụ | Phiên bản/trạng thái | Vai trò |
|---|---|---|
| Unity | Unity 6 | Engine, URP, Android build, gameplay và scene assembly |
| Unity Agent Plugin | 0.1.10-beta, đã cài | Skill chính thức của Unity dành cho Codex |
| Blender | 5.3.0, đã cài | Blockout, modeling, UV, LOD, collider, animation và export |
| Blender Agent Skills | 1.4.3, đã cài | Quy trình Blender cho Codex |
| uv/uvx | 0.13.13, đã cài | Chạy Blender MCP bridge |
| mcp-for-blender | Đã cài và cấu hình | Kết nối local giữa Codex và Blender đang mở |

## Nguồn cài đặt

- Unity plugin: `Unity-Technologies/unity-agent-plugin`
- Blender skills: `EL4CTEO/blender-skills`
- Blender bridge: `ahujasid/mcp-for-blender`
- Blender: gói `BlenderFoundation.Blender` từ winget
- uv: gói `astral-sh.uv` từ winget

`mcp-for-blender` là dự án cộng đồng, không thuộc Blender Foundation. Bridge chỉ nên được bật khi đang thực hiện công việc Blender và không nên mở ra mạng công cộng.

## Đường dẫn quan trọng trên máy hiện tại

```text
Blender:
C:\Program Files\Blender Foundation\Blender 5.3\blender.exe

Blender MCP add-on:
C:\Users\Htran\AppData\Roaming\Blender Foundation\Blender\5.3\scripts\addons\blender_mcp.py

Unity Codex plugin:
C:\Users\Htran\.codex\plugins\cache\unity-agent-plugin\unity\0.1.10-beta

Blender Agent Skills plugin:
C:\Users\Htran\.codex\plugins\cache\blender-agent-skills\blender-agent-skills\1.4.3
```

## Mở một phiên Blender có bridge

1. Mở Blender 5.3.
2. Trong 3D Viewport, nhấn `N` để mở sidebar.
3. Chọn thẻ **MCP for Blender**.
4. Kiểm tra add-on đang bật.
5. Nhấn **Start MCP Server** nếu server chưa chạy.
6. Chỉ chạy một MCP server cho một phiên Blender.
7. Lưu `.blend` vào thư mục project trước khi thực hiện thay đổi lớn.

Add-on đã được bật và preferences đã được lưu bằng Blender background mode. Cấu hình Codex có MCP server toàn cục tên `blender`, chạy qua `uvx mcp-for-blender`.

## Quy trình mỹ thuật

```text
ImageGen concept
    ↓
ART_DIRECTION.md được duyệt
    ↓
Blender blockout theo mét thật
    ↓
Asset QA và preview nhiều góc
    ↓
Xuất FBX/GLB sang Unity
    ↓
Unity gameplay/camera review
    ↓
Blender refinement
    ↓
Unity URP look development
    ↓
Android profiling
```

## Skill Blender sử dụng cho project

- `blender-core`: điểm bắt đầu và định tuyến workflow.
- `blender-scene-setup`: unit, naming, collection và asset library.
- `blender-environment-kits`: terrain, modular environment và scatter.
- `blender-stylized-npr`: ngôn ngữ stylized.
- `blender-pbr-materials`: material PBR.
- `blender-texturing`: texture và lớp wear nhẹ.
- `blender-retopology-uv`: topology và UV.
- `blender-game-optimization`: triangle budget, LOD và draw call.
- `blender-export-pipelines`: xuất sang Unity.
- `blender-lighting-lookdev`: preview và turntable.
- `blender-asset-qa`: kiểm tra bắt buộc trước khi duyệt asset.

## Quy tắc an toàn

- Commit hoặc tạo bản sao trước thay đổi scene lớn.
- Xác nhận đúng file `.blend` và đúng Unity project trước khi Codex ghi dữ liệu.
- Không chạy bridge trên địa chỉ mạng công cộng.
- Không nhập API key hoặc thông tin nhạy cảm vào scene, script hoặc chat.
- Asset bên ngoài phải ghi nguồn và license.
- Luôn kiểm tra trực quan output; báo cáo tự động không thay thế việc nhìn asset.
- Không xuất đè asset đã duyệt nếu chưa có phiên bản hoặc bản sao.

## Bước tiếp theo

Tạo Blender blockout đầu tiên theo [ART_DIRECTION.md](ART_DIRECTION.md), gồm mặt bằng 55 × 45 mét, 10 cây placeholder, nhà gia đình, nhà sơ chế, kho, khu rửa/cân, bãi xe, cổng và hai tuyến đường.

