# 🚀 Hướng Dẫn Deploy Project Lên Render.com

Hướng dẫn chi tiết từng bước để deploy project ASP.NET Core của bạn lên Render.com, giúp người khác có thể truy cập được.

---

## 📋 Mục Lục

1. [Chuẩn Bị](#chuẩn-bị)
2. [Bước 1: Đăng Ký Render.com](#bước-1-đăng-ký-rendercom)
3. [Bước 2: Tạo PostgreSQL Database](#bước-2-tạo-postgresql-database)
4. [Bước 3: Push Code Lên GitHub](#bước-3-push-code-lên-github)
5. [Bước 4: Tạo Web Service Trên Render](#bước-4-tạo-web-service-trên-render)
6. [Bước 5: Cấu Hình Environment Variables](#bước-5-cấu-hình-environment-variables)
7. [Bước 6: Chạy Migrations](#bước-6-chạy-migrations)
8. [Bước 7: Kiểm Tra & Test](#bước-7-kiểm-tra--test)
9. [Troubleshooting](#troubleshooting)

---

## 🔧 Chuẩn Bị

### Yêu Cầu:
- ✅ Tài khoản GitHub (miễn phí)
- ✅ Tài khoản Render.com (miễn phí)
- ✅ Git đã cài đặt trên máy
- ✅ Project đã được chuẩn bị với Dockerfile (đã có sẵn)

### Files Đã Được Tạo:
- ✅ `Dockerfile` - Để build và chạy app trong Docker
- ✅ `.dockerignore` - Loại trừ files không cần thiết
- ✅ Code đã hỗ trợ PostgreSQL

---

## 📝 Bước 1: Đăng Ký Render.com

1. Truy cập: **https://render.com**
2. Click **"Get Started for Free"** hoặc **"Sign Up"**
3. Chọn đăng ký bằng **GitHub** (khuyến nghị) hoặc email
4. Xác thực tài khoản qua email nếu cần

---

## 🗄️ Bước 2: Tạo PostgreSQL Database

Render.com cung cấp PostgreSQL miễn phí. Bạn cần tạo database trước:

1. Vào **Dashboard** của Render.com
2. Click **"New +"** → Chọn **"PostgreSQL"**
3. Điền thông tin:
   - **Name**: `project-msi-db` (hoặc tên bạn muốn)
   - **Database**: `cosplay` (hoặc tên database bạn muốn)
   - **User**: Render sẽ tự tạo
   - **Region**: Chọn gần bạn nhất (ví dụ: Singapore)
   - **PostgreSQL Version**: `16` (mặc định)
   - **Plan**: Chọn **"Free"**
4. Click **"Create Database"**
5. ⏳ Đợi 2-3 phút để database được tạo

### Lưu Ý Quan Trọng:
- **Internal Database URL**: Render sẽ tự động tạo connection string
- **External Database URL**: Dùng để kết nối từ bên ngoài (nếu cần)
- **Copy Internal Database URL** để dùng ở bước sau (dạng: `postgres://user:password@host:port/database`)

---

## 📤 Bước 3: Push Code Lên GitHub

Nếu project chưa có trên GitHub:

### 3.1. Tạo Repository Mới Trên GitHub

1. Đăng nhập GitHub
2. Click **"New repository"** (dấu + ở góc trên phải)
3. Điền thông tin:
   - **Repository name**: `project-msi` (hoặc tên bạn muốn)
   - **Description**: (tùy chọn)
   - **Visibility**: Public hoặc Private (Public dễ hơn cho free tier)
4. **KHÔNG** tích "Initialize with README" (vì bạn đã có code)
5. Click **"Create repository"**

### 3.2. Push Code Lên GitHub

Mở **PowerShell** hoặc **Command Prompt** trong thư mục project:

```powershell
# Kiểm tra xem đã có git chưa
git --version

# Nếu chưa có git repository, khởi tạo
git init

# Thêm tất cả files
git add .

# Commit
git commit -m "Initial commit - Ready for Render deployment"

# Thêm remote repository (thay YOUR_USERNAME và YOUR_REPO)
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO.git

# Push lên GitHub
git branch -M main
git push -u origin main
```

**Lưu ý**: Nếu chưa đăng nhập GitHub, bạn sẽ được yêu cầu đăng nhập.

---

## 🌐 Bước 4: Tạo Web Service Trên Render

1. Vào **Dashboard** của Render.com
2. Click **"New +"** → Chọn **"Web Service"**
3. Kết nối GitHub (nếu chưa):
   - Click **"Connect GitHub"**
   - Chọn repository vừa tạo
   - Authorize Render.com
4. Chọn repository của bạn từ danh sách
5. Điền thông tin:

   **Basic Settings:**
   - **Name**: `project-msi` (hoặc tên bạn muốn)
   - **Region**: Chọn cùng region với database (ví dụ: Singapore)
   - **Branch**: `main` (hoặc branch bạn muốn deploy)
   - **Root Directory**: `PROJECT_MSI` (thư mục chứa Dockerfile)
   - **Runtime**: Chọn **"Docker"**
   - **Dockerfile Path**: `PROJECT_MSI/Dockerfile` (hoặc `Dockerfile` nếu ở root)
   - **Docker Context**: `PROJECT_MSI` (hoặc `.` nếu ở root)

   **Plan:**
   - Chọn **"Free"**

6. Click **"Create Web Service"**

---

## ⚙️ Bước 5: Cấu Hình Environment Variables

Sau khi tạo Web Service, bạn cần cấu hình environment variables:

1. Vào trang **Web Service** vừa tạo
2. Click tab **"Environment"** (bên trái)
3. Thêm các biến môi trường:

   | Key | Value | Mô tả |
   |-----|-------|-------|
   | `DATABASE_URL` | (Internal Database URL từ Bước 2) | Connection string của PostgreSQL |
   | `ASPNETCORE_ENVIRONMENT` | `Production` | Môi trường chạy |
   
   **Lưu ý**: Không cần set `ASPNETCORE_URLS` vì entrypoint script sẽ tự động đọc `PORT` từ Render.

   **Cách lấy DATABASE_URL:**
   - Vào **PostgreSQL database** đã tạo ở Bước 2
   - Copy **"Internal Database URL"** (dạng: `postgres://user:pass@host:port/dbname`)
   - Paste vào giá trị của `DATABASE_URL`

4. Click **"Save Changes"**

### Lưu Ý:
- Render sẽ tự động set biến `PORT`, bạn không cần set thủ công
- `DATABASE_URL` phải là **Internal Database URL** (không phải External)

---

## 🔄 Bước 6: Chạy Migrations

Sau khi deploy, bạn cần chạy migrations để tạo tables trong database:

### Cách 1: Chạy Migrations Qua Render Shell (Khuyến Nghị)

1. Vào **Web Service** trên Render
2. Click tab **"Shell"** (bên trái)
3. Chạy lệnh:

```bash
cd /opt/render/project/src/PROJECT_MSI
dotnet ef database update
```

### Cách 2: Chạy Migrations Tự Động Khi Deploy

Bạn có thể thêm script vào Dockerfile để tự động chạy migrations. Tuy nhiên, cách này có thể gây lỗi nếu migrations chạy trước khi database sẵn sàng.

### Cách 3: Chạy Migrations Từ Local (Nếu Có External Database URL)

1. Lấy **External Database URL** từ PostgreSQL database trên Render
2. Set environment variable:
   ```powershell
   $env:DATABASE_URL="postgres://user:pass@host:port/dbname"
   ```
3. Chạy migration:
   ```powershell
   cd PROJECT_MSI
   dotnet ef database update
   ```

---

## ✅ Bước 7: Kiểm Tra & Test

1. **Kiểm Tra Deploy:**
   - Vào **Web Service** trên Render
   - Xem tab **"Logs"** để kiểm tra quá trình build và start
   - Đợi đến khi thấy: `Now listening on: http://[::]:8080`

2. **Truy Cập Website:**
   - Click vào **URL** của Web Service (dạng: `https://your-app.onrender.com`)
   - Website sẽ mở trong trình duyệt

3. **Test Các Chức Năng:**
   - Đăng ký tài khoản mới
   - Đăng nhập với admin: `admin@example.com` / `Admin@123`
   - Kiểm tra các trang chính

---

## 🔧 Troubleshooting

### ❌ Lỗi: "Connection string not found"

**Nguyên nhân**: Environment variable `DATABASE_URL` chưa được set.

**Giải pháp**:
- Kiểm tra lại Environment Variables trong Render
- Đảm bảo `DATABASE_URL` đã được set với Internal Database URL

---

### ❌ Lỗi: "Database connection failed"

**Nguyên nhân**: 
- Database chưa sẵn sàng
- Dùng External URL thay vì Internal URL
- Connection string sai format

**Giải pháp**:
- Đợi database khởi động xong (2-3 phút)
- Dùng **Internal Database URL** (không phải External)
- Kiểm tra format connection string

---

### ❌ Lỗi: "Port already in use" hoặc "Cannot bind to port"

**Nguyên nhân**: App không lắng nghe đúng port.

**Giải pháp**:
- Đảm bảo `ASPNETCORE_URLS=http://+:8080` đã được set
- Render sẽ tự động inject biến `PORT`, app sẽ đọc từ đó

---

### ❌ Lỗi: "Table does not exist"

**Nguyên nhân**: Chưa chạy migrations.

**Giải pháp**:
- Chạy migrations theo Bước 6
- Kiểm tra logs để xem có lỗi gì không

---

### ⏳ App Bị "Sleep" Sau 15 Phút

**Đây là hành vi bình thường** của Render free tier:
- App sẽ "sleep" sau 15 phút không có truy cập
- Lần đầu tiên truy cập sau khi sleep sẽ mất 20-30 giây để khởi động lại
- Các lần truy cập tiếp theo sẽ nhanh bình thường

**Giải pháp** (nếu muốn tránh sleep):
- Upgrade lên paid plan
- Hoặc dùng service như UptimeRobot để ping app mỗi 10 phút (miễn phí)

---

### 🔄 Cập Nhật Code Mới

Mỗi khi bạn push code mới lên GitHub:

1. Render sẽ tự động detect và deploy
2. Vào **Web Service** → Tab **"Events"** để xem quá trình deploy
3. Nếu cần, click **"Manual Deploy"** → **"Deploy latest commit"**

---

## 📝 Tóm Tắt Các Bước

1. ✅ Đăng ký Render.com
2. ✅ Tạo PostgreSQL Database
3. ✅ Push code lên GitHub
4. ✅ Tạo Web Service trên Render
5. ✅ Cấu hình Environment Variables (DATABASE_URL)
6. ✅ Chạy migrations
7. ✅ Test website

---

## 🎉 Hoàn Thành!

Sau khi hoàn thành các bước trên, website của bạn sẽ:
- ✅ Có URL công khai (ví dụ: `https://your-app.onrender.com`)
- ✅ Người khác có thể truy cập được
- ✅ Google có thể crawl được
- ✅ Có HTTPS tự động
- ✅ Database PostgreSQL đã được setup

**Lưu ý**: 
- Free tier có giới hạn về tài nguyên và app sẽ sleep sau 15 phút không dùng
- Nếu cần performance tốt hơn, có thể upgrade lên paid plan

---

## 📞 Hỗ Trợ

Nếu gặp vấn đề:
1. Kiểm tra **Logs** trong Render Dashboard
2. Kiểm tra **Events** để xem lỗi deploy
3. Tham khảo tài liệu Render: https://render.com/docs

**Chúc bạn deploy thành công! 🚀**

