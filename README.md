# LVGL 模块（v9.6.1）

基于 NuttX 强类型驱动框架（`display` / `surface` / `input` / `dma` / `platform`）的纯 C、芯片无关 LVGL 树外服务模块（`LVGL.lvgl`）。

## 目录结构

```text
modules/LVGL/
├── csconfig-package.json
├── README.md
└── lvgl/
    ├── module.json                       # 模块声明（id: LVGL.lvgl, kind: service）
    ├── CSConfig.cs                       # CONFIG_LVGL / CONFIG_LVGL_DEMO / CONFIG_LVGL_MEM_SIZE_KB
    ├── CMakeLists.txt                    # 静态库 LVGL::lvgl 与 NSH Demo 注册
    ├── native/
    │   ├── include/lvgl/
    │   │   ├── lv_conf.h                 # LVGL v9.6.1 精简嵌入式配置
    │   │   └── lv_typed_port.h           # 芯片无关 typed 桥接公开接口
    │   └── src/
    │       └── lv_typed_port.c           # 双缓冲 Direct + sync_cb + 触摸 + Tick 桥接实现
    ├── demo/
    │   └── lvgl_demo_main.c              # NSH 交互式测试命令（lvgl_demo）
    └── third_party/lvgl/                 # 上游 LVGL v9.6.1 源码（git submodule）
```

## CSConfig 配置项

- `CONFIG_LVGL`（`bool`，默认 `false`）：启用 LVGL v9.6.1 核心库与 `typed` 胶水层。
- `CONFIG_LVGL_DEMO`（`bool`，默认 `false`，依赖 `CONFIG_LVGL`）：注册 NSH 内置命令 `lvgl_demo`。
- `CONFIG_LVGL_MEM_SIZE_KB`（`int`，默认 `128`，范围 `32..4096`，依赖 `CONFIG_LVGL`）：LVGL 内置 TLSF 堆大小（KiB）。

## 构建与运行

1. 在板级 `module.json` 的 `depends` 中加入 `"LVGL.lvgl"`，并在板级 `.csconfig` 中开启 `CONFIG_LVGL` 与 `CONFIG_LVGL_DEMO`。
2. 配置并交叉编译（以 `ics-stm32h743xi` 为例）：

```bash
cmake -S . -B build-h743 -G Ninja -DBOARD=ics-stm32h743xi
cmake --build build-h743
```

3. 在板端 NSH 终端中运行：

```bash
nsh> lvgl_demo          # 持续运行，点击屏幕右下角 Exit 按钮退出
nsh> lvgl_demo -t 10    # 运行 10 秒后自动退出并回收全部显示/DMA 资源
```
