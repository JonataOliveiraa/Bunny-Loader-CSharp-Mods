## 1.2.4

- Todos os caminhos de arquivo renomeados para ASCII (o catálogo recusava caminhos em chinês, ex.: `Music/Biome/农场.ogg` virou `Music/Biome/Farm.ogg`); referências no código e na localização atualizadas. Os nomes internos das caixas de música também viraram inglês, então caixas da versão anterior no inventário/mundo precisam ser recolocadas.
- As 24 faixas re-encodadas para ~128 kbps estéreo (formato mantido: ogg continua ogg, mp3 continua mp3), pacote bem menor para baixar e carregar no celular.
- Código-fonte reorganizado e legível (antes só a DLL), localização em português brasileiro adicionada, nomes em inglês corrigidos. Comportamento igual ao da 1.2.3.
- All file paths renamed to ASCII (the catalog rejected Chinese paths); the 24 tracks re-encoded to ~128 kbps stereo, format kept; readable source code shipped instead of DLL-only; pt-BR localization added. Same behavior as 1.2.3.
- 全部文件路径改为 ASCII 名称（目录拒绝中文路径）；24 首音乐重编码为约 128 kbps 立体声，格式不变；附带可读源代码；新增巴西葡萄牙语本地化。行为与 1.2.3 相同。

## 1.2.3

- Compact edition under 100 MB. Re-encoded 11 high-bitrate tracks directly from 1.2.1 in stereo Vorbis. All 24 tracks and 20 music boxes are included.
- 精简版低于 100 MB。直接从 1.2.1 转码 11 首高码率曲目，其余 13 首原样保留。包含全部 24 首音乐与 20 个音乐盒。

## 1.2.1

- 移除 MusicBoxTile 上全部 20 个音乐盒空跑的 ModifyLight 钩子（全部音乐盒光色均为 0,0,0），卸载方块光照回调注册开销。
- 为 MusicBoxTile.Music 新增静态 O(1) 曲目槽位缓存（卸载时清空），静态缓存全部 20 个音乐盒的 Icon 与 TileType，EmitParticles 增加游戏暂停短路保护。
- 全部 22 首原版高清 OGG 音频零降级完整保留，完美适配 DDmod 1.1.7 正式版。

## 1.2

- 音乐盒粒子复用图格帧参数，减少原生查询，光照回调仅读取一次光照值。曲目文件及音乐盒注册保持不变，等待实机验证。
- 许可证提供简体中文、英语和巴西葡萄牙语。

# 更新日志
- 验证范围：0.5.15 引用编译及包内容校验；尚无完整实机回归或多特效／多 NPC 帧时间对照。

## 1.1

- 增加版权与分发声明，制作人员“小x”使用指定头像。

- 使用用户提供的 Bunny Loader 0.5.15 APK 全套66个正式版引用重新编译。所有本体字面音乐路径与音乐包资源逐项匹配。音乐互斥与切换尚待实机验证。

- 同步 `DDmod` 本体升级至 **v1.1**，正式适配 Bunny Loader 0.5.15 `MusicHooks` 音频管线。
- 配合 `DDmod` v1.1 的音轨分离修复，播放模组 Boss 与环境音乐时自动静音原版音乐，不再出现原版与模组 Boss 音乐同时生效或 `index 112` 越界。

## 1.0.1

- 修正 `manifest.json` 为 Bunny Loader Beta `blVersion: 3` 规范格式（补齐 `uid`、`entry`、`type`、`gameVersion: [301720, 301720]`），解决导入提示 `pacote sem manifest.json`。
- 同步 `DDmod` 本体的制作人员信息（Devil_Slime、小x、Pan（旅人归途））。

## 1.0.0

- 完成 `DDMusicMod` 附属音乐包向 Bunny Loader Beta 的全量移植，含 24 首原声音乐与 20 个音乐盒。
