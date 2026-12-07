جزء الطالب الثالث - IS345Store
================================

طريقة التشغيل
-------------
1) نفّذ Database_Tables.sql ثم Student3_TestData.sql في SQL Server (الثاني آمن للتكرار).
   السكربت الثاني يعيد حفظ كلمة مرور admin مشفّرة، ويضيف عملاء وطلبات تجريبية.
2) افتح IS345Store.sln واضغط F5.
3) بيانات الدخول بعد السكربت:
      مدير:  admin / 1234
      عملاء: aiman / 1111  ،  ali / 1111  ،  yaz / 1111

ما تم تنفيذه (المطلوب  ->  الصفحة)
----------------------------------
Registration مع التحقق            /usersaccounts/registration   (من رابط Register في صفحة الدخول)
Add Admin مع تشفير كلمة المرور     /usersaccounts/create
إدارة المستخدمين (Index/Details/Edit/Delete)   /usersaccounts/Index
البحث عن مستخدم بالدور والاسم      /usersaccounts/searchall
getnameAPI                          /api/getnameAPI/customer   (أو admin)
إرسال البريد                         /usersaccounts/email
تقرير المشتريات                      /Orders/Index
تفاصيل طلبات عميل                   /Orders/ordersdetail?custname=ali
تفاصيل أسطر الطلب                   /Orders/Orderline?orid=1   (مؤقت: ملك الطالب الرابع)

الملفات الجديدة
---------------
Controllers/getnameAPIController.cs
Controllers/OrdersController.cs                 (Index و ordersdetail لي، و Orderline مؤقت)
Views/usersaccounts/  registration, create, Index, Details, Edit, Delete, searchall, email
Views/Orders/         Index, ordersdetail, Orderline
Student3_TestData.sql

ملفات عدّلتها من عمل الزملاء (تعديلات صغيرة، أبلغوهم بها)
---------------------------------------------------------
1) Models/StoreModels.cs
   - usersaccounts : إضافة Required و StringLength على name، وخاصية confirmpass (NotMapped) مع Compare.
   - customer      : إضافة Required و EmailAddress و StringLength، وخاصيتي pass و confirmpass (NotMapped).
   لا تغيير في الجداول ولا في قاعدة البيانات.
2) Controllers/usersaccountsController.cs
   - كود login و admin_home و logout كما هو، والتغيير الوحيد: كلمة المرور تُشفَّر قبل المقارنة في login.
   - الـ constructor صار يستقبل IConfiguration أيضاً (لإعدادات البريد).
3) appsettings.json : إضافة قسم Email (فارغ).

التشفير
-------
SHA-256 ثم Base64 داخل الدالة Hash في usersaccountsController. الناتج 44 حرفاً ويناسب عمود pass (VARCHAR 50).
مهم: كل من يقارن كلمة المرور (مثل تطبيق الجوال) يجب أن يشفّرها بنفس الطريقة قبل المقارنة.
المستخدمون القدامى بكلمات مرور نصية لن يستطيعوا الدخول حتى تُعاد كتابة كلمة مرورهم (Edit في User Management).

إعداد البريد (قبل العرض فقط)
----------------------------
افتح appsettings.json واملأ قسم Email: User و Password و From.
مع Gmail: فعّل التحقق بخطوتين ثم أنشئ "App password" واستخدمه في Password (وليس كلمة مرور الحساب).
بدون هذه البيانات تظهر رسالة واضحة "Email settings are missing" ولا يحدث خطأ.
لا ترفع هذا الملف وفيه كلمة مرور إلى أي مكان عام.

ملاحظات الدمج
-------------
- الطالب الرابع:
    * customer_home غير موجود بعد (login و registration يحوّلان إليه).
    * في OrdersController: انقل Index و ordersdetail إلى ملفه، وأبقِ نسخته من Orderline، لكن اسمح للمدير بفتحه
      (الشرط: الدور admin أو اسم الطلب يساوي اسم المستخدم).
    * مفاتيح الجلسة المعتمدة: username و Role و userid (و customerid بعد التسجيل).
    * التقرير يعتمد على: orders.custname = اسم المستخدم في الجلسة، و orders.total، و orders.orderdate،
      و orderline.orderid = رقم الطلب.
- الطالب الخامس: يشفّر كلمة المرور بـ SHA-256 ثم Base64 قبل المقارنة في تطبيق الجوال.
- الطالب الثاني: ItemsController يستخدم Forbid() وهو غالباً يعطي خطأ 500 بدل التحويل لصفحة الدخول
  لأن المشروع لا يستخدم Authentication. الأفضل RedirectToAction("login","usersaccounts") كما في بقية الملفات.

قائمة الاختبار
--------------
[ ] Register بحقول ناقصة: تظهر رسائل الخطأ تحت كل حقل.
[ ] Register بكلمتي مرور مختلفتين: تظهر "Passwords do not match".
[ ] Register باسم موجود (مثل aiman): تظهر رسالة أن الاسم موجود.
[ ] Register صحيح: يُنشأ سجل في usersaccounts (role=customer) وسجل في customer، وتكون كلمة المرور مشفّرة.
[ ] الدخول بالمستخدم الجديد يعمل (بعد وجود customer_home).
[ ] Add Admin: يُنشأ مدير جديد بكلمة مرور مشفّرة ويستطيع الدخول.
[ ] User Management: Details و Edit (تغيير الدور / كلمة مرور جديدة) و Delete، ولا يمكن حذف أو تغيير دور حسابك الحالي.
[ ] Users Search: اختيار Customer يملأ قائمة الأسماء، و Find يعرض البيانات.
[ ] /api/getnameAPI/customer يعيد JSON بالأسماء وأنت مسجل كمدير، ويعيد 401 بدون دخول.
[ ] Send Email: يرسل رسالة ترحيب (بعد ضبط appsettings.json).
[ ] Orders Report: مجموع كل عميل (aiman 330, ali 749, yaz 1091)، و views تفتح طلبات العميل مرتبة بالأحدث.
[ ] View في طلب: تظهر أسطر الطلب.
[ ] دخول عميل إلى هذه الصفحات يحوّله إلى صفحة الدخول.
