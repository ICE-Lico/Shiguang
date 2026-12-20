<h1 align="center">
  <img src="./docs/images/icon.png" alt="" width="38" align="absmiddle">
  拾光计划
</h1>

<p align="center">
  <strong>给 Windows 桌面添一间会亮灯的小木屋，顺手排好今天的计划。</strong>
</p>

<p align="center">
  桌面日历 · 四象限待办 · 番茄专注 · 重复提醒 · 点击穿透 · 离线可用
</p>

<p align="center">
  <a href="./dist/Shiguang-Setup-1.3.0.msi?raw=true"><strong>下载 v1.3.0 安装包</strong></a>
  &nbsp; · &nbsp;
  <a href="./dist/Shiguang.exe?raw=true"><strong>免安装 EXE（约 163 KiB）</strong></a>
  &nbsp; · &nbsp;
  <a href="./dist/">历史版本</a>
</p>

<p align="center">
  <img src="./docs/images/calendar.gif" width="376" alt="海风假日主题的日历，海浪拍岸，今天要订车票、取快递">
  <img src="./docs/images/quadrants.gif" width="376" alt="林间小屋主题的四象限计划，时钟走到傍晚六点，月亮升起，窗户亮灯">
</p>

<p align="center"><sub>等几秒，看看林间小屋的窗户。每天 18:00 亮灯，早上 6:00 天亮。</sub></p>

## 看得见计划，点得到背后的窗口

拖动顶部的像素风景，把小窗放到桌面一角。点图钉置顶，再点小锁。试试把鼠标移到小窗上，直接选中它背后的一行代码。

锁定后，小窗里只有小锁响应点击。需要改计划时，点它解锁。右上角的 `···` 里有三档大小，还能切换 **海风假日**、**林间小屋** 和 **初雪圣诞**。

## 位置看轻重，颜色看时间

在底部切到 **计划**，点任意象限的 `+`。越往上越重要，越往右越紧急。优先级变了，拖动卡片就能换位置。

| 周五傍晚，准备过周末 | 在拾光里怎么记 |
| --- | --- |
| 给相机充电 | 选「不设时间」，卡片一直是白色。 |
| 18:15 订周末的车票 | 选「定时提醒」。卡片起初是浅绿，时间过半变黄，接近 18:15 时渐渐变红。 |
| 每周六早上去湖边骑车 | 选好周六和时间，再选「每周」。勾掉这一次，下周的计划自动接上。 |

**日历** 只展示所选日期的定时计划和完成进度。想一次看完接下来的安排，或回顾已经做完的事，打开 **计划 → 清单**。

## 把大事拆成小步，专注一轮种出番茄

<p align="center">
  <img src="./docs/images/steps.png" width="376" alt="周末露营的四个子任务，已经收好帐篷和防潮垫">
  <img src="./docs/images/focus.gif" width="376" alt="番茄专注加速演示，盆栽从发芽、开花到结出红番茄">
</p>

- **子任务**　编辑计划时点「添加子任务」，可以把准备清单一次粘贴进去，每行一步。点卡片上的 `2/4` 就能勾选和保存进度。重复计划进入下一轮时，步骤会重新变成未勾选。
- **快速查找**　解锁并点进小窗，按 `Ctrl+F`。哪怕只记得「防潮垫」，也能搜到「周末露营」。还能按已定时、未定时或已完成筛选。
- **番茄专注**　选 15、25 或 45 分钟。切回计划页，底栏照样显示倒计时。完成一轮可以休息 5 分钟，今日统计只计入完整的专注轮次。上图加速演示了 25 分钟的生长过程。

## 到点了，小窗会慢慢变红

<p align="center">
  <img src="./docs/images/reminder.gif" width="376" alt="初雪圣诞主题下，雪花缓缓飘落，晚上八点小窗转为柔红色，提醒给家里打电话">
</p>

比如你设了每天 20:00 给家里打电话。今晚的会还没开完，点「稍后 5 分」，20:05 会再提醒一次。明晚依旧是 20:00。点开红色提醒条，还能为每条计划单独延后 5、15、30 分钟或 1 小时。

- 重复频率支持每天、周一至周五、每周和每月。每月 31 日的计划，2 月会落在月末，3 月回到 31 日。
- 电脑休眠期间错过的提醒会在唤醒后补上。同一条重复计划错过多次，只提示最近一次。

## 开始使用

下载 [安装包](./dist/Shiguang-Setup-1.3.0.msi?raw=true)，按提示安装后就能从桌面或开始菜单打开。想先试试，直接运行 [单文件 EXE](./dist/Shiguang.exe?raw=true) 即可。两个版本都使用 .NET Framework 4.7.1，已在 Windows 10 上测试。

**需要准时提醒时，请保持程序运行。** 可以隐藏到系统托盘，也可以在设置中开启「登录 Windows 时启动」。升级前请从托盘退出旧版，再运行新版安装包。

<details>
<summary><strong>计划存在哪里？换电脑怎么迁移？</strong></summary>

无需注册账号。安装版和免安装版共用当前 Windows 用户的本地数据，卸载后仍保留。

在文件资源管理器地址栏输入 `%LOCALAPPDATA%\ShiguangPlanner`。计划和设置都在 `plans.json` 中，`plans.bak` 是上一版备份。换电脑时，先退出两边的拾光计划，备份目标电脑上已有的数据，再把这两个文件复制到新电脑的同一目录。

</details>

<details>
<summary><strong>从源码构建，或看看像素动画是怎么画的</strong></summary>

桌面窗口用 C# 和 WPF 编写。海浪、木屋灯光和飘雪都由程序逐帧绘制。可以从 [像素画笔](./art/PixelArt.cs)、[海滩](./art/Sea.cs)、[森林](./art/Forest.cs)、[圣诞](./art/Winter.cs) 或 [番茄盆栽](./art/FocusPlant.cs) 读起。

在 Windows 上准备 .NET Framework 4.7.1 Targeting Pack 和支持 C# 7.3 的 Roslyn 编译器。构建脚本优先使用 Visual Studio 2022 Community 自带的编译器，也能从 `PATH` 查找 `csc.exe`。

在项目根目录用 PowerShell 运行以下命令，编译程序、执行测试并生成 MSI 安装包。

```powershell
.\build.ps1 -Test -Package
```

只编译主程序可以运行 `.\build.ps1`。成品位于 [dist](./dist/)，测试截图和中间文件位于 `build/`。

</details>

---

**如果这扇小窗在你的桌面住了下来，欢迎在右上角点一颗 ⭐ Star。**

下一扇窗外，你想看见雨夜的街灯、穿过稻田的小火车，还是别的风景？欢迎在 Issues 里告诉我。
