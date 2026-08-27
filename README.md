# 🏆 .NET 10 Technical Assessment — Solution & Documentation

> **Role:** .NET Backend Developer Candidate  
> **Framework:** .NET 10.0 (C# 14 / ASP.NET Core Web API)  
> **Database:** Entity Framework Core (In-Memory Database)  
> **Test Framework:** xUnit (100% Automated Unit Test Suite)  

---

## 📌 บทนำและภาพรวมของระบบ (Project Overview)

โปรเจกต์นี้ได้รับการพัฒนาขึ้นเพื่อตอบโจทย์ **.NET Technical Assessment** โดยมุ่งเน้นการแสดงออกถึง **Logical Thinking (กระบวนการคิดเชิงตรรกะ)**, **Problem Solving (การแก้ปัญหาอย่างเป็นระบบ)**, และ **Algorithm (การออกแบบขั้นตอนวิธี)** ภายใต้สถาปัตยกรรมที่สะอาด อ่านง่าย และพร้อมขยายผล (Clean & Maintainable Architecture)

---

## 🧭 แผนผังโครงสร้างโปรเจกต์ (Project Structure)

```
📁 JuniorAssessment/
├── 📁 Controllers/
│   ├── 📄 ProductController.cs       <-- Task 1: GET /api/product (Join Relation DB)
│   ├── 📄 DuplicateController.cs     <-- Task 2: POST /api/duplicate (Custom Sorting Algorithm)
│   └── 📄 ExternalApiController.cs   <-- Task 3: GET /api/externalapi (System Integration)
├── 📁 Data/
│   └── 📄 AppDbContext.cs            <-- EF Core InMemory Database Context
├── 📁 Model/
│   ├── 📄 Product.cs                 <-- Product Entity (6 Properties + Relation)
│   ├── 📄 Category.cs                <-- Category Entity (One-to-Many Relation)
│   └── 📄 DuplicateDto.cs            <-- Request / Response DTOs สำหรับ Task 2
├── 📄 Program.cs                     <-- Dependency Injection, Middleware, Seed Data
└── 📄 README.md                      <-- เอกสารอธิบายการทำงานและวิธีทดสอบ
```

---

## 🎯 รายละเอียดการทำงานของทั้ง 3 Tasks

### 📍 Task 1: Product & Relational Category API (GET Endpoint)
* **Endpoint:** `GET /api/product`
* **วัตถุประสงค์:** ดึงข้อมูลสินค้าทั้งหมดจากฐานข้อมูล พร้อมเชื่อมโยงข้อมูลหมวดหมู่ (Relational Data)
* **แนวคิดเชิงตรรกะ & Data Modeling:**
  - สร้าง Entity `Product` (ประกอบด้วย `Id`, `Name`, `Price`, `Description`, `IsAvailable`, `CreatedAt`, `CategoryId`)
  - สร้าง Entity `Category` (`Id`, `Name`) เชื่อมโยงแบบ One-to-Many
  - ใช้ **Eager Loading** ผ่านคำสั่ง `.Include(x => x.Category)` ใน Entity Framework Core เพื่อลดปัญหา N+1 Query และได้ข้อมูลหมวดหมู่มาพร้อมกันในรอบเดียว

#### ตัวอย่างผลลัพธ์ (Response 200 OK):
```json
[
  {
    "id": 1,
    "name": "ข้าวมันไก่",
    "price": 60.00,
    "description": "ข้าวมันไก่ตอนพิเศษ",
    "isAvailable": true,
    "createdAt": "2026-08-27T10:00:00Z",
    "categoryId": 1,
    "category": {
      "id": 1,
      "name": "อาหาร"
    }
  },
  {
    "id": 2,
    "name": "ชาเขียวมะนาว",
    "price": 40.00,
    "description": "ชาเขียวมะนาวสดชื่น",
    "isAvailable": true,
    "categoryId": 2,
    "category": {
      "id": 2,
      "name": "เครื่องดื่ม"
    }
  }
]
```

---

### 📍 Task 2: String Deduplication & Custom Sorting Algorithm (POST Endpoint)
* **Endpoint:** `POST /api/duplicate`
* **วัตถุประสงค์:** รับสตริงตัวอักษรและตัวเลข คั่นด้วย Comma (`,`) ➔ คัดกรองเฉพาะตัวที่ซ้ำกัน ➔ จัดเรียงตัวอักษร A-Z ขึ้นก่อน แล้วตามด้วยตัวเลขเรียงจากน้อยไปมาก
* **ขั้นตอนวิธี (Algorithm & Step-by-Step Logic):**

```mermaid
flowchart TD
    A["1. รับ Input JSON (p1)"] --> B{"2. ตรวจสอบเงื่อนไข (Validation)\n- ค่าว่างหรือไม่?\n- ความยาว > 99 ตัวหรือไม่?"}
    B -- ไม่ผ่าน --> ERR["ส่งกลับ HTTP 400 Bad Request"]
    B -- ผ่าน --> C["3. Split ด้วยเครื่องหมาย Comma (',') และ Trim ช่องว่าง"]
    C --> D["4. หาเฉพาะตัวที่ปรากฏมากกว่า 1 ครั้ง (Count > 1) และตัดตัวซ้ำ"]
    D --> E["5. แยกประเภทข้อมูลด้วย int.TryParse()\n- ตัวเลข -> numberList (int)\n- ตัวอักษร -> letterList (string)"]
    E --> F["6. เรียงลำดับ (Sorting)\n- letterList.Sort() -> เรียง A-Z\n- numberList.Sort() -> เรียงน้อยไปมาก (Numeric)"]
    F --> G["7. รวมผลลัพธ์: เอาตัวอักษรขึ้นก่อน ตามด้วยตัวเลข\nจัดรูปเป็น List<DuplicateResponse> { rank }"]
    G --> H["8. ส่งกลับ HTTP 200 OK"]
```

#### ตัวอย่างการทดสอบ 1 (ตัวเลขล้วน):
* **Request Body:**
  ```json
  {
    "p1": "1,2,1,3,5,4,2,4"
  }
  ```
* **Response Body (200 OK):**
  ```json
  [
    { "rank": "1" },
    { "rank": "2" },
    { "rank": "4" }
  ]
  ```

#### ตัวอย่างการทดสอบ 2 (ตัวอักษรผสมตัวเลข):
* **Request Body:**
  ```json
  {
    "p1": "A,B,1,2,1,AA,3,5,BB,4,2,4,AA,B"
  }
  ```
* **Response Body (200 OK):**
  ```json
  [
    { "rank": "AA" },
    { "rank": "B" },
    { "rank": "1" },
    { "rank": "2" },
    { "rank": "4" }
  ]
  ```

---

### 📍 Task 3: External API Integration & Wrapper (GET Endpoint)
* **Endpoint:** `GET /api/externalapi`
* **วัตถุประสงค์:** เชื่อมต่อกับ External REST API (`https://jsonplaceholder.typicode.com/todos/1`) ผ่าน `HttpClient` แบบ Asynchronous
* **แนวคิดเชิงตรรกะ & Integration:**
  - ลงทะเบียน `HttpClient` เข้าสู่ Dependency Injection Container ใน `Program.cs` (`builder.Services.AddHttpClient()`)
  - ใช้ `await _httpClient.GetAsync(url)` ดึงข้อมูลแบบ Non-blocking I/O
  - ห่อหุ้มผลลัพธ์ (Wrap Payload) ส่งกลับในโครงสร้างมาตรฐาน: `{ url, method, response }`

#### ตัวอย่างผลลัพธ์ (Response 200 OK):
```json
{
  "url": "https://jsonplaceholder.typicode.com/todos/1",
  "method": "GET",
  "response": {
    "userId": 1,
    "id": 1,
    "title": "delectus aut autem",
    "completed": false
  }
}
```

---

## ⚡ วิธีการติดตั้งและรันระบบ (How to Run)

### 1. ความต้องการของระบบ (Prerequisites)
* [.NET 10.0 SDK](https://dotnet.microsoft.com/download) หรือ Visual Studio 2026 / VS Code

### 2. รันผ่าน Command Line (CLI)
```bash
# 1. เข้าสู่โฟลเดอร์โปรเจกต์
cd JuniorAssessment/JuniorAssessment

# 2. สั่งรันโปรเจกต์
dotnet run
```

### 3. ทดสอบผ่าน cURL หรือ Postman
```bash
# ทดสอบ Task 1 (GET Products with Categories)
curl -X GET https://localhost:7082/api/product -k

# ทดสอบ Task 2 (POST Duplicate with Custom Sort)
curl -X POST https://localhost:7082/api/duplicate \
     -H "Content-Type: application/json" \
     -d '{"p1": "A,B,1,2,1,AA,3,5,BB,4,2,4,AA,B"}' -k

# ทดสอบ Task 3 (GET External API Wrapper)
curl -X GET https://localhost:7082/api/externalapi -k
```

### 4. รันชุดทดสอบอัตโนมัติ (xUnit Unit Tests)
```bash
# รัน Unit Tests ทั้งหมดใน Solution (6 Passed 100%)
dotnet test
```

---

## 🧠 สรุปจุดเด่นเชิงตรรกะ (Key Algorithmic Takeaways)

1. **การจัดการ Edge Cases:** มีการดัก Input ว่าง, ช่องว่างตกหล่น (Whitespace Trim), และความยาวเกินข้อกำหนด (Boundary Check)
2. **Numeric vs Alphabetic Sorting:** แยกประเภทอย่างถูกต้องด้วย `int.TryParse` ป้องกันข้อผิดพลาดจากการเรียงลำดับสตริงแบบ Lexicographical (เช่น "10" มาก่อน "2")
3. **Data Relationship & Performance:** การใช้ `.Include(x => x.Category)` เพื่อดึงข้อมูลข้ามตารางอย่างมีประสิทธิภาพ
4. **Clean Code & Separation:** แยกโมเดล DTO และ Entity ชัดเจน โค้ดอ่านง่าย สามารถนำไปต่อยอดในระบบจริงได้ทันที
