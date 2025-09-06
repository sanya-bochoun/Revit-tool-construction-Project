# คู่มือแก้ไขปัญหา Revit Structure Tools

## ปัญหา: ไม่เห็นเครื่องมือใน Revit

### วิธีแก้ไข:

#### 1. ตรวจสอบการติดตั้ง Add-in
```powershell
# ตรวจสอบไฟล์ .addin
dir "C:\Users\eak\AppData\Roaming\Autodesk\Revit\Addins\2021\RevitStructureTools.addin"

# ตรวจสอบไฟล์ DLL
dir "C:\Users\eak\Desktop\revitProject\bin\Debug\RevitStructureTools.dll"
```

#### 2. ตรวจสอบใน Revit
1. เปิด Revit
2. ไปที่ **Manage** → **Add-ins**
3. ตรวจสอบว่ามี **Revit Structure Tools** ในรายการ
4. หากมี ให้ตรวจสอบว่า **Loaded** และ **Available** เป็น ✅

#### 3. ตรวจสอบแท็บ pyRevit
1. ไปที่แท็บ **pyRevit** ใน Revit
2. ควรเห็นปุ่ม **Grid Generator** หรือ **Revit Structure Tools**

#### 4. หากยังไม่เห็นเครื่องมือ

##### วิธีที่ 1: รีสตาร์ท Revit
1. ปิด Revit ทั้งหมด
2. เปิด Revit ใหม่
3. ตรวจสอบอีกครั้ง

##### วิธีที่ 2: ตรวจสอบเวอร์ชัน Revit
- ตรวจสอบว่าใช้ Revit 2021 หรือใหม่กว่า
- ไฟล์ .addin ถูกตั้งค่าให้ทำงานกับ Revit 2021

##### วิธีที่ 3: ตรวจสอบ .NET Framework
- ตรวจสอบว่า .NET Framework 4.8 ติดตั้งแล้ว
- ตรวจสอบว่า WPF runtime พร้อมใช้งาน

##### วิธีที่ 4: ตรวจสอบสิทธิ์
- ตรวจสอบว่า Revit ทำงานด้วยสิทธิ์ Administrator
- ตรวจสอบว่าไฟล์ DLL สามารถเข้าถึงได้

### ข้อมูลการติดตั้งปัจจุบัน:

**ไฟล์ .addin**: `C:\Users\eak\AppData\Roaming\Autodesk\Revit\Addins\2021\RevitStructureTools.addin`

**ไฟล์ DLL**: `C:\Users\eak\Desktop\revitProject\bin\Debug\RevitStructureTools.dll`

### การทดสอบ:

1. **เปิด Revit**
2. **สร้างโปรเจคใหม่** หรือเปิดโปรเจคที่มีอยู่
3. **ไปที่แท็บ pyRevit**
4. **มองหาปุ่ม Grid Generator** หรือ **Revit Structure Tools**
5. **คลิกปุ่ม** เพื่อเปิดหน้าต่างเครื่องมือ

### หากยังไม่ทำงาน:

#### ตรวจสอบ Log ไฟล์:
1. ไปที่ `C:\Users\eak\AppData\Roaming\Autodesk\Revit\Addins\2021\`
2. ตรวจสอบไฟล์ log หรือ error

#### ตรวจสอบ Event Viewer:
1. เปิด Event Viewer
2. ไปที่ Windows Logs → Application
3. มองหาข้อผิดพลาดที่เกี่ยวข้องกับ Revit

#### วิธีแก้ไขเพิ่มเติม:

##### 1. ติดตั้งใหม่:
```powershell
# ลบไฟล์เก่า
del "C:\Users\eak\AppData\Roaming\Autodesk\Revit\Addins\2021\RevitStructureTools.addin"

# ติดตั้งใหม่
copy "RevitStructureTools.addin" "C:\Users\eak\AppData\Roaming\Autodesk\Revit\Addins\2021\"
```

##### 2. ตรวจสอบ Revit Version:
- ตรวจสอบว่า Revit 2021 ติดตั้งแล้ว
- ตรวจสอบว่า Revit ทำงานปกติ

##### 3. ตรวจสอบ Dependencies:
- ตรวจสอบว่า RevitAPI.dll และ RevitAPIUI.dll พร้อมใช้งาน
- ตรวจสอบว่า .NET Framework 4.8 ติดตั้งแล้ว

### การรายงานปัญหา:

หากยังไม่สามารถแก้ไขได้ กรุณาแจ้ง:
1. เวอร์ชัน Revit ที่ใช้
2. ข้อความข้อผิดพลาดที่แสดง
3. ขั้นตอนที่ทำก่อนเกิดปัญหา
4. ระบบปฏิบัติการที่ใช้
