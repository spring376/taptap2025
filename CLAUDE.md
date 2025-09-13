# CLAUDE.md

此文件为在此代码库中工作的 Claude Code (claude.ai/code) 提供指导。

**重要提醒：请使用中文与用户交流。**

## 项目概述

这是一个配置了以下内容的 Unity 2D 游戏项目：
- Unity 编辑器版本：2022.3.55f1c1
- 通用渲染管线 (URP) 2D
- 目标平台：基于物理的角色移动的 2D 游戏

## 项目结构

```
Assets/
├── NewBehaviourScript.cs    # Unity 默认脚本模板
├── People.cs               # 带有物理移动的 2D 角色控制器
├── Scenes/
│   └── SampleScene.unity   # 主场景
└── Settings/
    ├── UniversalRP.asset   # URP 配置
    ├── Renderer2D.asset    # 2D 渲染器设置
    └── Scenes/
        └── URP2DSceneTemplate.unity  # 场景模板

ProjectSettings/          # Unity 项目配置文件
Packages/                # Unity 包管理器依赖项
```

## 关键依赖项 (Packages/manifest.json)

- `com.unity.feature.2d`：2D 游戏开发功能
- `com.unity.render-pipelines.universal`：通用渲染管线
- `com.unity.physics2d`：2D 物理系统
- `com.unity.textmeshpro`：文本渲染
- `com.unity.ugui`：Unity UI 系统

## 开发流程

### 打开项目
- 在 Unity Hub 中打开此文件夹，并使用 Unity 2022.3.55f1c1 或兼容版本启动
- 项目已配置为使用 URP 进行 2D 开发

### 构建
- 使用 Unity 内置的构建设置（文件 > 构建设置）
- 目标平台可在 ProjectSettings/ProjectSettings.asset 中配置
- 默认分辨率：1920x1080

### 测试
- 使用 Unity 的播放模式进行运行时测试
- 可以使用 WASD 控制测试物理和移动（People.cs）

## 代码架构

### 角色移动系统 (People.cs)
- 基于物理的 2D 角色控制器
- 使用 Rigidbody2D 进行移动，WASD 输入映射：
  - A/D：水平移动
  - W：跳跃（在地面时）
- 使用 OverlapCircle 进行地面检测，配置层遮罩
- 可配置的移动速度和跳跃力参数

### 关键组件
- 带有可视化辅助线的地面检查系统，用于调试
- 连续碰撞检测，实现平滑物理效果
- 冻结旋转以防止角色旋转

## 常见开发任务

### 添加新脚本
- 将 C# 脚本放置在 Assets/ 文件夹中
- Unity 将自动编译并生成 .meta 文件
- 遵循现有的命名约定和 MonoBehaviour 模式

### 场景管理
- 主场景：Assets/Scenes/SampleScene.unity
- 使用 URP2DSceneTemplate.unity 作为新 2D 场景的模板

### 物理配置
- 2D 物理设置在 ProjectSettings/Physics2DSettings.asset 中
- 基于层的碰撞检测在 ProjectSettings/TagManager.asset 中配置

## 构建配置

### 图形
- 为 2D 配置的通用渲染管线
- 启用 HDR 和 MSAA 支持
- 2D 渲染器针对像素完美渲染进行了优化

### 平台设置
- 默认方向：横向
- 目标设备：任何设备
- 公司：DefaultCompany
- 产品：try（如 ProjectSettings 中配置的）