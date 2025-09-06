# คู่มือการติดตั้ง Revit Structure Tools

## ขั้นตอนการติดตั้ง

### 1. เตรียมไฟล์
- `RevitStructureTools.addin`
- `RevitStructureTools.dll`

### 2. ติดตั้ง Add-in

#### วิธีที่ 1: ติดตั้งสำหรับผู้ใช้ปัจจุบัน
1. เปิด File Explorer
2. ไปที่ `C:\Users\[ชื่อผู้ใช้]\AppData\Roaming\Autodesk\Revit\Addins\2021\`
3. คัดลอกไฟล์ `RevitStructureTools.addin` ไปยังโฟลเดอร์นี้

#### วิธีที่ 2: ติดตั้งสำหรับผู้ใช้ทั้งหมด
1. เปิด File Explorer
2. ไปที่ `C:\ProgramData\Autodesk\Revit\Addins\2021\`
3. คัดลอกไฟล์ `RevitStructureTools.addin` ไปยังโฟลเดอร์นี้

### 3. ติดตั้งไฟล์ DLL
1. สร้างโฟลเดอร์ `C:\Program Files\RevitStructureTools\`
2. คัดลอกไฟล์ `RevitStructureTools.dll` ไปยังโฟลเดอร์นี้

### 4. ตรวจสอบการติดตั้ง
1. เปิด Revit
2. ไปที่แท็บ **pyRevit** หรือแท็บที่ติดตั้ง Add-in
3. ควรเห็นปุ่ม **Grid Generator**

## การแก้ไขปัญหา

### ปัญหา: ไม่เห็น Add-in ใน Revit
**วิธีแก้:**
1. ตรวจสอบว่าไฟล์ `.addin` อยู่ในตำแหน่งที่ถูกต้อง
2. ตรวจสอบว่าไฟล์ `.dll` อยู่ในตำแหน่งที่ระบุในไฟล์ `.addin`
3. เปิด Revit ใหม่
4. ตรวจสอบใน **Manage** > **Add-ins** ว่ามี Add-in นี้หรือไม่

### ปัญหา: เกิดข้อผิดพลาดเมื่อใช้งาน
**วิธีแก้:**
1. ตรวจสอบว่า Revit version ตรงกับที่ระบุในไฟล์ `.addin`
2. ตรวจสอบว่า .NET Framework 4.8 ติดตั้งแล้ว
3. ตรวจสอบสิทธิ์การเข้าถึงไฟล์

### ปัญหา: UI ไม่แสดง
**วิธีแก้:**
1. ตรวจสอบว่า WPF runtime ติดตั้งแล้ว
2. ตรวจสอบว่าไฟล์ `.dll` ครบถ้วน
3. เปิด Revit ใหม่

## การถอนการติดตั้ง

1. ลบไฟล์ `RevitStructureTools.addin` จากโฟลเดอร์ Add-ins
2. ลบโฟลเดอร์ `C:\Program Files\RevitStructureTools\`
3. เปิด Revit ใหม่

## ข้อมูลเพิ่มเติม

- **เวอร์ชัน Revit ที่รองรับ**: 2021, 2022, 2023, 2024
- **ระบบปฏิบัติการ**: Windows 10, Windows 11
- **.NET Framework**: 4.8 หรือใหม่กว่า
