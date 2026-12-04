# LIFEVERSE 1.0 — شبیه‌ساز زندگی فارسی

پروژه Unity + C# برای ساخت یک شبیه‌ساز زندگی آفلاین و فارسی.

## ساخت APK از GitHub Actions
1. مجوز Unity Personal را فعال کن و محتوای فایل `.ulf` را در Secret با نام `UNITY_LICENSE` قرار بده. همچنین دو Secret با نام‌های `UNITY_EMAIL` و `UNITY_PASSWORD` برای حساب Unity بساز. این اطلاعات را فقط در GitHub Secrets وارد کن و در چت یا مخزن عمومی منتشر نکن.
2. در مخزن، زبانه Actions را باز کن و workflow با نام **Build Android APK** را اجرا کن.
3. پس از پایان موفق، فایل `LIFEVERSE-Android-APK` را از بخش Artifacts همان اجرا دریافت کن.

> GitHub Actions بدون اطلاعات فعال‌سازی Unity نمی‌تواند Editor را اجرا کند. این مخزن اکنون workflow ساخت را دارد؛ APK فقط بعد از اجرای موفق workflow تولید می‌شود. راهنمای رسمی فعال‌سازی: https://game.ci/docs/github/activation/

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
