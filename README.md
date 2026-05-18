# Tank Battle — Unity 2D

经典坦克大战（Battle City 风格），使用 Unity 2022.3 LTS + C# 开发。

## 游戏特性

- 玩家坦克移动与射击
- 4 种敌方坦克 AI（Basic / Fast / Power / Armored）
- 可破坏砖墙 + 不可破坏钢墙
- 基地保护机制（基地被摧毁即失败）
- 积分系统 + 本地最高分（PlayerPrefs 持久化）
- 多关卡（无限循环关卡地图）
- 暂停、重试、返回主菜单
- 道具系统（炸弹、护盾、冰冻、星星…）

## 操作方式

| 按键 | 功能 |
|------|------|
| `W / ↑` | 向上移动 |
| `S / ↓` | 向下移动 |
| `A / ←` | 向左移动 |
| `D / →` | 向右移动 |
| `Space` | 射击 |
| `ESC` | 暂停 / 继续 |

## 快速开始（Unity Editor）

### 环境要求

- **Unity 2022.3.x LTS**（推荐 2022.3.20f1）
- TextMeshPro 包（首次打开会提示安装，点击 Import 即可）

### 步骤

1. 克隆仓库：
   ```
   git clone https://github.com/ricklxf/tank-battle.git
   ```

2. 用 **Unity Hub** 打开项目（选择 Unity 2022.3.x）

3. 首次打开后，在菜单栏点击：
   ```
   TankBattle → Full Setup (Run This First!)
   ```
   这一步会自动：
   - 生成所有贴图（像素风格）
   - 生成所有 Prefab（坦克、子弹、墙壁等）
   - 创建 MainMenu 和 GameScene 两个场景
   - 关联所有引用

4. 打开 `Assets/Scenes/GameScene.unity`，点击 **Play** 即可运行

5. 如需手动关联 Prefab，再运行：
   ```
   TankBattle → Wire Prefabs to GameManager
   ```

### 打包为 Windows 可执行文件

1. `File → Build Settings`
2. Platform 选择 **Windows, Mac, Linux**，Architecture 选 **x86_64**
3. 点击 **Build** 选择输出目录，打包完成后双击 `.exe` 即可运行

## 项目结构

```
Assets/
├── Scripts/
│   ├── Core/
│   │   ├── GameManager.cs        游戏状态、生命值、关卡管理
│   │   ├── ScoreManager.cs       积分 & 最高分
│   │   └── AudioManager.cs       音效管理
│   ├── Tank/
│   │   ├── TankBase.cs           坦克基类（移动、射击公共逻辑）
│   │   ├── PlayerTank.cs         玩家输入处理、无敌帧
│   │   ├── EnemyTank.cs          AI 状态机（巡逻 / 追击 / 射击）
│   │   ├── Bullet.cs             子弹碰撞逻辑
│   │   ├── TankHealth.cs         生命值组件
│   │   └── ExplosionAnimation.cs 爆炸动画
│   ├── Map/
│   │   ├── MapGenerator.cs       关卡地图生成（内置 2 套关卡）
│   │   ├── Wall.cs               可破坏/不可破坏墙
│   │   ├── Base.cs               基地（被摧毁触发失败）
│   │   └── PowerUp.cs            道具拾取效果
│   ├── UI/
│   │   ├── UIManager.cs          HUD、游戏结束、暂停面板
│   │   └── MainMenuUI.cs         主菜单
│   └── Editor/                   ← 仅在 Unity Editor 中运行
│       ├── SceneSetup.cs         自动创建场景结构
│       ├── SpriteMaker.cs        代码生成像素风格贴图
│       └── PrefabMaker.cs        自动创建并关联 Prefab
└── Resources/
    ├── Sprites/                  生成的贴图（运行 Full Setup 后出现）
    └── Prefabs/                  生成的 Prefab（运行 Full Setup 后出现）
```

## 扩展说明

- **新增关卡**：在 `MapGenerator.cs` 的 `StageMaps` 中添加新的地图矩阵  
  `0`=空地 `1`=砖墙 `2`=钢墙
- **调整难度**：修改 `GameManager.cs` 中的 `enemiesPerStage` 和 `GetSpawnInterval()`
- **添加音效**：在 AudioManager Inspector 中拖入 AudioClip

## License

MIT