# ⚡ Quick Start - Deploy Lên Render.com

## 📋 Checklist Trước Khi Deploy

- [ ] Đã đăng ký tài khoản Render.com
- [ ] Đã đăng ký tài khoản GitHub
- [ ] Code đã được push lên GitHub

## 🚀 5 Bước Deploy Nhanh

### 1️⃣ Tạo PostgreSQL Database
- Vào Render Dashboard → **New +** → **PostgreSQL**
- Chọn **Free** plan
- Copy **Internal Database URL**

### 2️⃣ Push Code Lên GitHub
```powershell
git init
git add .
git commit -m "Ready for Render"
git remote add origin https://github.com/YOUR_USERNAME/YOUR_REPO.git
git push -u origin main
```

### 3️⃣ Tạo Web Service
- Vào Render Dashboard → **New +** → **Web Service**
- Kết nối GitHub repository
- Cấu hình:
  - **Root Directory**: `PROJECT_MSI`
  - **Runtime**: `Docker`
  - **Dockerfile Path**: `PROJECT_MSI/Dockerfile`
  - **Plan**: `Free`

### 4️⃣ Set Environment Variables
Trong Web Service → **Environment** tab:
- `DATABASE_URL` = (Internal Database URL từ bước 1)
- `ASPNETCORE_ENVIRONMENT` = `Production`

### 5️⃣ Chạy Migrations
Vào Web Service → **Shell** tab:
```bash
cd /opt/render/project/src/PROJECT_MSI
dotnet ef database update
```

## ✅ Xong!

Truy cập website tại URL được cung cấp bởi Render (ví dụ: `https://your-app.onrender.com`)

---

📖 **Xem hướng dẫn chi tiết**: [DEPLOY.md](./DEPLOY.md)

