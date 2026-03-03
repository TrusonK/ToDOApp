# TodoApp - .NET待办事项应用

一个基于.NET 8开发的待办事项管理应用，采用前后端分离架构，WPF前端，MVVM设计模式。

## 项目结构

```
TodoApp/
├── TodoApp.sln                    # 解决方案文件
├── src/                           # 源代码目录
│   ├── TodoApp.Core/              # 共享核心库
│   ├── TodoApp.Api/               # Web API后端
│   └── TodoApp.WPF/               # WPF前端应用
├── tests/                         # 测试项目
└── docs/                          # 文档
```

## 技术栈

- **后端API**: ASP.NET Core Web API (.NET 8)
- **前端UI**: WPF (.NET 8) with MVVM
- **MVVM框架**: CommunityToolkit.Mvvm
- **数据库**: SQLite (本地文件存储)
- **ORM**: Entity Framework Core 8
- **测试框架**: xUnit

## 功能特性

1. **待办事项管理**
   - 添加、编辑、删除待办事项
   - 设置优先级和分类
   - 标记完成状态

2. **提醒功能**
   - 设置定期提醒
   - 桌面通知提醒
   - 自定义提醒时间

3. **统计功能**
   - 任务完成率统计
   - 按类别统计
   - 趋势分析图表

4. **其他功能**
   - 搜索和过滤
   - 数据导出
   - 主题切换

## 快速开始

### 前提条件
- .NET 8 SDK
- Visual Studio 2022 或 VS Code

### 运行步骤
1. 克隆仓库
2. 启动后端API：
   ```bash
   cd src/TodoApp.Api
   dotnet run
   ```
3. 启动WPF前端：
   ```bash
   cd src/TodoApp.WPF
   dotnet run
   ```

### 数据库初始化
应用首次运行时会自动创建SQLite数据库文件 (`todoapp.db`)。

## API文档
API启动后，访问 `http://localhost:5000/swagger` 查看Swagger文档。

## 项目配置

### 后端配置
修改 `src/TodoApp.Api/appsettings.json`：
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=todoapp.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### 前端配置
修改 `src/TodoApp.WPF/App.config`：
```xml
<appSettings>
  <add key="ApiBaseUrl" value="http://localhost:5000/api" />
</appSettings>
```

## 开发说明

### 项目引用关系
- `TodoApp.Api` 引用 `TodoApp.Core`
- `TodoApp.WPF` 引用 `TodoApp.Core`

### 数据库迁移
```bash
cd src/TodoApp.Api
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 测试
```bash
# 运行所有测试
dotnet test
```

## 许可证
MIT