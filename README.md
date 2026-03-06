# 飞书数据同步器

用于飞书多维表格自定义连接器

## 🧱 项目结构

- `前端项目`：基于 **Vue 3 + Vite**
- `后端项目`：基于 **ASP.NET Core 10**

---

## 🚀 环境准备

请确保已安装以下开发环境：

- [.NET 10 SDK](https://dotnet.microsoft.com/zh-cn/download/dotnet/10.0)
- [Node.js](https://nodejs.org/zh-cn)

---

## 💻 推荐开发工具

- [Visual Studio 2026](https://visualstudio.microsoft.com/)：适合开发 ASP.NET Core 后端
- [Visual Studio Code](https://code.visualstudio.com/)：适合前端开发及跨平台开发

---

## 🛠️ 本地运行项目

### 启动前端项目

```bash
cd ./web
npm install -g pnpm
pnpm config set registry https://registry.npmmirror.com # 使用国内 npm 镜像源
pnpm install
pnpm dev
```

### 启动后端项目

```bash
cd ./api
dotnet run
```

---

## 📦 发布项目

后端项目已集成前端构建步骤，只需发布后端即可：

```bash
dotnet publish ./api -c Release
```

发布输出默认位于 `api/bin/Release/net10.0/publish/` 目录。

---

## 🌐 部署到 IIS

1. 安装 [.NET Hosting Bundle](https://dotnet.microsoft.com/zh-cn/download/dotnet/thank-you/runtime-aspnetcore-10.0.0-windows-hosting-bundle-installer)
2. 在 IIS 中新建网站，设置物理路径为 `publish` 输出目录
3. 将应用程序池的 **.NET CLR 版本** 设置为 `无托管代码`

---

## 🐳 Docker 部署方式

### 构建镜像

```bash
docker build -t lark-data-sync:latest .
```

### 运行容器

```bash
docker run -d -p 8080:8080 --restart=always --name lark-data-sync lark-data-sync:latest
```

---

## 📁 项目目录结构说明

| 目录/文件    | 说明                |
| ------------ | ------------------- |
| `web/`       | 前端源代码          |
| `api/`       | 后端源代码          |
| `Dockerfile` | Docker 镜像构建文件 |
| `README.md`  | 项目说明文档        |

---

## 📬 联系方式

如有建议、反馈或合作需求，欢迎通过以下方式联系：

- 📧 邮箱：1694360171@qq.com
- 📮 手机：18675550376 (微信同号)

---

感谢使用本系统！如需更多帮助，请查阅项目内文档或联系开发者。
