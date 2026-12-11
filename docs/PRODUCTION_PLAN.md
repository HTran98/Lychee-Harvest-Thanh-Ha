# Kế hoạch sản xuất — Lychee Harvest: Thanh Hà

## Mục tiêu

Tạo game mô phỏng thu hoạch vải thiều góc nhìn thứ nhất cho Android bằng Unity 6.

Vòng chơi: Bẻ cành vải → loại bỏ lá → đóng gói → bán → nâng cấp → mở khóa chế biến.

IAP chỉ bán vật phẩm trang trí bằng tiền tệ cao cấp riêng, không tạo lợi thế gameplay.

## Nguyên tắc

- Làm vertical slice chơi được trước khi mở rộng nội dung.
- Blender dùng cho tài sản 3D; Unity dùng cho scene, gameplay, UI, âm thanh và build Android.
- Mỗi giai đoạn có tiêu chí hoàn thành và điểm khôi phục bằng Git.
- Chỉ yêu cầu xác nhận cho lựa chọn thẩm mỹ lớn, điều khoản/tài khoản, chi phí, xuất bản hoặc đổi phạm vi.
- Tối ưu cho Android tầm trung: hình khối rõ, ít vật liệu, LOD và ánh sáng tiết kiệm.

## Trạng thái

- [x] Game design và art direction.
- [x] Blender cùng bộ kỹ năng Blender/Unity.
- [x] Blockout 55 × 45 m và kiểm tra ở tầm mắt người chơi.
- [x] Tinh chỉnh/QA blockout v03.
- [x] Xuất blockout geometry/collision chuẩn Unity và kiểm tra round-trip.
- [x] Tạo project Unity 6 URP Android và scene kiểm thử.
- [x] First-person movement, collider, lighting và visual baseline.
- [x] Prototype bẻ cành → bỏ lá → đóng gói → bán → restart.

## Giai đoạn 1 — Khóa blockout và chuyển giao

1. Chuẩn hóa collection, tên, pivot, scale và vật liệu.
2. Tách nhóm mặt đất, kiến trúc, cây, trạm thao tác, đạo cụ và collision.
3. Tạo collision proxy đơn giản.
4. Xuất FBX chuẩn Unity theo mét, apply transform và đúng trục.
5. Kiểm tra bằng cách import lại, tạo báo cáo QA và ảnh overview.

Hoàn thành khi FBX đúng kích thước 55 × 45 m, không lỗi normal/scale và collision rõ ràng.

## Giai đoạn 2 — Nền tảng Unity 6 Android

1. Kiểm tra Unity CLI, Editor, đăng nhập, license và điều khoản.
2. Tạo/mở Unity 6 URP 3D với Android module.
3. Thiết lập Git ignore, cấu trúc thư mục và package tối thiểu.
4. Cấu hình URP Mobile, input, quality tier và scene bootstrap.
5. Import FBX, dựng scene Farm_Blockout.
6. Tạo First Person Controller tạm, collider và spawn.
7. Chạy Play Mode, kiểm tra console và hình ảnh scene.

Hoàn thành khi người chơi đi được toàn bộ khu đất và scene không có console error.

## Giai đoạn 3 — Vertical slice gameplay

1. Tương tác raycast dùng interface chung.
2. Cây vải có trạng thái và điểm thu hoạch.
3. Bẻ, cầm và đặt cành.
4. Bàn loại lá.
5. Trạm đóng gói tạo thùng hàng.
6. Điểm bán, tiền mềm và HUD.
7. Mục tiêu ngày, kết thúc ngày và restart.
8. Save/load cục bộ.

Hoàn thành khi chơi trọn vòng thu hoạch đến bán với mục tiêu nhìn thấy được.

## Giai đoạn 4 — Bộ mỹ thuật môi trường

1. Modular kit nhà Thanh Hà: tường, mái, hiên, cửa và cột.
2. Cây vải modular: thân, cành, lá, quả; LOD0–LOD2.
3. Trạm rửa, bàn, cân, sọt, thùng và xe chở.
4. Vật liệu stylized cho đất, cỏ, bê tông, gỗ, mái, lá và quả.
5. Ánh sáng ban ngày, fog nhẹ và color grading.
6. Set dressing có kiểm soát.

## Giai đoạn 5 — Kinh tế, nâng cấp và nhân công

1. Giá bán, chất lượng và cân bằng thời gian.
2. Cửa hàng công cụ bằng tiền mềm.
3. Nâng cấp kho, đóng gói và vận chuyển.
4. NPC nhân công với NavMesh.
5. Khu chế biến và các sản phẩm từ vải.

## Giai đoạn 6 — UI, âm thanh và cảm giác thao tác

1. HUD, menu, cài đặt và accessibility cơ bản.
2. Âm thanh môi trường và thao tác.
3. Animation tay/công cụ góc nhìn thứ nhất.
4. Haptic, camera feedback và VFX nhẹ.
5. Hướng dẫn ngày đầu.

## Giai đoạn 7 — Cosmetic catalog và IAP

1. Catalog cho găng tay, nhà, màu xe và trang trí.
2. Tiền cao cấp tách khỏi tiền gameplay.
3. Preview, equip, ownership và save.
4. Unity IAP cho Google Play, restore và receipt.
5. Kiểm tra cosmetic không sửa thông số gameplay.

Cổng xác nhận: tài khoản Play Console, product IDs, giá và giao dịch sandbox.

## Giai đoạn 8 — Tối ưu và phát hành Android

1. Profile CPU/GPU/RAM trên máy tầm trung.
2. LOD, batching, texture compression, light baking và occlusion.
3. Quality presets, FPS, nhiệt độ và pin.
4. Kiểm thử save, lifecycle, tỉ lệ màn hình và mất mạng.
5. AAB ký số, store assets, privacy và closed testing.

Cổng xác nhận: ký build, upload Google Play và phát hành.

## Thứ tự thực hiện ngay

1. [x] Hoàn thiện Giai đoạn 1 và xuất FBX geometry/collision.
2. [x] Kiểm tra môi trường Unity/giấy phép và tạo nền tảng Giai đoạn 2.
3. [x] Import blockout, tạo scene và bộ điều khiển góc nhìn thứ nhất.
4. [x] Bắt đầu Giai đoạn 3 bằng tương tác và một cây vải thử nghiệm.
5. [x] Mở rộng vertical slice: 6 điểm thu hoạch, cầm/đặt/nhặt cành và lưu tiền cục bộ.
6. [x] Tạo asset cây vải modular đầu tiên trong Blender, xuất FBX, tạo prefab URP và thay 10 cây placeholder trong Unity.
7. [ ] Tối ưu cây prototype: gộp renderer theo material, tạo LOD1–LOD2 và đưa chùm quả ra vùng đọc rõ trong góc nhìn gameplay.
