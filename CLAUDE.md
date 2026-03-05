# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

**Hotel** — Unity 3D 项目，使用 Universal Render Pipeline (URP)。项目处于早期阶段，主要场景为 `Assets/Scenes/SampleScene.unity`。

## Build & Run

Unity 项目通过 Unity Editor 打开和运行，无命令行构建脚本：

- 打开项目：在 Unity Hub 中添加该目录并用 Unity 6 (URP 17.3.0 对应版本) 打开
- 运行游戏：在 Unity Editor 中按 Play 按钮
- 构建：`File > Build Settings > Build`

## Key Packages

| 包 | 版本 | 用途 |
|----|------|------|
| `com.maxygames.unode` | 3.2.8 | 可视化脚本 (uNode 3)，本地包 |
| `com.unity.render-pipelines.universal` | 17.3.0 | URP 渲染管线 |
| `com.unity.inputsystem` | 1.17.0 | 新版 Input System |
| `com.unity.ai.navigation` | 2.0.9 | NavMesh 导航 |
| `com.unity.timeline` | 1.8.9 | Timeline 动画序列 |

## Architecture

### 可视化脚本 (uNode 3)

项目使用 uNode 3 作为主要逻辑编写方式，位于 `Packages/com.maxygames.unode/`（本地嵌入包）：

- **Graph 系统**：`Core/Graph/` — `GraphAsset`、`GraphComponent`、`ClassDefinition` 等
- **节点类型**：`Core/Nodes/` — Flow 节点、Event 节点、表达式节点等
- **代码生成**：`Core/CodeGenerator/` — 将图编译为 C# 代码
- **运行时**：`Packages/com.maxygames.unode/Runtime/` — 运行时支持
- **Editor 扩展**：`Core.Editor/`、`Editor/`、`Pro.Editor/`

uNode 图文件（`.asset`）通过 Unity 序列化存储，在 Editor 中以节点图形式编辑。

### 渲染设置

URP 配置文件位于 `Assets/Settings/`：
- `PC_RPAsset.asset` / `PC_Renderer.asset` — PC 渲染配置
- `Mobile_RPAsset.asset` / `Mobile_Renderer.asset` — 移动端渲染配置

### 工具脚本

- `Assets/EmbedPackage.cs` — Editor 菜单工具（`Assets > Embed Package`），用于将 Package 嵌入为本地可编辑副本

## uNode 3 开发要点

- **新建图**：在 Project 窗口右键 `Create > uNode` 选择图类型（ClassGraph、StateMachine 等）
- **代码生成**：修改图后可通过 `uNode > Compile All Graph` 触发 C# 代码生成
- **嵌入包修改**：若需修改 uNode 源码，使用 `Assets > Embed Package` 将其嵌入 Assets
- **Assembly 定义**：各模块有独立的 `.asmdef`，修改时注意依赖关系
