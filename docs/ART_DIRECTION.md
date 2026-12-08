# Định hướng mỹ thuật — Mùa Vải Thanh Hà

**Phiên bản:** 0.1  
**Ngày chốt hướng ban đầu:** 09/12/2026  
**Trạng thái:** Dùng cho visual prototype và Blender blockout  
**Mục tiêu kỹ thuật:** Unity 6, URP, Android

---

## 1. Tuyên bố định hướng

Phong cách được chọn là **stylized low-poly ấm áp kết hợp ánh sáng bán hiện thực**.

Hình khối và mức độ chi tiết phải đủ đơn giản để sản xuất theo module, chạy tốt trên Android và dễ tạo nhiều biến thể trang trí. Ánh sáng, độ ẩm, chiều sâu không khí và vật liệu được xử lý tinh tế hơn để cảnh quan không có cảm giác như đồ chơi nhựa.

Mục tiêu cảm xúc:

> Một buổi sáng mùa hè sau cơn mưa nhẹ tại vườn vải Thanh Hà: cây lá xanh dày, quả đỏ hồng nổi bật, mặt đất còn ẩm, ánh nắng ấm xuyên qua tán cây và khu sơ chế bắt đầu nhộn nhịp.

---

## 2. Hình ảnh mục tiêu

### Mục tiêu gameplay

![Mục tiêu hình ảnh gameplay](images/art-direction/gameplay-visual-target.png)

Ảnh này là tham chiếu chính cho:

- Góc nhìn thứ nhất.
- Mức độ cách điệu.
- Màu sắc vườn vải.
- Ánh sáng buổi sáng.
- Quan hệ giữa vườn, nhà, khu sơ chế và xe vận chuyển.
- Mức độ chi tiết mong muốn của vật thể gần camera.

Không sao chép nguyên trạng số lượng vũng nước, mật độ lá hoặc kiến trúc trong ảnh. Scene thật phải tuân theo ngân sách hiệu năng và bố cục gameplay.

### Mặt bằng tham chiếu

![Mặt bằng tham chiếu](images/art-direction/farm-layout-reference.png)

Ảnh này dùng để định hướng phân khu, không phải bản vẽ kỹ thuật cuối cùng.

### Ngôn ngữ asset

![Bảng phong cách asset](images/art-direction/asset-style-board.png)

Ảnh này khóa ngôn ngữ chung cho cây, quả, công cụ, sọt, thùng, xe, nhà, khu sơ chế và vật liệu.

---

## 3. Nguyên tắc hình khối

- Tỷ lệ tổng thể gần thực tế, không dùng nhân vật hoặc kiến trúc chibi.
- Silhouette rõ, dễ nhận biết trên màn hình điện thoại.
- Cạnh được bevel nhẹ và nhất quán; tránh cạnh sắc tuyệt đối.
- Khối lớn quyết định hình dáng, chi tiết nhỏ chỉ dùng ở khoảng nhìn gần.
- Vật thể sản xuất theo module và dùng lại được.
- Bất đối xứng nhẹ giúp vật thể có cảm giác được sử dụng nhưng không làm scene lộn xộn.
- Tránh hình học cực nhỏ, hoa văn dày và bề mặt nhiều nhiễu.

### Mức độ cách điệu

- Cây và tán lá: cách điệu mạnh hơn vật dụng.
- Nhà và xe: tỷ lệ thực tế, giản lược chi tiết.
- Công cụ trong tay: chi tiết cao nhất vì luôn gần camera.
- Nhân vật: hình khối thân thiện, tỷ lệ người lớn tự nhiên.
- Quả vải: bề mặt đặc trưng nhưng không mô phỏng từng gai bằng geometry.

---

## 4. Bảng màu

### Màu chủ đạo

- Đỏ san hô và hồng đỏ: quả vải, điểm nhấn tương tác.
- Xanh lá đậm: khối tán chính.
- Xanh lá trung tính: lá ở khoảng giữa.
- Xanh vàng: lá non và vùng bắt sáng.
- Vàng nâu: đất và ánh nắng.
- Đỏ đất nung: mái ngói.
- Be tre: sọt, giỏ và vật liệu tự nhiên.
- Xanh rêu trầm: xe và thiết bị kim loại.
- Trắng kem cũ: tường nhà và găng tay mặc định.

### Quy tắc sử dụng màu

- Quả vải là màu bão hòa nhất trong gameplay.
- Môi trường sử dụng màu trầm hơn để vật tương tác nổi bật.
- Vật phẩm IAP có thể đa dạng màu nhưng không dùng neon phá vỡ bảng màu.
- Đối tượng có thể tương tác không chỉ dựa vào màu; phải có silhouette hoặc highlight hỗ trợ.

---

## 5. Vật liệu

Phong cách dùng hand-painted PBR đơn giản:

- Mảng màu lớn, chuyển sắc nhẹ.
- Roughness rõ giữa gỗ, kim loại, vải, lá và nhựa.
- Vết cũ vừa phải tại cạnh hoặc vùng thường chạm.
- Không dùng texture nhiễu dày để giả chi tiết.
- Hạn chế bề mặt quá bóng.
- Mặt đất ẩm có phản chiếu nhẹ, không biến cả sân thành gương.

### Ngân sách texture ban đầu

- Asset nhỏ: 256–512 px hoặc dùng atlas.
- Asset trung bình: 512–1024 px.
- Hero asset gần camera: tối đa 2048 px khi thực sự cần.
- Nhà modular: atlas dùng chung.
- Cây và lá: atlas dùng chung, ưu tiên batching.
- Biến thể IAP: ưu tiên đổi material, mask và decal thay vì texture hoàn toàn mới.

---

## 6. Ánh sáng và không khí

### Thiết lập mục tiêu

- Thời điểm mặc định: sáng sớm.
- Nắng ấm từ góc thấp hoặc trung bình.
- Bóng mềm vừa phải, vẫn đủ chỉ hướng.
- Ambient xanh nhẹ từ bầu trời và tán lá.
- Atmospheric depth nhẹ để phân tách các lớp vườn.
- Đất và lá có dấu hiệu vừa qua mưa.

### Giới hạn mobile

- Một directional light chính.
- Hạn chế additional realtime lights.
- Ưu tiên baked lighting cho nhà và khu sơ chế khi phù hợp.
- Dùng reflection probe có kiểm soát.
- Post-processing nhẹ; không dùng depth of field trong gameplay.
- Vũng nước là decal hoặc mesh đơn giản, số lượng giới hạn.

---

## 7. Bố cục vertical slice

Khu vực mẫu có diện tích khởi điểm khoảng **55 × 45 mét** và gồm:

- 10–12 cây vải.
- Hai hoặc ba hàng cây với hành lang di chuyển rõ.
- Một tuyến đường vòng qua vườn.
- Một lối phụ quay về khu sơ chế.
- Nhà gia đình đặt lệch trục trung tâm.
- Khu sơ chế nhìn thấy được từ phần lớn vườn.
- Khu rửa và cân nằm giữa vườn và bàn phân loại.
- Kho nhỏ cạnh khu đóng gói.
- Bãi đỗ riêng cho xe ba bánh.
- Cổng chính phục vụ giao hàng.
- Cổng hoặc đường khóa dẫn đến xưởng chế biến tương lai.

### Điều chỉnh so với ảnh tham chiếu

- Loại bỏ cây chuối nổi bật để cây vải giữ vai trò chính.
- Giảm số vũng nước.
- Tăng khoảng trống quanh các cây gần camera.
- Đặt khu rửa sát nhà sơ chế hơn.
- Tạo lối xe riêng tới kho và xưởng tương lai.
- Giữ nhà gia đình nhỏ, mộc và có dấu vết sử dụng.
- Thay đổi kích thước, màu và sản lượng giữa các cây.

---

## 8. Cây vải và hệ thống tán lá

Cây vải là asset trung tâm và cũng là rủi ro hiệu năng lớn nhất.

```text
Cây vải
├── Thân và cành chính: mesh tĩnh
├── Tán xa: cụm lá lớn
├── Tán gần: một số cụm lá chi tiết
├── Chùm trang trí: không tương tác
└── Chùm gameplay: số lượng giới hạn, có tương tác
```

Quy tắc:

- Không mô phỏng từng lá và từng quả bằng rigidbody.
- Chỉ chùm đang được thao tác mới bật vật lý đầy đủ.
- Tán gần camera có cơ chế fade hoặc tách nhẹ để không che tầm nhìn.
- Dùng LOD, instancing và culling.
- Chùm vải phải đọc rõ ở khoảng cách tương tác mà không cần outline dày.
- Tạo ít nhất ba biến thể tán và hai biến thể thân để tránh lặp hình.

---

## 9. Kiến trúc và cảnh vật

### Nhà gia đình

- Mái ngói đất nung.
- Tường kem đã cũ nhẹ.
- Cửa gỗ, hiên thấp, tỷ lệ khiêm tốn.
- Có thể ghép từ module tường, cửa, cửa sổ, mái, cột và bậc.

### Khu sơ chế

- Kết cấu gỗ hoặc kim loại đơn giản.
- Mái tôn hoặc kết hợp một phần mái ngói.
- Mặt bằng mở, dễ nhìn và dễ di chuyển.
- Bàn, cân, sọt và thùng có vị trí chức năng rõ ràng.

### Vật thể phụ

- Sọt tre và giỏ đeo.
- Thùng nhựa màu hạn chế.
- Thùng carton.
- Pallet.
- Bàn phân loại.
- Cân đồng hồ và cân điện tử.
- Giá, vòi nước, khay và biển tên.

Tránh chất đầy vật trang trí không phục vụ gameplay.

---

## 10. Góc nhìn thứ nhất

Hai bàn tay, găng và công cụ là hero assets:

- Silhouette găng rõ và không chiếm quá nhiều màn hình.
- Kéo màu đỏ là nhận diện mặc định.
- Animation có anticipation và follow-through nhẹ.
- Không để công cụ che mục tiêu cắt.
- FOV và vị trí tay phải được kiểm tra trên màn hình điện thoại thực.
- Skin IAP dùng chung rig, animation và hitbox.

---

## 11. Nhân vật

- Tỷ lệ người lớn tự nhiên, cách điệu vừa phải.
- Khuôn mặt đơn giản, thân thiện, không cần chi tiết điện ảnh.
- Trang phục lao động thực tế, màu trầm và dễ phân vai.
- Animation ưu tiên đọc rõ công việc hơn chuyển động phức tạp.
- Không sử dụng giọng địa phương hoặc trang phục truyền thống như yếu tố gây cười.

---

## 12. IAP trang trí

Vật phẩm trả phí phải giữ nguyên rig, collider, hitbox và chỉ số.

Ưu tiên sản xuất theo thứ tự:

1. Màu và vật liệu găng tay.
2. Sơn và decal xe.
3. Màu mái, tường, cửa và biển tên nhà.
4. Sọt, kéo và công cụ.
5. Đèn, hàng rào, cổng và trang trí sân.

Các biến thể không được phát sáng mạnh, làm nổi bật mục tiêu hoặc tạo lợi thế quan sát.

---

## 13. Những điều cần tránh

- Photorealism hoặc asset scan không đồng nhất.
- Chất liệu bóng như nhựa đồ chơi.
- Màu neon và hiệu ứng phát sáng quá mức.
- Kiến trúc fantasy, resort hoặc biệt thự quá lớn.
- Dùng ruộng lúa, cây cọ, chùa hoặc nón lá như ký hiệu Việt Nam bắt buộc.
- Tán lá che kín camera.
- Quá nhiều chi tiết không tương tác.
- Mọi cây có hình dáng và sản lượng giống nhau.
- Ánh sáng điện ảnh làm mất khả năng đọc gameplay.

---

## 14. Quy trình Blender → Unity

```text
Concept được duyệt
       ↓
Blender blockout theo mét thật
       ↓
Xuất FBX/GLB kiểm tra trong Unity
       ↓
Duyệt tỷ lệ, camera và đường đi
       ↓
Blender refine + UV + LOD + collider
       ↓
Unity material + lighting + prefab
       ↓
Kiểm tra Android
       ↓
Tối ưu và duyệt hình ảnh cuối
```

### Quy ước ban đầu

- 1 Blender unit = 1 mét.
- Áp dụng transform trước khi xuất.
- Pivot đặt theo chức năng sử dụng.
- Tên asset có tiền tố theo loại, ví dụ `SM_`, `SK_`, `T_`, `M_`, `PF_`.
- Collider đơn giản, tách khỏi mesh hiển thị khi cần.
- Mọi asset phải có ảnh kiểm tra nhiều góc và báo cáo triangle/material trước khi duyệt.
- Asset phải được kiểm tra trực quan trong Unity, không chỉ trong Blender.

---

## 15. Blockout đầu tiên

Blockout đầu tiên cần tạo:

- Mặt bằng 55 × 45 mét.
- 10 cây placeholder.
- Nhà gia đình.
- Nhà sơ chế.
- Kho nhỏ.
- Khu rửa/cân.
- Bãi xe.
- Hai tuyến đường đi.
- Cổng chính và cổng mở rộng.
- Một xe ba bánh dạng khối.

Blockout chỉ dùng vật liệu màu phẳng. Chưa dựng chi tiết, UV cuối, texture cuối hoặc IAP trước khi tỷ lệ và luồng di chuyển được duyệt trong Unity.

---

## 16. Tiêu chí duyệt visual prototype

- Nhận ra vườn vải và bối cảnh Việt Nam mà không cần chữ giải thích.
- Quả vải luôn là điểm nhấn dễ nhìn.
- Người chơi xác định được vườn, khu sơ chế, nhà và bãi xe trong vài giây.
- Camera không bị tán lá che quá mức.
- Asset gần và xa có mức chi tiết hợp lý.
- Ánh sáng đẹp nhưng không che mục tiêu gameplay.
- Scene giữ tốc độ khung hình mục tiêu trên Android tầm trung.
- Các asset trông như thuộc cùng một game.

---

## 17. Nguồn ảnh và trạng thái sử dụng

Ba ảnh trong tài liệu được tạo bằng công cụ ImageGen tích hợp để làm concept nội bộ. Chúng là tài liệu tham chiếu thiết kế, không phải texture hoặc asset 3D đưa trực tiếp vào bản phát hành.

