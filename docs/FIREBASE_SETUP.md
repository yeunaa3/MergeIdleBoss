# Cài Firebase cho Merge Idle Boss (lưu dữ liệu đám mây)

Cách làm **giống dự án AOGremake** (`D:\AOGremake\Assets\Script\Core\Firebase\FirebaseGameService.cs`): Firebase Auth đăng nhập **ẩn danh** tự động, sau đó **liên kết Google** bằng `FederatedOAuthProvider` có sẵn trong Firebase Auth. **Không cần plugin Google Sign-In, không cần Web client ID.** Bản lưu nằm ở Firestore `saves/{uid}`.

Code ở `Assets/Script/MergeBoss/Core/CloudSaveService.cs`. Khi chưa cài SDK game vẫn biên dịch bình thường và chỉ lưu máy. Cài SDK xong thêm define `FIREBASE_ENABLED` là bật.

> Firebase Unity SDK **không chạy trên WebGL** (bản itch.io vẫn lưu máy). Đăng nhập Google chỉ chạy trên APK Android, trong Editor chỉ thử được đăng nhập ẩn danh và lưu Firestore.

## 1. Tên gói Android
Tên gói phải **giống nhau** ở Unity và ở Firebase (xem `Project Settings → Player → Android → Other Settings → Package Name`, hoặc đặt qua Company Name + Product Name). Dạng `com.cuong.mergetoweridle`: chữ thường, không có dấu `-`.

## 2. Tạo project và app Android trên Firebase
1. https://console.firebase.google.com → **Add project**.
2. Biểu tượng Android → điền đúng tên gói → Register app.
3. Bước "Add Firebase SDK" (hiện hướng dẫn Gradle): **bỏ qua**, Unity tự lo.
4. Tải **google-services.json** bỏ vào `Assets/`.

## 3. Bật dịch vụ trên Firebase Console
- **Build → Authentication → Sign-in method**: bật **Anonymous** và **Google** (Google cần chọn email hỗ trợ của dự án).
- **Firestore Database → Create database** (Production mode, vùng gần bạn, ví dụ `asia-southeast1`). Tab **Rules**, dán rồi Publish:
  ```
  rules_version = '2';
  service cloud.firestore {
    match /databases/{database}/documents {
      match /saves/{uid} {
        allow read, write: if request.auth != null && request.auth.uid == uid;
      }
    }
  }
  ```
- **SHA-1** (bắt buộc để Google chạy): Project settings → app Android → **Add fingerprint**. Lấy SHA-1 bằng lệnh:
  ```powershell
  keytool -list -v -keystore "$env:USERPROFILE\.android\debug.keystore" -alias androiddebugkey -storepass android -keypass android
  ```
  Bản phát hành (keystore riêng của bạn) thêm SHA-1 riêng. **Sau khi thêm SHA-1, tải lại google-services.json** và thay file cũ trong `Assets/`.

## 4. Cài SDK vào Unity
Có thể mở `D:\AOGremake\Assets\Firebase` để đối chiếu thư mục sau khi import.
1. Tải Firebase Unity SDK (zip) từ https://firebase.google.com/download/unity, giải nén ra thư mục ngoài project.
2. `Assets → Import Package → Custom Package`: import **FirebaseAuth.unitypackage** rồi **FirebaseFirestore.unitypackage** (tự kéo theo Firebase App và External Dependency Manager). Chọn Enable nếu Android Resolver hỏi.
3. `Assets → External Dependency Manager → Android Resolver → Force Resolve`.
4. `Project Settings → Player → Android`: Minimum API Level ≥ 23. Nếu EDM4U yêu cầu, tick **Custom Main Gradle Template** và **Custom Gradle Properties Template** trong Publishing Settings rồi Force Resolve lại.

## 5. Bật
`Project Settings → Player → Other Settings → Scripting Define Symbols`: thêm `FIREBASE_ENABLED` (cho Android; đừng thêm cho WebGL). Build Android và thử.

## Cách hoạt động trong game
- Mở game: tự đăng nhập ẩn danh (nếu chưa có), tải bản đám mây về so sánh. **Tiến độ cao hơn thì thắng** (màn mở cao nhất, trùm đã hạ, màn/đợt hiện tại). Bằng nhau thì bản mới hơn thắng. Đám mây thắng thì ghi đè máy, ngược lại đẩy bản máy lên.
- **Hồ sơ → LƯU**: lưu lên đám mây ngay. Nếu chưa liên kết Google thì hỏi liên kết (1 lần mỗi phiên). Liên kết giúp giữ dữ liệu khi đổi máy; nếu Gmail đó từng dùng ở máy khác, game đăng nhập vào tài khoản cũ rồi tải tiến độ về.
- **TẢI**: kéo bản đám mây về ghi đè máy.
- Tự đẩy lên mỗi 2 phút, khi thoát app và khi ra màn hình chính. Không có mạng thì bỏ qua im lặng, bản máy vẫn là bản chính.

## Chưa đồng bộ
Dữ liệu ngoài `PlayerData` (PlayerPrefs riêng): điểm Đấu Trường `MIB_ARENA_*`, Hầm Ngục `MIB_DUNGEON_*`, nhiệm vụ, cờ hướng dẫn đã xem. Muốn đồng bộ thêm thì bổ sung vào gói JSON.
