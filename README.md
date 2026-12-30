# FootballAI

一个基于 Unity 的足球 AI 对抗 Demo（当前为 5v5 场景）。

## 项目简介
- 使用行为树驱动球员决策，覆盖持球与无球两类核心行为。
- 无球跑位基于角色权重与位置评分（阵型、盯防、压迫、与球关系等）。
- 持球决策支持传球、带球、解围、射门等动作评估，通过效用评分确定具体执行哪一项动作。
- 比赛主流程已拆分为编排器 + 领域系统，便于调试、扩展与重构。
- OpenCode + GLM4.7/GPT5.3 CodeX 辅助

## 我具体做了什么
- 设计并实现足球 AI 决策主干：行为树运行时（Selector/Sequence/条件/任务）与 XNode 图编辑映射。
- 设计并实现位置评分与角色化策略：后卫/中场/前锋在攻防状态下使用不同权重与动作评估。
- 重构：将比赛流程、球权裁判、统计逻辑从 `MatchManager` 下沉为独立系统。
- 持续进行问题定位与性能治理：排查抢断-眩晕中断链路、减少热路径分配、统一调试开关与日志策略。
- 搭建可复盘的调参闭环：通过多场对局结果观察策略变更的真实收益。

## 代码结构（当前）
- `Assets/Scripts/FootballCore/MatchLogic/Bootstrap/MatchManager.cs` 负责比赛编排。
- `Assets/Scripts/FootballCore/MatchLogic/Systems/MatchFlowSystem.cs`：比赛流程（暂停/恢复/开新局）。
- `Assets/Scripts/FootballCore/MatchLogic/Systems/MatchStatsSystem.cs`：比分与统计。
- `Assets/Scripts/FootballCore/MatchLogic/Systems/PossessionRefereeSystem.cs`：球权与裁判逻辑。
- `Assets/Scripts/BehaviorTree`：行为树运行时、图节点与编辑工具。

## 运行方式
1. 在 Unity Hub 中用 Unity 6.5（`6000.5.2f1`）打开仓库根目录，等待包解析和资源导入完成。项目使用随仓库提供的 Odin 4.0.1.6 和已适配 Unity 6.5 的 xNode。
2. 打开 `Assets/Scenes/SampleScene.unity`。
3. 进入 Play 模式观察 5v5 对抗。

首次导入三份中文字体可能需要数分钟。需要构建 Windows 版本时，在 File → Build Profiles 中选择 Windows，确认场景列表已启用 `SampleScene`，再执行 Build。建议输出到 `Builds/Unity6`，以免覆盖旧版本。

## 说明
- AI 工具用于辅助重构与方案推演，最终代码设计、实现与调参由本人完成。

## 性能优化说明（无球跑位）
- 候选点预算控制：无球跑位不是全场暴力采样，而是先按区域权重选择 Top 区域，再基于总预算 `ZoneCandidateTotalCap` 为各区域分配候选点额度，并按与当前球员距离做二次裁剪。这样能把评估规模控制在稳定上限，避免候选点数量随场景复杂度线性飙升。实现见 `Assets/Scripts/BehaviorTree/Runtime/Scoring/RoleBasedPositionScoreCalculator.cs`（`GenerateZoneCandidatesByBudget`、`TrimCandidatesByDistance`），参数见 `Assets/Scripts/FootballCore/Config/FootballConstants.cs`（`ZoneCandidateTotalCap` 等）。
- 候选点去重 + 过滤链：候选点合并后会依次经过网格去重（降低近邻重复点评估）、队友重叠过滤（降低无效站位）和越界过滤（剔除球场外点位），仅保留有效候选进入打分环节。这样能减少后续评分计算量，并降低无效移动决策。实现见 `Assets/Scripts/BehaviorTree/Runtime/Scoring/RoleBasedPositionScoreCalculator.cs`（`DeduplicateCandidatePositions`、`FilterOverlappingPositions`、`FilterInvalidPositions`）。



