# Tài liệu thiết kế game — Mùa Vải Thanh Hà

**Phiên bản:** 0.1  
**Ngày cập nhật:** 09/12/2026  
**Trạng thái:** Tiền sản xuất  
**Nền tảng:** Android  
**Công nghệ:** Unity 6  
**Chế độ:** Chơi đơn, ưu tiên ngoại tuyến  
**Góc nhìn:** Thứ nhất

**Tài liệu mỹ thuật liên quan:** [ART_DIRECTION.md](ART_DIRECTION.md)

---

## 1. Tóm tắt sản phẩm

**Mùa Vải Thanh Hà** là game mô phỏng công việc kết hợp quản lý nhẹ và incremental automation. Người chơi kế thừa một vườn vải nhỏ của gia đình tại Thanh Hà, trực tiếp thu hoạch từng chùm vải, loại bỏ lá và cành thừa, phân loại, cân, đóng gói rồi lựa chọn đầu ra phù hợp.

Từ công việc thủ công ban đầu, người chơi từng bước mua công cụ, thuê nhân công, xây kho lạnh, phát triển dây chuyền sơ chế và mở xưởng tạo ra các sản phẩm từ vải. Mục tiêu dài hạn là biến vườn nhà thành một hợp tác xã hiện đại nhưng vẫn giữ được bản sắc địa phương.

### Elevator pitch

> Thu hoạch từng chùm vải bằng tay, biến một vườn cây gia đình thành hệ thống sản xuất hiện đại, và tìm đầu ra tốt nhất cho từng quả vải trước khi mùa vụ kết thúc.

### Đối tượng người chơi

- Người thích game mô phỏng công việc, dọn dẹp và thu hoạch.
- Người thích tiến trình nâng cấp và tự động hóa dễ hiểu.
- Người chơi mobile muốn trải nghiệm thư giãn trong các phiên ngắn.
- Người quan tâm tới bối cảnh làng quê và nông sản Việt Nam.

---

## 2. Chất liệu và bản sắc Thanh Hà

Vải thiều Thanh Hà là đặc sản gắn với vùng đất xứ Đông. Sản phẩm được bảo hộ chỉ dẫn địa lý và có mùa thu hoạch tập trung trong khoảng tháng 5 đến tháng 7. Cây vải tổ tại thôn Thúy Lâm là biểu tượng văn hóa quan trọng của vùng.

Đặc điểm được sử dụng làm chất liệu cho game:

- Quả có vỏ hồng hoặc đỏ tươi, cùi trắng trong, giòn, mọng nước, hạt nhỏ và thơm nhẹ.
- Các trà vải nối tiếp nhau gồm u trứng trắng, u trứng gai, u hồng, u thâm, tàu lai và vải thiều chính vụ.
- Vải sớm có sản lượng thấp và giá cao; chính vụ có sản lượng lớn và tạo áp lực tiêu thụ nhanh.
- Quả nhiều nước, dễ giảm chất lượng hoặc lên men nên bảo quản, vận chuyển và chế biến có vai trò quan trọng.
- Các đầu ra thực tế gồm bán tươi, vải sấy, long vải, nước ép, siro, mứt, vải nước đường, giấm và rượu vải.
- Thị trường chất lượng cao yêu cầu truy xuất nguồn gốc, vùng trồng và quy trình sản xuất, đóng gói phù hợp.

Game mô phỏng có chọn lọc nhằm tạo trải nghiệm vui và dễ tiếp cận. Các chứng nhận, thị trường và quy trình chuyên môn sẽ được giải thích là phiên bản giản lược, không thay thế thông tin kỹ thuật thực tế.

---

## 3. Trụ cột thiết kế

### 3.1. Thao tác thỏa mãn

Cắt đúng cuống, tuốt lá, đặt vải vào sọt, cân đủ khối lượng và đóng nắp thùng đều phải có phản hồi hình ảnh, âm thanh và rung rõ ràng.

### 3.2. Tiến triển nhìn thấy được

Mỗi nâng cấp tạo ra thay đổi trực quan: từ kéo cũ và sọt tre đến kéo trợ lực, xe kéo, băng chuyền, kho lạnh và dây chuyền đóng gói.

### 3.3. Bản sắc địa phương

Vườn vải, đường làng, bờ sông, mái ngói, sọt tre, tiếng ve, chợ thu mua và không khí mùa vụ phải tạo nên một bối cảnh Việt Nam dễ nhận ra nhưng không bị cường điệu thành khuôn mẫu.

### 3.4. Áp lực nhẹ

Độ tươi, thời hạn hợp đồng và biến động giá tạo quyết định chiến thuật nhưng không dẫn đến game over. Sai sót làm giảm lợi nhuận hoặc cấp chất lượng thay vì xóa tiến trình.

### 3.5. Tự động hóa không thay thế người chơi

Nhân công và máy móc giải phóng các thao tác lặp lại, đồng thời mở ra hợp đồng lớn và các quyết định quản lý phức tạp hơn. Người chơi luôn còn hoạt động trực tiếp có giá trị.

---

## 4. Vòng lặp gameplay

### Vòng lặp chính

```text
Nhận và lựa chọn đơn hàng
        ↓
Chọn khu vườn và giống vải
        ↓
Cắt, hứng và vận chuyển chùm vải
        ↓
Bỏ lá, cành thừa và quả hỏng
        ↓
Phân loại theo chất lượng
        ↓
Cân, đóng gói và dán tem
        ↓
Bán tại chợ, siêu thị hoặc xuất khẩu
        ↓
Mua công cụ, thuê người và mở rộng sản xuất
        ↓
Bảo quản hoặc chế biến phần vải phù hợp
```

Một vòng chơi cơ bản dự kiến kéo dài 3–7 phút. Một ngày trong game kéo dài khoảng 10–15 phút và có thể kết thúc sớm.

### Vòng lặp dài hạn

1. Hoàn thành mùa vụ.
2. Tăng danh tiếng và năng lực sản xuất.
3. Mở thêm vườn, giống vải và thị trường.
4. Xây kho và xưởng chế biến.
5. Tối ưu nhân công, thiết bị và đầu ra.
6. Khôi phục vườn gia đình và tổ chức lễ hội mùa vải.

---

## 5. Điều khiển Android

- Joystick ảo ở nửa trái để di chuyển.
- Vuốt nửa phải để xoay camera.
- Tâm ngắm lớn, hỗ trợ bắt dính vào đối tượng gần nhất.
- Chạm để tương tác nhanh.
- Giữ để thực hiện công việc liên tục.
- Vuốt theo hướng để cắt hoặc tuốt lá.
- Nút đổi công cụ và bảng xem nhanh tải trọng giỏ.

### Hỗ trợ tiếp cận

- Tự động tiến tới đối tượng gần.
- Tùy chọn giữ thao tác tự động.
- Điều chỉnh độ nhạy camera.
- Tắt rung và rung camera.
- Chế độ thuận tay trái.
- Chế độ đồ họa cho thiết bị cấu hình thấp.

Người chơi không phải nhắm chính xác vào cuống nhỏ. Hệ thống làm nổi bật điểm cắt và hỗ trợ tương tác khi tâm ngắm ở gần.

---

## 6. Thu hoạch

Mỗi chùm vải có các thuộc tính:

- Giống vải.
- Độ chín.
- Khối lượng.
- Độ tươi.
- Mức độ nguyên vẹn.
- Tỷ lệ lá và cành.
- Tình trạng sâu bệnh hoặc dập.

### Trạng thái trực quan

- Xanh hoặc hồng nhạt: chưa chín, giá thấp.
- Hồng đỏ: đạt chuẩn.
- Đỏ sẫm: ngọt nhưng nhanh giảm chất lượng.
- Nâu hoặc dập: chuyển sang chế biến hoặc loại bỏ.

### Cắt chùm

Chất lượng thao tác phụ thuộc vào vị trí cắt, khả năng hứng chùm và va chạm khi đưa vào giỏ. Các công cụ cao cấp hơn giúp thao tác nhanh và an toàn hơn nhưng vẫn được mua hoàn toàn bằng tiền gameplay.

### Vận chuyển

Tiến trình phương tiện gồm sọt cầm tay, giỏ đeo lưng, xe đẩy, xe kéo nhỏ và thùng vận chuyển. Chất quá đầy hoặc di chuyển mạnh có thể tăng nhẹ tỷ lệ dập.

---

## 7. Sơ chế và phân loại

### Sơ chế thủ công

Người chơi đặt chùm vải lên bàn, bẻ lá lớn, cắt cành thừa, loại quả hỏng và chuyển sản phẩm đạt chuẩn lên cân. Chuỗi thao tác chính xác tạo combo và thưởng nhỏ về tốc độ.

### Sơ chế bán tự động

- Bàn xoay đưa sản phẩm đến vị trí làm việc.
- Nhân công phụ trách một hoặc nhiều công đoạn.
- Máy thổi loại lá rời.
- Băng chuyền phân loại theo màu và kích thước.
- Người chơi xử lý ngoại lệ và kiểm tra chất lượng.

### Cấp chất lượng

| Cấp | Đặc điểm | Đầu ra chính |
|---|---|---|
| Đặc biệt | Đồng đều, đẹp, không dập | Hộp quà, xuất khẩu |
| Loại 1 | Chất lượng và ngoại hình tốt | Siêu thị |
| Loại 2 | Ngoại hình trung bình | Chợ địa phương |
| Chế biến | Nhỏ hoặc quá chín nhưng còn tốt | Xưởng chế biến |
| Loại bỏ | Thối, sâu bệnh hoặc lên men | Không sử dụng |

Quả không đạt ngoại hình vẫn có giá trị chế biến, khuyến khích giảm lãng phí.

---

## 8. Đóng gói và thị trường

### Hình thức đóng gói

- **Chợ địa phương:** sọt lớn, nhanh và chi phí thấp.
- **Siêu thị:** hộp nhỏ, đồng đều, có tem truy xuất.
- **Hộp quà:** khay đẹp, dùng quả loại đặc biệt.
- **Xuất khẩu:** chất lượng cao, đúng khối lượng, tem và điều kiện bảo quản.

Minigame đóng gói yêu cầu chọn bao bì, xếp sản phẩm, cân đúng phạm vi, dán tem và đóng thùng. Khi đạt đủ kinh nghiệm, người chơi có thể lưu công thức để tự động hóa.

### Khách hàng

| Khách hàng | Yêu cầu | Lợi nhuận | Rủi ro |
|---|---|---:|---|
| Thương lái | Số lượng lớn | Thấp–trung bình | Thấp |
| Chợ huyện | Nhiều cấp chất lượng | Trung bình | Giá biến động |
| Siêu thị | Loại 1, đóng hộp | Khá | Phạt giao trễ |
| Cửa hàng quà | Loại đặc biệt | Cao | Số lượng nhỏ |
| Nhà máy | Vải chế biến | Thấp | Giúp tiêu thụ hàng quá chín |
| Xuất khẩu | Tiêu chuẩn cao | Rất cao | Yêu cầu nghiêm ngặt |

Giá chịu ảnh hưởng bởi giai đoạn mùa vụ, thời tiết, nguồn cung, chất lượng, danh tiếng và quan hệ hợp đồng.

---

## 9. Công cụ và nâng cấp

### Thu hoạch

Kéo cũ → kéo thép → kéo cán dài → kéo trợ lực → kéo có giỏ hứng; thang tre → thang nhôm → sàn thu hoạch.

### Vận chuyển

Sọt tre → giỏ đeo lưng → xe cút kít → xe kéo tay → xe điện mini → máy kéo và rơ-moóc.

### Sơ chế

Bàn gỗ → bàn có khay → bàn xoay → máy thổi lá → băng chuyền → máy phân loại quang học.

### Đóng gói

Cân đồng hồ → cân điện tử → máy in tem → máy đóng hộp → dây chuyền đóng gói → hệ thống xếp pallet.

### Bảo quản

Quạt thông gió → phòng mát → kho lạnh → kho lạnh thông minh → xe tải lạnh.

Chỉ số có thể gồm tốc độ, độ chính xác, sức chứa, tỷ lệ gây dập, chi phí vận hành và độ bền.

---

## 10. Nhân công

Vai trò gồm thu hoạch, vận chuyển, cắt lá, phân loại, đóng gói, lái xe và vận hành máy.

Thuộc tính nhân công:

- Tốc độ.
- Khéo léo.
- Sức bền.
- Kinh nghiệm.
- Kỹ năng chuyên môn.
- Mức lương.

Người chơi thuê lao động thời vụ hoặc nhân viên dài hạn, đào tạo, cấp công cụ và phân công khu vực. Năng suất tốt đến từ công cụ, đào tạo và điều kiện làm việc; game không khuyến khích bóc lột hoặc ép nhân công làm kiệt sức.

---

## 11. Chế biến

### Cấp 1 — Vải sấy

Phân loại → rửa → xếp khay → chọn nhiệt độ và thời gian → đóng túi.

### Cấp 2 — Long vải

Bóc vỏ → bỏ hạt → sấy cùi → kiểm tra độ ẩm → đóng gói.

### Cấp 3 — Nước ép và siro

Rửa → bóc vỏ → ép → lọc → phối trộn → chiết chai.

### Cấp 4 — Mứt và vải nước đường

Cần đường, lọ hoặc lon và dây chuyền gia nhiệt; thời gian bảo quản dài hơn.

### Cấp 5 — Giấm hoặc rượu vải

Cần bồn ủ và thời gian dài; chất lượng phụ thuộc công thức và thời gian.

Mỗi sản phẩm có một minigame khi mở khóa lần đầu. Sau khi đạt yêu cầu chất lượng, người chơi có thể lưu công thức và tự động hóa.

---

## 12. Chiến dịch

### Chương 1 — Vườn nhà

Học thu hoạch, sơ chế và bán cho thương lái bằng công cụ thủ công.

### Chương 2 — Phiên chợ đầu mùa

Mở giống vải sớm, biến động giá, nhân công đầu tiên và quầy bán tại chợ.

### Chương 3 — Đơn hàng siêu thị

Mở phân hạng chất lượng, cân điện tử, bao bì bán lẻ, tem truy xuất và kho mát.

### Chương 4 — Hợp tác xã

Mở thêm vườn, sử dụng băng chuyền, điều phối nhóm nhân công và nhận hợp đồng lớn.

### Chương 5 — Vươn ra thị trường quốc tế

Hoàn thành các đánh giá quy trình mô phỏng, quản lý truy xuất, đóng hàng lạnh và giao hợp đồng xuất khẩu.

### Chương 6 — Không bỏ phí quả nào

Xây xưởng, chế biến hàng loại thấp và tạo nguồn thu ngoài mùa vụ.

### Kết thúc

Người chơi phục hồi khu vườn gia đình và tổ chức lễ hội mùa vải, sau đó mở chế độ vô hạn. Vườn vải tổ được thể hiện như địa điểm văn hóa, không phải tài nguyên để khai thác.

---

## 13. Mùa vụ, thời tiết và sự kiện

Một mùa kéo dài khoảng 20–30 ngày trong game:

- Đầu mùa: ít hàng, giá cao.
- Giữa mùa: nhiều đơn hàng và nhu cầu nhân lực.
- Chính vụ: sản lượng lớn, giá giảm, cần tự động hóa.
- Cuối mùa: quả chín nhanh, chế biến trở nên quan trọng.
- Ngoài mùa: sửa máy, mở rộng, ký hợp đồng và bán sản phẩm chế biến.

Thời tiết gồm nắng, mưa nhẹ, mưa lớn, nắng nóng và gió. Sự kiện gồm lễ hội, đơn hàng quà biếu, biến động xe thu mua hoặc nhu cầu nguyên liệu từ nhà máy. Biến cố tạo thay đổi chiến thuật nhưng không xóa thành quả của người chơi.

---

## 14. Danh tiếng và thành tựu

Bốn chỉ số danh tiếng:

- Chất lượng sản phẩm.
- Độ tin cậy giao hàng.
- An toàn và truy xuất.
- Phát triển bền vững.

Các đánh giá trong game chỉ lấy cảm hứng từ thực tế. Game không diễn đạt rằng vài thao tác đơn giản tương đương với chứng nhận VietGAP hoặc GlobalGAP thật.

Thành tựu có thể ghi nhận thao tác chính xác, giao hàng đúng hạn, năng lực xử lý, giảm lãng phí, mở thị trường và hoàn thành chiến dịch. Vật phẩm trang trí gắn với thành tựu chỉ có thể kiếm bằng gameplay, không bán bằng IAP.

---

## 15. Mỹ thuật và âm thanh

### Mỹ thuật

Phong cách 3D stylized bán hiện thực, ưu tiên hình khối rõ và hiệu năng tốt trên Android.

Bảng màu chính:

- Đỏ hồng của vải chín.
- Xanh đậm của lá.
- Vàng nắng mùa hè.
- Nâu tre và gỗ.
- Xanh nhẹ của sông và trời.

Địa điểm gồm vườn gia đình, đường làng, bờ sông, nhà sơ chế, chợ thu mua, kho lạnh, xưởng chế biến, khu văn hóa và lễ hội cuối mùa.

### Âm thanh

Tập trung vào tiếng cắt cuống, lá xào xạc, quả chạm sọt, kéo, cân, băng chuyền, đóng thùng, tiếng ve và không gian làng quê. Nhạc nền sử dụng chất liệu dân gian phối nhẹ. Thoại tiếng Việt ngắn và tự nhiên; giọng địa phương không được dùng như yếu tố gây cười.

---

## 16. Mô hình kinh doanh và IAP trang trí

Game sử dụng IAP thuần trang trí. Không bán năng suất, sức chứa, tốc độ, chất lượng, nội dung chiến dịch hay khả năng bỏ qua tiến trình.

### Hai loại tiền tệ

#### Đồng

Kiếm từ bán hàng, hợp đồng, chế biến và nhiệm vụ. Dùng để mua công cụ, thuê người, mở rộng vườn, xây kho và vận hành sản xuất.

#### Hoa Vải

Tiền tệ cao cấp dùng riêng cho ngoại hình và trang trí. Có thể mua qua Google Play và nhận một lượng nhỏ từ cột mốc chiến dịch, thành tựu lớn, sự kiện hoặc quà cập nhật.

Hai loại tiền không thể chuyển đổi qua lại. Hoa Vải không được dùng để mua Đồng.

### Danh mục vật phẩm

- Găng tay hiển thị trong góc nhìn thứ nhất.
- Ngoại hình kéo, sọt, cân và công cụ.
- Màu sơn, decal, bánh xe và phụ kiện xe.
- Ngoại hình kiến trúc của ngôi nhà đã mở khóa.
- Cổng, hàng rào, đèn, ghế, chậu hoa và trang trí sân.
- Trang phục nhân công.
- Thú nuôi trang trí không có chức năng gameplay.
- Tem, bao bì, khung ảnh và hiệu ứng hình ảnh nhẹ.

### Nguyên tắc nhà và xe

Ngoại hình nhà không thay đổi diện tích, số kho, vị trí máy hoặc quãng đường di chuyển. Ngoại hình xe không thay đổi tốc độ, sức chứa hoặc mức tiêu hao.

### Phân cấp trang trí

- Mộc mạc: đổi màu hoặc vật liệu.
- Đặc sắc: model hoặc họa tiết riêng.
- Tinh hoa: thay nhiều thành phần, có animation nhẹ.
- Lễ hội: vật phẩm theo chủ đề sự kiện.

Phân cấp không biểu thị sức mạnh.

### Bộ sưu tập mẫu

- **Vải Chín Đầu Mùa:** găng đỏ hồng, kéo họa tiết vải, sơn xe đỏ và biển tên hình chùm vải.
- **Làng Quê Xứ Đông:** nhà mái ngói, cổng tre, sọt truyền thống, áo nâu và đèn sân cổ.
- **Ven Sông:** nhà gỗ, xe xanh, ghế gỗ và găng xanh trắng.
- **Hợp Tác Xã Hiện Đại:** khu sơ chế trắng xanh, đồng phục, xe trắng và biển hiệu hiện đại.
- **Lễ Hội Mùa Vải:** cờ hội, trang phục, đèn dây, sơn xe vàng đỏ và hiệu ứng hoa vải.

Người chơi có thể mua từng món hoặc bundle. Nếu đã sở hữu một phần bundle, giá phải giảm tương ứng.

### Cửa hàng

Cửa hàng có các thẻ Nổi bật, Găng tay, Công cụ, Xe, Nhà, Sân vườn, Nhân công, Bộ sưu tập và Đã sở hữu. Mọi sản phẩm có chế độ xem thử, giá rõ ràng và nhãn **Chỉ thay đổi ngoại hình**.

### An toàn giao dịch

- Giá tiền thật lấy trực tiếp từ Google Play theo khu vực.
- Xác minh biên nhận trước khi cộng Hoa Vải.
- Chống cộng tiền hai lần.
- Xử lý giao dịch đang chờ.
- Hỗ trợ khôi phục quyền sở hữu.
- Đồng bộ số dư và vật phẩm với tài khoản.
- Có lịch sử giao dịch và quy trình hỗ trợ hoàn tiền.

### Danh sách cấm pay-to-win

Vật phẩm IAP không được:

- Tăng tốc độ hoặc phạm vi thu hoạch.
- Tăng sức chứa.
- Giảm tỷ lệ dập.
- Tăng giá bán hoặc kinh nghiệm.
- Giảm thời gian chế biến.
- Mở hợp đồng hoặc nội dung gameplay.
- Làm nổi bật quả tốt dễ hơn.
- Thay hitbox hoặc phạm vi tương tác.
- Tăng hiệu suất nhân công.

Không sử dụng hộp quà ngẫu nhiên. Vật phẩm theo mùa phải công bố thời gian rõ ràng và có thể quay trở lại, tránh tạo áp lực mất cơ hội quá mức.

### Tỷ lệ nội dung mục tiêu

- 40% trang trí kiếm bằng gameplay.
- 50% mua bằng Hoa Vải.
- 10% quà sự kiện hoặc cộng đồng.

Phiên bản đầu dự kiến có 45–50 vật phẩm: 8 găng tay, 6 ngoại hình công cụ, 8 màu/decal xe, 4 kiểu nhà, 15 trang trí sân, 5 bộ trang phục nhân công và 4 bộ sưu tập.

---

## 17. Cấu trúc dữ liệu IAP dự kiến

Mỗi vật phẩm trang trí sử dụng một `ScriptableObject` độc lập:

```text
CosmeticItem
├── ID duy nhất
├── Tên và mô tả hiển thị
├── Danh mục
├── Phân cấp trang trí
├── Giá Hoa Vải
├── Icon
├── Prefab hoặc Material
├── Vị trí trang bị
├── Bộ sưu tập
└── Thời gian phân phối
```

Các hệ thống dự kiến:

- `CosmeticCatalog`: danh mục vật phẩm.
- `CosmeticInventory`: quyền sở hữu.
- `CosmeticLoadout`: vật phẩm đang trang bị.
- `PremiumWallet`: số dư Hoa Vải.
- `StorefrontService`: danh sách bán và bundle.
- `PurchaseValidationService`: xác minh giao dịch.
- `CloudSaveService`: đồng bộ tài khoản.
- `CustomizationPreview`: xem thử trước khi mua.

Dữ liệu trang trí không chứa bất kỳ chỉ số gameplay nào.

---

## 18. Phạm vi sản xuất

### Vertical slice

- Một vườn có 8–12 cây.
- Một giống vải.
- Thu hoạch bằng tay và kéo.
- Sọt có giới hạn tải trọng.
- Một bàn sơ chế và phân loại.
- Cân và đóng một loại thùng.
- Một thương lái.
- Năm nâng cấp công cụ.
- Một nhân công thu hoạch.
- Chu kỳ ngày ngắn.
- Lưu tiến trình.
- Điều khiển và giao diện Android hoàn chỉnh.

Thời lượng mục tiêu: 20–30 phút.

### MVP phát hành thử

- Ba khu vườn và ba giống vải.
- Chợ, siêu thị và nhà máy.
- 15–20 công cụ hoặc nâng cấp.
- Bốn vai trò nhân công.
- Kho mát.
- Vải sấy là dây chuyền chế biến đầu tiên.
- 15–20 hợp đồng.
- 2–4 giờ nội dung.
- Chế độ vô hạn.
- Cửa hàng trang trí với một gói Hoa Vải và một bộ vật phẩm thử nghiệm.

### Phiên bản đầy đủ

- Sáu chương chiến dịch.
- Nhiều trà vải.
- Hợp tác xã và thị trường xuất khẩu.
- Năm dây chuyền chế biến.
- Nhiều khu vực làng quê.
- Thời tiết, sự kiện, thành tựu và sưu tầm.
- Lễ hội mùa vải.
- 8–12 giờ để hoàn thành chiến dịch.
- Danh mục trang trí và IAP hoàn chỉnh.

---

## 19. Rủi ro và câu hỏi cần prototype

1. Cắt chùm trên màn hình cảm ứng có đủ thỏa mãn không?
2. Tán lá dày có gây khó nhìn, chóng mặt hoặc giảm FPS không?
3. Bỏ lá và phân loại có đủ thú vị để lặp lại không?
4. Tự động hóa có làm mất gameplay trực tiếp không?
5. Bao nhiêu quả và chùm có thể hiển thị trên thiết bị tầm trung?
6. Người chơi có hiểu rõ sự tách biệt giữa Đồng và Hoa Vải không?
7. Vật phẩm góc nhìn thứ nhất nào có tỷ lệ sử dụng cao nhất?

Giải pháp kỹ thuật ban đầu:

- Chỉ kích hoạt vật lý đầy đủ cho chùm đang tương tác.
- Dùng LOD, GPU instancing và culling cho cây, lá và quả.
- Lá gần camera tự làm mờ hoặc tách nhẹ.
- Minigame sơ chế sử dụng thao tác vuốt và combo nhanh.
- Mọi IAP được kiểm tra bằng danh sách cấm pay-to-win trước khi phát hành.

---

## 20. Tiêu chí thành công ban đầu

Vertical slice đạt yêu cầu khi:

- Người chơi mới hoàn thành vòng thu hoạch–bán hàng mà không cần giải thích trực tiếp.
- Thao tác cắt và sơ chế tạo cảm giác tốt sau ít nhất 15 phút lặp lại.
- Thiết bị Android tầm trung duy trì tốc độ khung hình mục tiêu ổn định.
- Nâng cấp đầu tiên tạo thay đổi dễ nhận thấy.
- Người chơi hiểu quả loại thấp nên chuyển sang chế biến thay vì bỏ đi.
- Người thử nghiệm nhận ra bối cảnh Việt Nam và chủ đề Thanh Hà.

---

## 21. Tài liệu tham khảo ban đầu

- [Chỉ dẫn địa lý Vải thiều Thanh Hà — Cục Sở hữu trí tuệ](https://ipvietnam.gov.vn/documents/20195/811934/Ch%E1%BB%89%20d%E1%BA%ABn%20%C4%91%E1%BB%8Ba%20l%C3%BD%20%E2%80%93%20Di%20s%E1%BA%A3n%20thi%C3%AAn%20nhi%C3%AAn%20v%C3%A0%20v%C4%83n%20h%C3%B3a%20Vi%E1%BB%87t%20%28ti%E1%BA%BFng%20Vi%E1%BB%87t%29.pdf/a56b0cb4-d8bd-475a-be64-bba40329fb9f#page=11)
- [Vải thiều Thanh Hà — Bộ Công Thương](https://moit.gov.vn/tu-hao-hang-viet-nam/vai-thieu-thanh-ha-qua-ngot-vuon-xa.html)
- [Xúc tiến xuất khẩu và tiêu thụ vải thiều Thanh Hà — Báo điện tử Hải Dương](https://dbdc.haiduong.gov.vn/tin-tuc-kinh-te---xa-hoi/hai-duong-xuc-tien-xuat-khau-tieu-thu-vai-thieu-thanh-ha-va-nong-san-n1198.html)
- [Giải bài toán chế biến vải thiều Thanh Hà — Báo Hải Phòng](https://baohaiphong.vn/giai-bai-toan-che-bien-vai-thieu-thanh-ha-414213.html)
- [Đa dạng sản phẩm từ vải thiều Thanh Hà — Báo Đầu tư](https://amp.baodautu.vn/hai-duong-da-dang-san-pham-tu-vai-thieu-thanh-ha-d145439.html)

