# Unity 简易背包系统

## 项目简介

本项目是一个基于 Unity 2022.3 LTS 和 uGUI 实现的简易背包界面，用于展示游戏客户端开发中常见的数据配置、分类筛选、UI 数据绑定和对象池复用流程。

项目通过 JSON 配置背包物品，运行时读取物品数据并生成道具格子。用户可以切换物品分类，点击道具后在 Unity Console 中查看该道具的 ID 和名称。

## 开发环境

- Unity：2022.3.62f3c1
- 开发语言：C#
- UI：Unity uGUI
- JSON：LitJson
- 目标平台：PC 横屏，参考分辨率 1920×1080

## 已实现功能

- 展示道具图片和名称。
- 支持“全部”“装备”“道具”分类筛选。
- 点击道具后在 Console 输出道具 ID 和名称。
- 使用 JSON 配置物品 ID、名称、类型和图标资源名。
- 使用主列表统一保存全部物品数据。
- 使用分类索引列表记录不同类型物品在主列表中的位置，避免重复保存数据。
- 使用对象池复用 `ItemView`，切换分类时减少 UI GameObject 的重复创建和销毁。
- 支持关闭和重新打开背包界面。

## 运行方法

1. 使用 Unity Hub 打开本项目，编辑器版本选择 Unity 2022.3 LTS。
2. 打开场景：`Assets/Scenes/SampleScene.unity`。
3. 点击 Unity 顶部的 Play 按钮运行项目。
4. 点击主界面的角色按钮打开背包。
5. 点击分类页签切换全部、装备和道具列表。
6. 点击任意道具，在 Unity Console 中查看输出结果，例如：

```text
道具ID：2，道具名称：弓
```

## 核心结构

```text
JSON 配置
    ↓
JsonMgr 读取并反序列化
    ↓
ItemConfig 配置数据
    ↓
ItemDataConverter 转换数据并加载图标
    ↓
BagData 保存主列表和分类索引
    ↓
BagPanel 响应分类切换并刷新列表
    ↓
ItemViewPool 获取或回收道具格子
    ↓
ItemView 显示图片和名称、处理点击
```

### ItemData

表示一件运行时物品，保存物品 ID、名称、类型和图标。

### BagData

背包数据模型，使用 `List<ItemData>` 保存全部物品，并使用 `Dictionary<ItemType, List<int>>` 保存不同分类对应的主列表索引。

分类列表只保存索引，不重复保存 `ItemData`，保证物品数据来源唯一。

### ItemView

负责显示当前绑定物品的图片和名称。点击格子后，通过当前绑定的 `ItemData` 输出道具 ID 和名称。

### ItemViewPool

使用 `Queue<ItemView>` 保存暂时未使用的道具格子：

- 对象池中存在空闲格子时，直接取出并重新绑定数据。
- 对象池为空时，实例化新的 `ItemView` Prefab。
- 切换分类或关闭背包时，清空旧数据并将格子回收到对象池。

### BagPanel

负责初始化背包数据、监听分类 Toggle、控制列表刷新，以及协调 `BagData`、`ItemViewPool` 和 `ItemView`。

## 主要目录

```text
Assets
├── ArtRes                         # UI 美术资源
├── Resources
│   ├── Icon
│   │   ├── Equipment             # 装备图标
│   │   └── Goods                 # 道具图标
│   └── UI                         # UI Prefab
├── Scenes
│   └── SampleScene.unity          # 演示场景
├── Scripts
│   ├── BeginScene
│   │   ├── BagPanel.cs            # 背包界面控制
│   │   └── MainPanel.cs           # 主界面入口
│   ├── Data
│   │   ├── BagData.cs             # 背包数据模型
│   │   ├── ItemConfig.cs          # JSON 配置结构
│   │   ├── ItemData.cs            # 运行时物品数据
│   │   ├── ItemDataConverter.cs   # 配置转换与图标加载
│   │   └── ItemType.cs            # 物品类型枚举
│   ├── JsonMgr                    # LitJson 与 JSON 管理器
│   └── View
│       ├── ItemView.cs            # 道具格子显示和点击
│       └── ItemViewPool.cs        # 道具格子对象池
└── streamingAssets
    └── allItems.Json              # 背包物品配置
```

## JSON 配置

配置文件路径：

```text
Assets/streamingAssets/allItems.Json
```

示例：

```json
[
  {
    "id": 1,
    "name": "猎手手套",
    "type": "Equipment",
    "icon": "HunterGlove"
  },
  {
    "id": 5,
    "name": "礼品",
    "type": "Goods",
    "icon": "Gift"
  }
]
```

字段说明：

| 字段 | 类型 | 说明 |
| --- | --- | --- |
| `id` | int | 道具唯一 ID |
| `name` | string | 道具显示名称 |
| `type` | string | 道具类型，必须与 `ItemType` 枚举名称一致 |
| `icon` | string | 图标资源名称，不包含扩展名 |

图标加载规则：

```text
Resources/Icon/{type}/{icon}
```

例如以下配置：

```json
{
  "type": "Equipment",
  "icon": "Bow"
}
```

对应资源路径：

```text
Assets/Resources/Icon/Equipment/Bow.png
```

新增道具时，需要同时在 JSON 中增加配置，并将对应 PNG 图片放入相同类型的图标目录。图片的 Texture Type 需要设置为 `Sprite (2D and UI)`。

## 对象池说明

对象池保存的是可复用的 `ItemView`，不是背包物品数据。物品数据始终由 `BagData` 管理。

切换分类时执行以下流程：

1. 将当前显示的 `ItemView` 清空并回收到对象池。
2. 根据分类索引从主列表取得对应的 `ItemData`。
3. 从对象池获取 `ItemView`；数量不足时才实例化新对象。
4. 调用 `ItemView.Bind` 更新图片、名称和点击数据。

## 后续可扩展方向

- 使用分帧加载或虚拟列表处理大量物品。
- 增加道具数量、品质、描述和详情面板。
- 增加排序、搜索、拖拽和物品使用功能。
- 使用 Addressables 管理图标资源。
- 将 JSON 配置流程替换为 Excel 自动导表工具。
