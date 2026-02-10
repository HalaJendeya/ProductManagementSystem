# Product Management System - نظام إدارة المنتجات

## 📌 وصف المشروع

تطبيق مكتبي بسيط باستخدام C# WinForms لإدارة المنتجات، يتيح للمستخدم تنفيذ عمليات CRUD الأساسية:

- إضافة منتج جديد
- تعديل بيانات المنتج
- حذف منتج
- البحث عن المنتجات
- عرض جميع المنتجات

تم تطوير المشروع كجزء من متطلبات مساق البرمجة المرئية (Visual Programming).

---

## 🛠️ التقنيات المستخدمة

- C# (.NET Framework)
- Windows Forms
- SQLite Database
- ADO.NET

---

## 🗂️ هيكل المشروع

ProductManagementSystem
│
├── Forms
│ ├── AddProductForm
│ ├── EditProductForm
│ ├── DeleteProductForm
│ ├── SearchProductForm
│ ├── ViewProductsForm
│ └── MainForm
│
├── Classes
│ ├── DbHelper.cs
│ └── AppMessages.cs
│
└── Database
└── Products.db


---

## ⚙️ طريقة التشغيل

1. فك ضغط المشروع.
2. افتح ملف: ProductManagementSystem.sln

3. شغّل المشروع من Visual Studio.

لا حاجة لأي إعدادات إضافية لقاعدة البيانات لأن SQLite مدمجة داخل المشروع.

---

## 🗄️ قاعدة البيانات

- نوع القاعدة: SQLite
- ملف القاعدة: Database/Products.db


تم استخدام: |DataDirectory|


في Connection String لضمان تشغيل المشروع على أي جهاز بدون تعديل المسارات.

---

## 🧩 تصميم المشروع

تم فصل الواجهة عن منطق قاعدة البيانات:

- Forms: التعامل مع المستخدم (UI و Events)
- DbHelper: تنفيذ أوامر SQL فقط

---

## ✨ المميزات

- واجهة بسيطة وسهلة الاستخدام.
- دعم اللغة العربية.
- رسائل تفاعل باستخدام AppMessages.
- قاعدة بيانات محلية بدون إعدادات إضافية.

---

## 👩‍💻 ملاحظات

- قاعدة البيانات Auto Increment لرقم المنتج.
- يمكن تعديل البيانات مباشرة من خلال النماذج.

---

## 📚 هدف المشروع

تعلم:

- Event Driven Programming
- WinForms Development
- CRUD Operations
- Database Integration باستخدام ADO.NET