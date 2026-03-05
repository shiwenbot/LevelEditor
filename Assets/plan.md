Context

为游戏「瓶盖旅店」开发基于节点图的关卡编辑器。游戏玩法包括：捡瓶子、买瓶子、接顾客、打扫床铺、解锁房间、解锁床铺。策划希望通过可视化节点图控制关卡执行流程和参数配置。

需求确认：
- 执行模式：流程驱动（节点图主动控制，等待玩家操作完成）
- 交互方式：事件驱动（检测节点 → 事件节点 → 发送事件）
- 复杂度：中等（条件分支、简单循环、基本状态判断）
- 优先级：MVP 原型（最简单的可运行版本）
- 调试：利用 ConditionalProcessor 现有的 Step 和 Highlight 功能


---

推荐方案

基于 NodeGraphProcessor 的 ConditionalGraph 系统，采用事件驱动架构。节点图只负责流程控制，不直接调用游戏逻辑，通过事件节点发送事件，游戏系统监听并响应。

核心思路

关卡执行器 (LevelExecutor)
    ↓ 使用
ConditionalProcessor (来自 NGP)
    ↓ 执行
节点序列：
  Start → CheckGameState → Event → WaitPlayerAction → Event → End
                  ↓              ↓                ↓
              检查金币       发送任务事件      等待玩家完成


---

Phase 1: 核心架构设计

1.1 数据结构设计

数据类型
职责
存储内容
| LevelGraph | 关卡图资产（ScriptableObject） | 关卡 ID、名称、描述 |
| TaskState | 任务运行时状态 | 任务 ID、类型、目标数量、当前进度 |
| TaskType | 任务类型枚举 | 捡瓶子、打扫床铺、解锁房间等 |

1.2 事件系统设计

创建 LevelEvents 类作为事件中心，包含：
- 任务事件：`OnTaskRequested`、`OnTaskCompleted`、`OnTaskFailed`
- 状态检查事件：`OnCheckMoneyRequested`、`OnCheckUnlockRequested`
- 解锁事件：`OnUnlockRoomRequested`、`OnUnlockBedRequested`

事件流程：
EventNode → LevelEvents.RequestTask() → 触发 OnTaskRequested
                                              ↓
                                  游戏系统监听并响应

1.3 执行流程控制

ConditionalProcessor（NGP 提供）
- 职责：控制节点执行顺序，管理执行堆栈
- 处理 WaitableNode 的等待机制
- 决定下一个执行哪个节点
LevelRunner（MonoBehaviour）
- 持有 ConditionalProcessor 实例
- 提供 StartLevel() 方法调用 processor.Run()
- 简单的启动器，不需要复杂逻辑
节点与游戏系统的交互
- 节点直接访问游戏单例：GameStateManager.Instance
- 使用 UniTask 实现等待：await UniTask.WaitUntil()
- 不需要中间层，直接交互

---

Phase 2: MVP 节点设计

2.1 两类核心节点

根据执行行为，节点分为两类：

类型
说明
例子
执行特点
| 阻塞节点（WaitableNode） | 暂停图执行，等待条件满足 | 等待金币达到100、等待任务完成 | 调用 `ProcessFinished()` 后才继续 |
| 非阻塞节点（LinearConditionalNode） | 立即执行，不暂停 | 通知UI显示、播放音效 | 自动进入下一个节点 |

继承关系：
ConditionalNode (NGP 基类)
├── WaitableNode (阻塞节点基类)
│   └── WaitConditionNode (等待条件节点)
└── LinearConditionalNode (非阻塞节点基类)
    └── ActionNode (动作节点)

2.2 流程控制节点

节点名称
类型
职责
| LevelStartNode | 入口节点 | 关卡执行起点，连接到第一个节点 |
| LevelEndNode | 结束节点 | 关卡执行终点 |

2.3 阻塞节点（等待类）

节点名称
类型
职责
| WaitConditionNode | 阻塞节点 | 等待某个条件满足（如：金币 >= 100） |
| WaitPlayerActionNode | 阻塞节点 | 等待玩家完成某个任务 |

WaitConditionNode 工作流程（使用 UniTask）：
1. 节点执行 → await UniTask.WaitUntil(条件满足)
2. 图执行暂停 ⏸
3. 条件满足时 → 自动继续
4. 调用 ProcessFinished() → 图继续执行 ▶

实现方式：
protected async override void Process()
{
    await UniTask.WaitUntil(() =>
        GameStateManager.Instance.CurrentMoney >= requiredMoney
    );
    ProcessFinished();
}

2.4 非阻塞节点（动作类）

节点名称
类型
职责
| ActionNode | 非阻塞节点 | 发送事件给游戏系统，立即继续 |

ActionNode 工作流程：
1. 节点执行 → 发送事件
2. 图自动继续执行 ▶（不等待）
3. 立即进入下一个节点

2.5 示例场景流程

Start
  ↓
WaitConditionNode (等待金币 >= 100)
  [阻塞] ⏸ 暂停图执行，监听金币变化
  ↓ (金币达到100后，ProcessFinished() 被调用)
ActionNode (通知UI："金币充足，可以买瓶子")
  [非阻塞] ▶ 立即发送事件，自动继续
  ↓
WaitConditionNode (等待玩家捡瓶子任务完成)
  [阻塞] ⏸ 暂停图执行，等待任务完成
  ↓ (任务完成后继续)
ActionNode (显示任务完成奖励)
  [非阻塞] ▶ 立即发送事件，自动继续
  ↓
End


---

Phase 3: 执行流程设计

3.1 ConditionalProcessor 控制的执行流程

1. LevelRunner.StartLevel(LevelGraph) 被调用
2. 创建 ConditionalProcessor 实例
3. processor.Run() 开始执行节点图
   ↓
4. ConditionalProcessor 从 StartNode 开始执行
   ↓
5. 执行 WaitConditionNode.Process()
   ↓
6. Process() 中 await UniTask.WaitUntil(条件)
   ↓
7. ConditionalProcessor 检测到等待，图执行暂停 ⏸
   ↓
8. 条件满足，ProcessFinished() 被调用
   ↓
9. ConditionalProcessor 恢复执行，执行下一个节点
   ↓
10. 执行 EventNode.Process()
    ↓
11. 发送事件，Process() 结束
    ↓
12. ConditionalProcessor 自动执行下一个节点 ▶

3.2 关键点

- 谁控制流程：`ConditionalProcessor` 通过 Stack 管理执行顺序
- 如何暂停：WaitableNode 使用 UniTask await，Processor 检测后暂停
- 如何恢复：调用 `ProcessFinished()`，Processor 继续执行下一个节点
- 非阻塞节点：LinearConditionalNode 执行完 Process() 后自动流转

3.2 事件交互流程

┌─────────────────┐
│  EventNode      │
│  (检测金币)      │
└────────┬────────┘
         │ LevelEvents.CheckMoney()
         ↓
┌─────────────────┐
│  GameStateMgr   │
│  (游戏系统)      │
└────────┬────────┘
         │ 返回金币数量
         ↓
┌─────────────────┐
│  EventNode      │
│  (发送任务事件)  │
└────────┬────────┘
         │ LevelEvents.RequestTask()
         ↓
┌─────────────────┐
│  GameSystem     │
│  (显示任务UI)    │
└─────────────────┘


---

Phase 4: 编辑器集成

4.1 LevelGraphEditor

自定义编辑器功能：
- 显示关卡基本信息（ID、名称、版本）
- 添加「测试关卡」按钮
- 集成 ConditionalProcessorView（利用现有的 Step 调试功能）
4.2 可视化反馈

节点高亮：
- 运行时高亮当前执行的节点
- 提供视觉反馈，了解关卡执行进度
- 利用 ConditionalProcessorView 或自定义节点视图实现

---

Phase 5: MVP 测试场景

5.1 测试流程设计

创建最简单的可测试流程：

Start
  ↓
CheckGameState (检查金币是否足够)
  ↓ (金币足够)
Event (发送收集瓶子任务, taskId="task_01", count=3)
  ↓
WaitPlayerAction (等待 task_01 完成)
  ↓
Event (显示完成消息)
  ↓
End

5.2 游戏系统模拟

创建 TestGameSystem 用于测试：
- 订阅 LevelEvents 事件
- 按键模拟任务完成（如按 T 键）
- 验证事件正确触发和响应
5.3 验证步骤

1. 创建关卡图资产
2. 编辑节点图（创建并连接节点）
3. 运行测试场景
4. 手动触发关卡执行
5. 模拟玩家完成任务（按 T 键）
6. 验证节点图继续执行
7. 测试 Step 调试功能


---

文件组织结构

Assets/Scripts/LevelSystem/
├── Runtime/
│   ├── Core/
│   │   ├── LevelGraph.cs          (关卡图资产)
│   │   └── LevelRunner.cs         (关卡运行器，持有 Processor)
│   ├── Events/
│   │   └── LevelEvents.cs         (事件定义 - 可选)
│   ├── Data/
│   │   ├── TaskType.cs            (任务类型枚举)
│   │   └── TaskState.cs           (任务状态 - 可选)
│   ├── Nodes/
│   │   ├── LevelStartNode.cs      (开始节点)
│   │   ├── WaitConditionNode.cs   (等待条件节点)
│   │   ├── EventNode.cs           (事件节点)
│   │   └── EndNode.cs             (结束节点)
│   └── Test/
│       └── TestGameSystem.cs      (测试游戏系统)
├── GameSystems/                   (已有的游戏系统)
│   └── GameStateManager.cs        (金币、解锁等状态管理)
└── Editor/
    └── LevelGraphEditor.cs        (关卡图编辑器)


---

关键技术决策

决策 1：事件驱动架构
原因：
- 节点图与游戏逻辑解耦
- 策划可以自由修改流程，不影响游戏代码
- 易于扩展新的事件类型
决策 2：WaitableNode 模式
原因：
- ConditionalProcessor 已支持异步等待
- 可以暂停图执行，等待玩家操作
- 完成后自动恢复执行
决策 3：利用现有调试功能
原因：
- ConditionalProcessorView 已提供 Step 和 Highlight
- 无需额外开发调试工具
- 满足 MVP 需求
决策 4：MVP 优先
原因：
- 快速验证整个流程可行性
- 降低开发风险
- 后续可逐步扩展功能

---

参考的现有文件

文件路径
参考价值
Assets/Samples/NodeGraphProcessor/ConditionalGraph/ConditionalProcessor.cs
理解执行流程、Step 调试机制
Assets/Samples/NodeGraphProcessor/ConditionalGraph/ConditionalNode.cs
条件节点基类设计
Assets/Samples/NodeGraphProcessor/ConditionalGraph/WaitableNode.cs
异步等待模式
Assets/Samples/NodeGraphProcessor/ConditionalGraph/StartNode.cs
入口节点实现
Assets/Samples/NodeGraphProcessor/DefaultNodes/Nodes/ForLoopNode.cs
特殊节点处理逻辑
Assets/Samples/NodeGraphProcessor/ConditionalGraph/Editor/ConditionalProcessorView.cs
调试界面设计


---

后续扩展方向

MVP 之后可以添加：

1. 更多节点类型
- 循环节点（ForLoopNode 扩展）
- 分支节点（If/Else 扩展）
- 计时器节点（Timeout）
2. 状态管理
- 关卡进度保存/加载
- 中断/恢复执行
- 存档系统集成
3. 编辑器工具
- 节点可视化状态（进度条、完成图标）
- 关卡验证器（检查配置错误）
- 快速测试工具
4. 性能优化
- 节点执行缓存
- 异步加载资源
- 大规模关卡支持