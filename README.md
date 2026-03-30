# 接线统计工具
接线统计工具用于统计接线表中不同规格导线的数量。

## TODOS
- [x] 设计UI界面
- [x] 支持拖放打开；
- [x] 匹配可修改；

## 如何确定导线规格
根据接线信息中的端子名称进行匹配，配置信息存储路径为：
```
%localappdata%/ConnAnalysis/settings.json
```

| 关键词 | 备注 | 导线规格(mm2) |
| :--- | :--- | :--- |
| U | 电压 | 1.5 |
| I | 电流 | 2.5 |
| TD | 通讯 | 四芯屏蔽双绞线 |
| TXD | 通讯 | 四芯屏蔽双绞线 |
| QD | 强电 | 1.5 |

## 架构
- 目标平台：Windows
- 开发语言：C#
- UI框架：WPF

### 第三方库
- HandyControl

## 打包及分发

Small application package + Installer checks / installs .NET runtime.

```
dotnet publish -c Release -r win-x64 --self-contained false
```