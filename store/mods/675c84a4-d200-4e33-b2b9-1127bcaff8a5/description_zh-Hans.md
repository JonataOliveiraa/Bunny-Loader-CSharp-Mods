**Mahoraga: Adaptation System** 将神将的轮盘带入 Terraria：**某样东西伤害你越深，你就越适应它**，直到它再也伤不到你。装备 ![](Content/Items/AdaptationWheel.png) **适应之轮**，承受攻击、学习，看着轮盘在你头顶随每个阶段转动。

> [!IMPORTANT]
> **0.12.0 版。** 反转咒力现为持续治疗（可开关），咒力精通随适应数量成长，面板新增咒力按钮，HUD 位置会保存在角色上。同时包含：击败敌人也能适应、敌人家族、新类别（诅咒、流血、腐蚀与击退）、完成适应后完全免疫、按游戏风格重绘的精灵图、可拖动的 HUD，以及像动画中那样倾斜旋转在头顶的轮盘。

> [!TIP]
> 进入世界时你会获得轮盘和剑。装备轮盘，让史莱姆打你几次并观察面板：适应完成后，那种伤害将彻底消失。

## 适应之轮

轮盘**每次学习一个来源**：每种伤害类别、每个敌人家族、每种弹幕、坠落、溺水和岩浆。学习期间，该来源造成的伤害**最多减少50%**；完成后你对它**免疫**并恢复**520点生命**。击败敌人也能学习，重复面对同一来源会加速学习。进度保存在角色身上。

## 适应类别

| 类别 | 学习来源 |
|:---|:---|
| ![](Assets/Textures/Icons/fire.png) **火焰** | 燃烧与火焰，包括地狱之火 |
| ![](Assets/Textures/Icons/poison.png) **中毒** | 中毒、剧毒与臭气 |
| ![](Assets/Textures/Icons/frost.png) **冰冻** | 冻结与冻伤 |
| ![](Assets/Textures/Icons/shock.png) **电击** | 电击伤害 |
| ![](Assets/Textures/Icons/curse.png) **诅咒** | 诅咒地狱、暗影火焰与黑暗 |
| ![](Assets/Textures/Icons/bleed.png) **流血** | 流血效果 |
| ![](Assets/Textures/Icons/corrosion.png) **腐蚀** | 灵液、破甲与虚弱 |
| ![](Assets/Textures/Icons/control.png) **控制** | 混乱、减速、蛛网与石化 |

除类别外，轮盘还能适应**击退**、**坠落**、**溺水**（完成后获得无限水下呼吸）、**岩浆**、**敌人家族**和单独的**弹幕**。Boss 始终单独计算。

## 咒力

受伤会积累**咒力**。可用于 ![](Assets/TouchButtons/ReinforcementButton.png) **身体强化**（Z 键），提升伤害与防御；或 ![](Assets/TouchButtons/ReverseButton.png) **反转咒力**（X 键），这是一种持续治疗，会消耗咒力、降低移动速度，并通过攻击吸取生命。完成的适应越多，一切越便宜、越快、越强。HUD 面板上也有按钮。命令：`/mahoraga reforco` 与 `/mahoraga reversa`。

## 灭杀之剑

![](Content/Items/ExterminationSword.png) **灭杀之剑**基础伤害21，每完成一次适应**提升20%**，最高+400%。完成3次适应后，每次挥击释放**光之斩击** ![](Content/Projectiles/ExterminationWave.png)。合成：轮盘 + 12 炼狱锭 + 6 金锭，秘银铁砧。

## 进化

每完成一次适应，角色都会永久变强：**伤害最高+262%**，**防御最高+137**。攻击已学习的目标造成额外伤害。

## HUD 与命令

三个面板显示当前适应、目标敌人和咒力——**用手指拖动**到屏幕任意位置。命令：`/mahoraga status`、`/mahoraga reset`、`/mahoraga reforco` 与 `/mahoraga reversa`。

## 设置

学习难度、启用的类别、进攻加成、HUD 位置、音效与视觉效果均可调整。

## 鸣谢

由 **Umgallego** 制作，灵感来自《咒术回战》的魔虚罗。使用条件见 `license.md`。
