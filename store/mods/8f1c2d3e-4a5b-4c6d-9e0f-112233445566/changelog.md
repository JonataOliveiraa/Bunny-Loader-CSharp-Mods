## 1.1.15

- Todos os caminhos de arquivos e nomes internos convertidos para ASCII (romanização pinyin), para o catálogo aceitar o pacote. Referências em código, localização e estruturas do mundo atualizadas junto.
- Referências às músicas do DDMusicMod atualizadas para os nomes ASCII da versão 1.2.4 dele (ex.: 农场 virou Farm). Sem o DDMusicMod, nada muda.
- Correção: verificações de servidor (netMode) agora reconhecem o host do celular; no multiplayer como host, a lógica de servidor não rodava.
- Sons recompactados (mp3 de 320 kbps para 128 kbps) e imagens PNG otimizadas sem perda. Arquivos mortos removidos (cópias, templates e ícones antigos).
- Textos em inglês que estavam em chinês traduzidos; descrições que pediam clique direito agora indicam o botão de ataque secundário.
- Aviso: como os nomes internos mudaram, itens deste mod em mundos/personagens antigos podem não ser reconhecidos. Faça backup antes de atualizar.

## 1.1.14

- 修复部分bug

## 1.1.13

- 修复击败血肉墙后玩家更新被持续跳过的问题，保留过场时停。
- 移除困难模式下无事件触发的周期震屏，保留战斗镜头效果。

## 1.1.12

### 多语言基线整合
- 完整以 10Languages（含简中、繁中 zh-Hant/zh-TW、英、葡、俄、日、西、韩、德、意、法、波兰语）为基准，并为本次新增的性能配置项同步补齐全部 13 份语言本地化。

### BossChecklist (v2.0.4) 全量适配
- 适配移动端 bosschecklist.mod（小写模组 ID），使 DDmod 全部 34 个 Boss 与小 Boss（含阶段条目）完整注册显示。
- 自动为每个条目注入全部 10+ 语言的本地化名称（displayName）、召唤说明（spawnInfo）与退场台词（despawnMessage）。
- 优化 ChecklistHelper.BossChecklistDraw / BossChecklistDraw2 绘制矩阵与缩放适配，移除 MeteorAnnihilatorChecklist 未固定原生 NPC.New() 及流星破坏者 Checklist 内破坏 UI 矩阵的 Begin/End，防止打开 Boss 图鉴时错位或崩溃。

### 借鉴 MEAC 的 ModConfig 性能与特效优化系统（零降级、可自由开关）
- 新增客户端性能配置页 DDPerfConfig：
  1) 跳过远距普通弹幕更新（默认开启，安全距离 2400px，仅单人）：距离玩家过远的普通 DDmod 弹幕跳过完整 AI 更新并自然递减寿命，绝不影响召唤物、哨兵、手持武器、鞭子、钩爪与激光。
  2) 跳过远距敌对弹幕对玩家伤害检测（默认开启，安全距离 1600px，借鉴 MEAC BossDamageDistance）：通过 On_Projectile.Damage_EVP 跳过安全距离外标准碰撞盒敌对弹幕的玩家碰撞检测，关闭时自动卸载钩子。
  3) 高步进 Boss 弹幕合并单次更新（实验开关，借鉴 MEAC LinearBossUpdates）：可选将高 extraUpdates 敌对弹幕合并为单次原生更新并聚合子步碰撞盒。
  4) 原生硬件网格拖尾通道 DDNativeQuad（借鉴 MEAC NativeQuad + NativeGeometryScale + 顶点颜色缓存）：常规/普通/贴图拖尾直接写入 Terraria 原生 SpriteBatch 顶点缓冲，0 离屏 FBO 切换、0 全屏拷贝、100% 原生分辨率；刀光与特殊拖尾保留原版 FXC 着色器，并可在配置页切换「智能混合 / 全 FXC / 全原生网格」及调节离屏分辨率与 GPU 6 合 1 合批。

### 稳定性修复
- 根治 FragileHeartOfLife.OnKill（以及全模组 25 个文件中的 SoundEffectInstance.Pitch 与 SoundStyle.Pitch 越界及 ValueType != null 隐患）引发的 ArgumentOutOfRangeException 报错。

## 1.0.0
-移植版发布