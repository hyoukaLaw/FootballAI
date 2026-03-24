# AGENTS 统一规则（NewAGENTS）

## 0) 适用范围与原则

- 本文档为现有 `AGENTS.md` 与新增规范的合并版本，适用于本项目全部 C# / Unity 代码、文档与提交信息。
- 若规则出现冲突，遵循：**不破坏现有项目约定 > 更严格约束优先 > 就近具体规则优先于抽象规则**。
- 架构与实现优先目标：高内聚、低耦合、可维护、可扩展。

## 1) 项目概述与架构

- 项目类型：基于 Unity 引擎的 C# 游戏开发项目。
- 在生成架构设计或重构代码时，优先考虑核心模块抽象与复用。
- 严格遵守 SOLID 原则与 DRY 原则。

## 2) 命名规则（严格执行）

- 遵循项目现有命名风格。
- 类/结构体/枚举/接口/类型名使用 `PascalCase`。
- `public` / `protected` 字段、属性、方法使用 `PascalCase`。
- `private` 字段使用 `_camelCase`。
- 局部变量/参数使用 `camelCase`。
- Bool 命名应清晰表达状态，优先使用 `Is/Has/Can/Enable` 前缀。
- 文件名应与主要类名保持一致。

## 3) 函数格式

- 函数内部除非存在明显的大功能边界变化，否则不要添加空行。
- 保持函数体紧凑、可读。

## 4) 注释与文档语言

- 仅在必要处添加简短注释（如非直观逻辑、前提假设、边界情况）。
- 避免添加显而易见或重复性注释。
- 所有代码注释、Git 提交记录、文档说明统一使用中文。

## 5) 属性与序列化规范

- 非必要不使用 Property。
- 优先使用显式 `GetXxx()/SetXxx(...)` 读写状态。
- 需要在 Inspector 暴露变量时，优先保持 `private` 并使用 `[SerializeField]`，避免为暴露而随意改为 `public`。

## 6) Fail Fast 与防御性编程约束

- 对系统保证必然存在的关键依赖（核心配置、关键组件、关键资源路径等），禁止使用“静默失败”式样板拦截。
- 不要通过 `if (obj == null) return false;`、`if (!File.Exists(...)) return false;` 掩盖问题。
- 前置依赖缺失时应快速失败：允许触发底层异常，或使用 `Debug.Assert()` 明确断言。

## 7) Unity 运行时与性能约束

- 运行时代码不得直接依赖 Editor-only API；必要时使用 `#if UNITY_EDITOR` 包裹。
- 热路径中避免高频日志和不必要分配，除非功能必须。
- 避免在 `Update` / `FixedUpdate` 中执行高开销 API（如 `GetComponent`、`GameObject.Find`）。
- 优先使用事件驱动、缓存引用或协程处理耗时逻辑。

## 8) Editor 开发规范

- Editor 代码放在 `Assets/Scripts/Editor` 或 Editor-only Assembly，避免运行时代码直接引用 `UnityEditor`。
- 优先复用项目已有工具链（如 Odin），减少手写 IMGUI 样板代码。
- Scene 交互与数据编辑分离：面板负责数据输入，`SceneView` / `Handles` 负责可视化与拖拽。
- 对可编辑资产的修改必须支持 Undo（`Undo.RecordObject(...)`）并在修改后标记脏数据（`EditorUtility.SetDirty(...)`）。
- 工具菜单统一放在 `Tools/FootballAI/...`。
- 类内成员按职责分组，使用适量 `#region`（如：字段、生命周期、按钮动作、Scene 交互、日志）。

## 9) 常量引用规范

- 默认直接引用 `FootballConstants.Xxx`，避免先声明局部变量再中转引用。
- 仅在同一常量在函数内高频复用（如 >=3 次）或需要语义化别名时，才提取局部变量。

## 10) 文件编码

- 文本文件编码统一为 UTF-8。

## 11) 说法冲突检查结论

- 本次合并未发现实质性矛盾，规则总体可兼容。
- 仅有一处“约束侧重点差异”已统一：
  - 命名规范要求 `public/protected` 成员 PascalCase；
  - 序列化规范要求 Inspector 暴露优先使用 `private + [SerializeField]`。
  - 两者不冲突，实际执行时优先后者以减少不必要的公开字段。
