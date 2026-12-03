# InterpolationApp — 插补算法独立演示应用（.NET 10 WPF）

从 WaferMap 仓库独立出来的插补算法演示入口：直线 / 圆弧 / 螺旋 / 样条插补、
七段 S 曲线时间律、前瞻拐角限速与三环 PID 闭环跟随仿真。**完全自包含**——
插补算法库、亮色主题与 Host 装配随本仓库自带，不依赖 WaferMap 仓库。

## 功能

- **典型工业场景下拉框**（CNC 高速铣削 / 贴片机取放 / 激光切割 / 晶圆检测线扫 / 点胶焊线）：
  选择后自动套用整套参数并立即执行插补；
- 预设轨迹（单轴直线 / 直线→圆弧→直线 / 螺旋+Bezier 样条）与 F/A/J、插补周期、
  弦高误差、前瞻段数参数输入；
- 分段限速表、插补指令采样明细、轨迹预览（起点/终点标记）与三环 PID 闭环跟随误差统计；
- 参数非法时给出可读错误提示，不中断程序。

## 构建 / 运行 / 测试

```bash
dotnet build InterpolationApp.slnx -c Release   # 0 警告 0 错误
dotnet test InterpolationApp.slnx               # xunit（8 项）
dotnet run --project src/InterpolationApp       # 启动插补算法入口
```

依赖：.NET 10 SDK（Windows；WPF 项目）。

## 目录

```
src/InterpolationApp/           WPF 入口（WinExe）
  ├─ Hosting/                   Host 生命周期（StudioHost）
  ├─ Themes/Light.xaml          亮色主题（自包含）
  ├─ Motion/Interpolation/      插补算法库（模型 / 时间律 / 前瞻 / 引擎 / 三环 PID）
  ├─ ViewModels/                主窗口 VM + 插补演示 VM
  └─ Views/                     插补演示页（Canvas 轨迹预览）
tests/InterpolationApp.Tests/   xunit 单测（VM 行为 + 算法回归）
```

## 分层约定

- 算法（`Motion.Interpolation`）不依赖 WPF，可被控制台工具或单测直接复用；
- ViewModel 只做参数解析、编排与展示数据组装，算法与 UI 彻底分离；
- 主题与样式键名为中性命名（`Card` / `AppComboBox` / `FieldBox` …），
  与 WaferMap 仓库的 `WaferMapStudio.Shell/Themes/Light.xaml` 同源同规范。

## 版本

单点维护于 [Directory.Build.props](./Directory.Build.props)（当前 0.1.0）。
