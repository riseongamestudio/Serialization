# RiseOn.Serialization

[English](README.md) | [Tiếng Việt](GUIDE.vi.md)

## Mục lục

- [Tổng quan](#tổng-quan)
- [Yêu cầu](#yêu-cầu)
- [Cài đặt](#cài-đặt)
- [Bắt đầu nhanh](#bắt-đầu-nhanh)
- [Thành phần](#thành-phần)
- [Lịch sử thay đổi](#lịch-sử-thay-đổi)
- [Phát triển](#phát-triển)
- [Giấy phép](#giấy-phép)

## Tổng quan

`com.riseon.serialization` cung cấp các wrapper có thể serialize trong Unity và drawer Odin cho enum map, tham chiếu object qua interface, managed reference có chọn type, định danh type, timestamp và giá trị override có thể kế thừa hoặc để trống.

## Yêu cầu

| Dependency | Cách cung cấp | Mục đích |
| --- | --- | --- |
| Unity 6000.3 trở lên | Cài Unity Editor được hỗ trợ. | Serialize trong Unity và tích hợp Inspector. |
| Odin Inspector | Cài package có bản quyền trước khi import package này. | Drawer Inspector và chỉnh managed reference; bắt buộc cả khi chỉ dùng wrapper runtime. |
| `com.riseon.core` 7.0.0 | Đã khai báo trong `package.json`; cung cấp qua registry RiseOn hoặc package local đúng phiên bản. | Attribute runtime và control Editor dùng chung. |
| `com.unity.nuget.newtonsoft-json` 3.2.2 (tùy chọn) | Thêm package Unity này khi cần bộ chuyển đổi JSON. | Bật các converter tùy chọn `SERIALIZATION_SUPPORT_NEWTONSOFT`. |

## Cài đặt

Với phiên bản đã phát hành, gộp registry và dependency dưới đây vào `Packages/manifest.json`. Kiểm tra Serialization 4.0.0 và Core 7.0.0 đã được phục vụ trước khi chọn cách cài qua registry. Unity chọn scope khớp dài nhất; giữ `com.riseon` ở RiseOn.

<!-- riseon:self-install -->
```json
{
  "scopedRegistries": [
    {
      "name": "RiseOn",
      "url": "https://upm.riseongamestudio.com",
      "scopes": [
        "com.riseon",
        "com.google.firebase",
        "appsflyer-unity-plugin"
      ]
    },
    {
      "name": "OpenUPM",
      "url": "https://package.openupm.com",
      "scopes": [
        "com.cysharp",
        "com.annulusgames",
        "com.google"
      ]
    }
  ],
  "dependencies": {
    "com.riseon.serialization": "4.0.0"
  }
}
```
<!-- /riseon:self-install -->

Để cài qua Git, thêm `https://github.com/riseongamestudio/Serialization.git` trong Package Manager. Cung cấp Core 7.0.0 qua registry trên hoặc package local đúng phiên bản.

Để cài local, đặt source ở đường dẫn đã biết và dùng `"com.riseon.serialization": "file:D:/path/to/Serialization"`. Cũng cung cấp Core 7.0.0 từ local hoặc registry. Cài Odin Inspector có bản quyền trước khi import hai package.

## Bắt đầu nhanh

Thêm component này rồi gán type và object trong Inspector:

```csharp
using RiseOn.Serialization;
using UnityEngine;

public interface IReferenceTarget { }

public sealed class ReferenceTarget : MonoBehaviour, IReferenceTarget { }

public sealed class ReferenceExample : MonoBehaviour {
    [SerializeField] private SerType type;
    [SerializeField] private SerObject<IReferenceTarget> reference;
}
```

Các drawer cung cấp giao diện chọn type và object, đồng thời giữ giá trị đã serialize của wrapper.

## Thành phần

| Thành phần | Hợp đồng |
| --- | --- |
| [Runtime](Runtime/README.md) | Giá trị wrapper và hợp đồng serialize. |
| [EnumMap](Runtime/EnumMap/README.md) | Khóa enum và giá trị đã lưu. |
| [SerMoment](Runtime/SerMoment/README.md) | Mili giây Unix UTC và chỉnh thời gian. |
| [SerNullable](Runtime/SerNullable/README.md) | Override có thể kế thừa hoặc để trống. |
| [SerObject](Runtime/SerObject/README.md) | Tham chiếu Unity object qua interface. |
| [SerRef](Runtime/SerRef/README.md) | Managed reference có chọn type. |
| [SerType](Runtime/SerType/README.md) | Định danh type đã serialize chính xác. |

`EnumMap<TKey,TValue>` ánh xạ khóa enum tới giá trị đã lưu và xử lý thay đổi enum theo tên trước, rồi theo giá trị số bên dưới. `SerObject<T>` và `ListSerObject<T>` lưu tham chiếu Unity object qua interface. `SerRef<T>` và `ListSerRef<T>` lưu managed reference có picker type. `SerType` lưu định danh type chính xác, `SerMoment` lưu mili giây Unix theo UTC, còn `SerNullable<T>` hỗ trợ override có kế thừa.

Picker của package dùng `ChoiceSearchWindow` của Utility; menu Odin chuẩn và Undo vẫn hoạt động như thường. Định danh `SerType` bị thiếu được giữ lại đến khi người dùng chủ động thay thế.

## Lịch sử thay đổi

Xem [CHANGELOG.md](CHANGELOG.md).

Khi nâng cấp phiên bản hoặc chuyển dữ liệu đã lưu, đọc [CHANGELOG.md](CHANGELOG.md).

## Phát triển

Dùng các lệnh trong `CONTRIBUTING.md`. Package không dùng reflection để truy cập phần nội bộ của Unity, Odin hay Utility.

## Giấy phép

Xem [LICENSE.md](LICENSE.md).
