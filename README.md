# LIFEVERSE 1.0 — شبیه‌ساز زندگی فارسی

پروژه Unity + C# برای ساخت یک شبیه‌ساز زندگی آفلاین و فارسی.

## ساخت APK از GitHub Actions
1. در حساب Unity یک مجوز Personal رایگان فعال کن و فایل/متن مجوز را به صورت Secret با نام `UNITY_LICENSE` در GitHub repository secrets ذخیره کن.
2. در مخزن، زبانه Actions را باز کن و workflow با نام **Build Android APK** را اجرا کن.
3. پس از پایان موفق، فایل `LIFEVERSE-Android-APK` را از بخش Artifacts همان اجرا دریافت کن.

> GitHub Actions نمی‌تواند بدون مجوز Unity که در Secret قرار می‌گیرد، Editor را اجرا و APK بسازد. این مخزن اکنون workflow ساخت را دارد؛ APK فقط بعد از اجرای موفق workflow تولید می‌شود.

## امکانات پایه
- ساخت شخصیت، انتخاب نام، کشور و شهر
- رشد سال‌به‌سال و رویدادهای متناسب با سن
- انتخاب‌های اثرگذار بر ویژگی‌های شخصیت
- پروفایل، تحصیلات، شغل، دارایی و دفتر خاطرات
- ذخیره‌سازی محلی و آفلاین
- فونت Noto Sans Arabic و پشتیبانی نوشتار فارسی راست‌به‌چپ با RTLTMPro

## فناوری
- Unity 2022.3 LTS
- C#
- TextMeshPro + RTLTMPro
- Android APK

## نکته
این پروژه مستقل است و از کد، نام‌گذاری یا دارایی‌های اختصاصی BitLife استفاده نمی‌کند. از فونت Noto Sans Arabic تحت مجوز SIL Open Font License استفاده می‌شود.
